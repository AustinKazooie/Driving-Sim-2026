using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Globalization;
using UnityEngine;

public class UdpReceiver : MonoBehaviour
{
    [Header("Network")]
    public int port = 4210;

    UdpClient client;
    UdpClient sender;

    IPEndPoint remote;
    IPEndPoint espEndpoint;

    [Header("Parsed Input")]
    float parsedSteer;
    int parsedThrottle;
    int parsedBrake;

    [Header("Live Values")]
    public float steering;
    public float throttle;
    public float brake;

    [Header("Controller")]
    public SimpleAutomaticCarController controller;

    float lastHelloTime;
    public float helloInterval = 2f;

    void Start()
    {
        client = new UdpClient(port);
        remote = new IPEndPoint(IPAddress.Any, port);

        sender = new UdpClient();
        espEndpoint = new IPEndPoint(IPAddress.Parse("192.168.4.1"), port);

        SendHello();
    }

    void Update()
    {
        if (Time.time - lastHelloTime > helloInterval)
        {
            SendHello();
        }

        while (client.Available > 0)
        {
            byte[] data = client.Receive(ref remote);

            string msg = Encoding.ASCII.GetString(data);

            string[] p = msg.Split(',');

            if (p.Length == 3)
            {
                parsedSteer = float.Parse(p[0], CultureInfo.InvariantCulture);
                parsedThrottle = int.Parse(p[1]);
                parsedBrake = int.Parse(p[2]);

                steering = Mathf.Clamp(parsedSteer, -1f, 1f);
                throttle = Mathf.Clamp(parsedThrottle, 0, 4095);
                brake = Mathf.Clamp(parsedBrake, 0, 4095);

                if (controller != null)
                {
                    float normalizedThrottle = 1f - (throttle / 4095f);
                    float normalizedBrake = 1f - (brake / 4095f);

                    // Deadzones
                    if (normalizedThrottle < 0.03f)
                        normalizedThrottle = 0f;

                    if (normalizedBrake < 0.03f)
                        normalizedBrake = 0f;

                    controller.SetInput(normalizedThrottle, normalizedBrake, steering);
                }
            }
        }
    }

    void SendHello()
    {
        lastHelloTime = Time.time;

        string hello = "HELLO";

        byte[] data = Encoding.ASCII.GetBytes(hello);

        sender.Send(data, data.Length, espEndpoint);

        Debug.Log("HELLO SENT");
    }

    void OnApplicationQuit()
    {
        client?.Close();
        sender?.Close();
    }

    void OnDestroy()
    {
        client?.Close();
        sender?.Close();
    }
}