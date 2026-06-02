using UnityEngine;

public class PedalRotationManager : MonoBehaviour
{
    public UdpReceiver receiver;

    [Header("Pedal Objects")]
    public Transform steerWheel;
    public Transform accelPedal;
    public Transform brakePedal;

    [Header("Rotation Amounts")]
    public float wheelMaxRotation = 450f; // degrees left/right
    public float pedalMaxRotation = 45f;

    [Header("Calibration")]
    public float accelMin = 0;
    public float accelMax = 4095;

    public float brakeMin = 0;
    public float brakeMax = 4095;

    public float steerMin = -1f;
    public float steerMax = 1f;

    [Header("Rotation Axes")]
    public RotationAxis wheelAxis = RotationAxis.Z;
    public RotationAxis accelAxis = RotationAxis.X;
    public RotationAxis brakeAxis = RotationAxis.X;

    public enum RotationAxis {X, Y, Z}

    void Update()
    {
        if (receiver == null)
            return;

        // Pedals are inverted:
        // released = 4095
        // pressed = 0

        float accelNorm = 1f - Mathf.InverseLerp(accelMin, accelMax, receiver.throttle);
        float brakeNorm = 1f - Mathf.InverseLerp(brakeMin, brakeMax, receiver.brake);

        // Steering expected as normalized value:
        // -1 = full left
        //  1 = full right
        float steerNorm = Mathf.InverseLerp(steerMin, steerMax, receiver.steering);
        float steerValue = Mathf.Lerp(-wheelMaxRotation, wheelMaxRotation, steerNorm);

        if (steerWheel != null)
        {
            steerWheel.localRotation = GetAxisRotation(wheelAxis, steerValue);
        }

        if (accelPedal != null)
        {
            accelPedal.localRotation = GetAxisRotation(accelAxis, accelNorm * pedalMaxRotation);
        }

        if (brakePedal != null)
        {
            brakePedal.localRotation = GetAxisRotation(brakeAxis, brakeNorm * pedalMaxRotation);
        }
    }

    Quaternion GetAxisRotation(RotationAxis axis, float angle)
    {
        switch (axis)
        {
            case RotationAxis.X:
                return Quaternion.Euler(angle, 0, 0);

            case RotationAxis.Y:
                return Quaternion.Euler(0, angle, 0);

            case RotationAxis.Z:
                return Quaternion.Euler(0, 0, angle);
        }

        return Quaternion.identity;
    }
}