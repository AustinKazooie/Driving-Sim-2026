/*using System.IO;
using System.Text;
using UnityEngine;

[RequireComponent(typeof(SimpleAutomaticCarController))]
public class CarDebugLogger : MonoBehaviour
{
    public bool logToConsole = true;
    public bool logToFile = false;
    public float logInterval = 0.25f;

    private float timer;
    private SimpleAutomaticCarController car;
    private string filePath;

    void Awake()
    {
        car = GetComponent<SimpleAutomaticCarController>();

        if (logToFile)
        {
            filePath = Path.Combine(Application.dataPath, "car_log.txt");

            File.WriteAllText(filePath, BuildInspectorDump());
            File.AppendAllText(filePath, "Time,SpeedMPH,RPM,Gear,Throttle,Brake\n");
        }
        else
        {
            Debug.Log(BuildInspectorDump());
        }
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= logInterval)
        {
            timer = 0f;
            LogData();
        }
    }

    void LogData()
    {
        string line =
            $"{Time.time:F2}," +
            $"{car.GetSpeedMPH():F1}" +
            $"{car.GetRPM():F0}," +
            $"{car.GetGearLabel()}," +
            $"{car.GetThrottleInput():F2}," +
            $"{car.GetBrakeInput():F2}";

        if (logToConsole)
            Debug.Log(line);

        if (logToFile)
            File.AppendAllText(filePath, line + "\n");
    }

    string BuildInspectorDump()
    {
        StringBuilder sb = new StringBuilder();

        sb.AppendLine("==== CAR CONFIGURATION DUMP (AUTO) ====");

        sb.AppendLine("-- Engine --");
        sb.AppendLine($"Min RPM: {car.minRPM}");
        sb.AppendLine($"Max RPM: {car.maxRPM}");

        sb.AppendLine("-- Drive --");
        sb.AppendLine($"Motor Force: {car.motorForce}");
        sb.AppendLine($"Brake Force: {car.brakeForce}");
        sb.AppendLine($"Max Speed: {car.maxSpeed}");

        sb.AppendLine("-- Steering --");
        sb.AppendLine($"Max Steer Angle: {car.maxSteerAngle}");

        sb.AppendLine("========================================\n");

        return sb.ToString();
    }
}*/