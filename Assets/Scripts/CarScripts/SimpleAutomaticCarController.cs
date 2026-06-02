using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody))]
public class SimpleAutomaticCarController : MonoBehaviour
{
    [Header("Input")]
    public float throttleInput;   // 0–1
    public float brakeInput;      // 0–1
    public float steeringInput;   // -1 to 1
    public DrivingState drivingState;

    public void SetInput(float throttle, float brake, float steering)
    {
        throttleInput = Mathf.Clamp01(throttle);
        brakeInput = Mathf.Clamp01(brake);
        steeringInput = Mathf.Clamp(steering, -1f, 1f);
    }

    [Header("Car Settings")]
    public float motorTorque = 1500f;
    public float brakeTorque = 3000f;
    public float maxSteerAngle = 30f;
    public float currentSteer;

    [Header("Wheels")]
    public WheelCollider frontLeft;
    public WheelCollider frontRight;
    public WheelCollider rearLeft;
    public WheelCollider rearRight;
    public float stiffness = 1.5f;

    [Header("Resistance")]
    float decelForce = 300f; // tune this

    [Header("Dashboard")]
    public GameObject dashboard;
    public GameObject needle;
    public float rotationSpeed;

    [Header("Canvas")]
    public Canvas fadeCanvas;
    public FadeCanvas faceCanvasMethod;

    [Header("Misc")]
    public float minYValue;
    public float maxYValue;
    public TimeManager timeManager;

    public enum DrivingState
    {
        Drive, Reverse, Neutral
    }

    private Rigidbody rb;
    Coroutine respawnCoroutine;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();

        // Stable baseline physics
        rb.mass = 1200f;
        rb.linearDamping = 0.02f;
        rb.angularDamping = 0.05f;

