using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(SimpleAutomaticCarController))]
public class KeyboardInputTest : MonoBehaviour
{
    [Header("Input Feel")]
    public float pedalRampUp = 4f;
    public float pedalRampDown = 6f;
    public float steerRampUp = 4f;
    public float steerRampDown = 5f;

    [Header("Debug Display")]
    public bool showGUI = true;

    private SimpleAutomaticCarController car;

    public float throttleAxis;
    public float brakeAxis;
    public float steerAxis;
    public bool reverseButton;
    public bool respawnButton;

    private Gamepad pad;

    private void Awake()
    {
        car = GetComponent<SimpleAutomaticCarController>();
    }

    private void Update()
    {
        pad = Gamepad.current;

        HandlePedals();
        HandleSteering();
        HandleButtons();
        PushInput();
    }

    // PEDALS
    private void HandlePedals()
    {
        if (pad != null)
        {
            throttleAxis = pad.rightTrigger.ReadValue();
            brakeAxis = pad.leftTrigger.ReadValue();
        }
    }

    // STEERING
    private void HandleSteering()
    {
        if (pad != null)
        {
            steerAxis = pad.leftStick.x.ReadValue();
        }
    }

    private void HandleButtons()
    {
        if (pad != null)
        {
            reverseButton = pad.bButton.IsPressed();
            respawnButton = pad.aButton.IsPressed();
        }
    }

    private void PushInput()
    {
        //car.SetInput(throttleAxis, brakeAxis, steerAxis, reverseButton, respawnButton);
    }

    private void OnGUI()
    {
        if (!showGUI) return;

        GUI.Box(new Rect(10, 10, 240, 200), "Car Debug");

        float y = 36;
        float dy = 22;

        GUI.Label(new Rect(18, y, 200, 20), $"Speed:    {car.GetSpeedMPH():0.0} mph"); y += dy;
        GUI.Label(new Rect(18, y, 200, 20), $"Throttle: {throttleAxis:0.00}"); y += dy;
        GUI.Label(new Rect(18, y, 200, 20), $"Brake:    {brakeAxis:0.00}"); y += dy;
        GUI.Label(new Rect(18, y, 200, 20), $"Steer:    {steerAxis:+0.00;-0.00}");
        GUI.Label(new Rect(18, y, 200, 20), $"Reversing:{reverseButton}");
    }
}