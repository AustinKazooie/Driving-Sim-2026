using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class NPC_Behavior : MonoBehaviour
{
    [Header("References")]
    public TimeManager timeManager;

    [Header("Input")]
    public float throttleInput;   // 0–1
    public float brakeInput;      // 0–1
    public float steeringInput;   // -1 to 1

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
    public DrivingState drivingState;

    [Header("Wheels")]
    public WheelCollider frontLeft;
    public WheelCollider frontRight;
    public WheelCollider rearLeft;
    public WheelCollider rearRight;
    public float stiffness = 1.5f;

    [Header("Resistance")]
    float decelForce = 300f; // tune this

    [Header("Pathing")]
    public AIState aiState;
    public float chaseDistance;

    public enum AIState
    {
        Roaming, Chasing
    }

    public enum DrivingState
    { 
        Drive, Reverse
    }


    [Header("References")]
    public SimpleAutomaticCarController playerCarController;
    public NPC_Manager mainManager;

    //Internals
    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();

        timeManager = FindFirstObjectByType<TimeManager>();

        if (playerCarController == null)
            playerCarController = FindAnyObjectByType<SimpleAutomaticCarController>();
        if (mainManager == null)
            mainManager = FindAnyObjectByType<NPC_Manager>();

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
    }

    void SetupWheel(WheelCollider wheel)
    {
        WheelFrictionCurve forward = wheel.forwardFriction;
        WheelFrictionCurve sideways = wheel.sidewaysFriction;

        // === FORWARD GRIP (acceleration/braking) ===
        forward.extremumSlip = 0.4f;
        forward.extremumValue = 1.5f;

        forward.asymptoteSlip = 0.8f;
        forward.asymptoteValue = 1.0f;

        forward.stiffness = stiffness;

        // === SIDEWAYS GRIP (cornering) ===
        sideways.extremumSlip = 0.2f;
        sideways.extremumValue = 1.2f;

        sideways.asymptoteSlip = 0.5f;
        sideways.asymptoteValue = 0.8f;

        sideways.stiffness = 1.2f;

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

        float distanceToPlayer = Vector3.Distance(transform.position, playerCarController.gameObject.transform.position);
        if (distanceToPlayer < chaseDistance)
            aiState = AIState.Chasing;
        else if (distanceToPlayer > chaseDistance * 1.5f)
            aiState = AIState.Roaming;
    }

    void ApplySteering()
    {
        float steer = steeringInput * maxSteerAngle;

        frontLeft.steerAngle = steer;
        frontRight.steerAngle = steer;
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

        if(drivingState == DrivingState.Reverse)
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
    
    public float GetSpeedMPH()
    {
        return rb.linearVelocity.magnitude * 2.23694f;
    }
}