        // Lower center of mass (VERY IMPORTANT)
        rb.centerOfMass = new Vector3(0f, -0.5f, 0f);
    }

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        SetupWheel(frontLeft);
        SetupWheel(frontRight);
        SetupWheel(rearLeft);
        SetupWheel(rearRight);

        faceCanvasMethod = fadeCanvas.GetComponent<FadeCanvas>();
    }

    void SetupWheel(WheelCollider wheel)
    {
        WheelFrictionCurve forward = wheel.forwardFriction;
        WheelFrictionCurve sideways = wheel.sidewaysFriction;

        // === FORWARD GRIP (acceleration/braking) - UNCHANGED ===
        forward.extremumSlip = 0.4f;
        forward.extremumValue = 1.5f;

        forward.asymptoteSlip = 0.8f;
        forward.asymptoteValue = 1.0f;

        forward.stiffness = stiffness;

        // === SIDEWAYS GRIP (cornering) - MUCH STRONGER ===
        sideways.extremumSlip = 0.25f;    // Tight grip window
        sideways.extremumValue = 2.8f;    // VERY high cornering grip (was 1.2)

        sideways.asymptoteSlip = 0.4f;
        sideways.asymptoteValue = 2.2f;   // Still strong when sliding (was 0.8)

        // Front wheels get EXTRA grip for steering
        if (wheel == rearLeft || wheel == rearRight)
            sideways.stiffness = 2.3f;    // Rear: strong grip (was 1.15)
        else
            sideways.stiffness = 2.8f;    // Front: super sticky (was 1.35)

        wheel.forwardFriction = forward;
        wheel.sidewaysFriction = sideways;
    }

    void FixedUpdate()
    {
        if (!timeManager.roundActive)
            return;

        ApplySteering();
        ApplyMotor();
        ApplyBrakes();
        ApplyCoasting();
        AdjustHighSpeedGrip();
        StabilizeCar();
        UpdateDash();
    }

    void ApplySteering()
    {
        float speed = GetSpeedMPH();

        float targetAngle = -steeringInput * maxSteerAngle;

        // Reduce steering angle at ALL speeds, with less steering at low speeds
        float steeringLimit = Mathf.Lerp(0.5f, 0.72f, speed / 90f); // Start at 50% instead of 100%
        targetAngle *= steeringLimit;

        // Slower, more consistent steering response (removed speed-based acceleration)
        float steerSpeed = 6f; // Constant value instead of lerp

        currentSteer = Mathf.Lerp(currentSteer, targetAngle, steerSpeed * Time.fixedDeltaTime);

        frontLeft.steerAngle = currentSteer;
        frontRight.steerAngle = currentSteer;
    }

    void ApplyMotor()
    {
        float torque = 0f;

        // Deadzone prevents phantom acceleration
        if (throttleInput > 0.05f && GetSpeedMPH() <= 90)
        {
            float speedRatio = Mathf.Clamp01(GetSpeedMPH() / 90f);
            float torqueScale = 1f - Mathf.Pow(speedRatio, 2); // falls off near top speed
            torque = motorTorque * throttleInput * torqueScale;
        }

        if(drivingState != DrivingState.Neutral)
        {
            if (drivingState == DrivingState.Reverse)
            {
                rearLeft.motorTorque = torque * -1;
                rearRight.motorTorque = torque * -1;
            }
            else
            {
                rearLeft.motorTorque = torque;
                rearRight.motorTorque = torque;
            }
        }
    }

    void ApplyBrakes()
    {
        float brake = brakeInput * brakeTorque;

        frontLeft.brakeTorque = brake;
        frontRight.brakeTorque = brake;
        rearLeft.brakeTorque = brake;
        rearRight.brakeTorque = brake;
    }

    void ApplyCoasting()
    {
        // Only apply when NOT accelerating or braking
        if (throttleInput > 0.05f || brakeInput > 0.05f)
            return;

        Vector3 vel = rb.linearVelocity;
        float speed = vel.magnitude;

        if (speed < 0.1f) return;

        // Only affect forward motion
        Vector3 forward = transform.forward;
        float forwardSpeed = Vector3.Dot(vel, forward);

        // Oppose motio
        rb.AddForce(-forward * forwardSpeed * decelForce * Time.fixedDeltaTime);
    }

    void AdjustHighSpeedGrip()
    {
        float speed = GetSpeedMPH();

        WheelFrictionCurve rearFriction = rearLeft.sidewaysFriction;

        // Keep strong rear grip even at high speed, only slight reduction
        rearFriction.stiffness = Mathf.Lerp(2.3f, 1.8f, speed / 90f);  // Still high at max speed

        rearLeft.sidewaysFriction = rearFriction;
        rearRight.sidewaysFriction = rearFriction;
    }

    void StabilizeCar()
    {
        Vector3 localAngular = transform.InverseTransformDirection(rb.angularVelocity);

        float stability = Mathf.Lerp(0.995f, 0.96f, GetSpeedMPH() / 90f);

        localAngular.y *= stability;

        rb.angularVelocity = transform.TransformDirection(localAngular);

        if(transform.position.y <= minYValue && respawnCoroutine == null)
        {
            respawnCoroutine = StartCoroutine(Respawn(true));
        }
        else if(transform.position.y >= maxYValue && respawnCoroutine == null)
        {
            respawnCoroutine = StartCoroutine(Respawn(true));
        }
    }

    void UpdateDash()
    {
        float rotationValue = GetSpeedMPH() * 2f;

        Quaternion targetRotation = Quaternion.Euler(0f, 0f, -rotationValue);

        needle.transform.localRotation = Quaternion.Slerp(needle.transform.localRotation, targetRotation, rotationSpeed * Time.deltaTime);
    }

    IEnumerator Respawn(bool home = false)
    {
        faceCanvasMethod.StartFadeIn();

        yield return new WaitForSeconds(2f);

        float currentYRotation = transform.eulerAngles.y;

        // FULLY STOP PHYSICS
        rb.isKinematic = true;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        // Reset wheel torques too
        rearLeft.motorTorque = 0;
        rearRight.motorTorque = 0;

        frontLeft.brakeTorque = 0;
        frontRight.brakeTorque = 0;
        rearLeft.brakeTorque = 0;
        rearRight.brakeTorque = 0;

        if (home)
        {
            rb.position = new Vector3(0, 10f, 0);
            rb.rotation = Quaternion.Euler(0f, currentYRotation, 0f);
        }
        else
        {
            rb.position = new Vector3(transform.position.x, 10f, transform.position.z);
            rb.rotation = Quaternion.Euler(0f, currentYRotation, 0f);
        }

        // Force physics sync
        Physics.SyncTransforms();

        yield return new WaitForFixedUpdate();

        // Re-enable physics
        rb.isKinematic = false;

        fadeCanvas.GetComponent<FadeCanvas>().StartFadeOut();

        yield return new WaitForSeconds(1f);

        respawnCoroutine = null;
    }

    public float GetSpeedMPH()
    {
        return rb.linearVelocity.magnitude * 2.23694f;
    }

    public void Reverse()
    {
        drivingState = DrivingState.Reverse;
    }

    public void Drive()
    {
        drivingState = DrivingState.Drive;
    }

    public void RespawnMethod()
    {
        if (respawnCoroutine == null) { respawnCoroutine = StartCoroutine(Respawn()); ; }
    }
}