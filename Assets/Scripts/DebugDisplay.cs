using TMPro;
using UnityEngine;
using System.Net;
using System.Net.Sockets;

public class DebugDisplay : MonoBehaviour
{
    public UdpReceiver receiver;

    public TextMeshProUGUI packetText;
    public TextMeshProUGUI normalizedText;
    public TextMeshProUGUI headsetIPText;

    void Start()
    {
        string localIP = GetLocalIPv4();

        headsetIPText.text = $"IP Address: {localIP}";
    }

    void Update()
    {
        if (receiver == null)
            return;

        packetText.text = $"Packet Information: \nSteering: {receiver.steering:F2}, Accel: {receiver.throttle}, Brake: {receiver.brake}";
        normalizedText.text = $"Throttle: {receiver.throttle / 4095}, Brake: {receiver.brake / 4095}";
    }

    string GetLocalIPv4()
    {
        string output = "Not Found";

        var host = Dns.GetHostEntry(Dns.GetHostName());

        foreach (IPAddress ip in host.AddressList)
        {
            if (ip.AddressFamily == AddressFamily.InterNetwork)
            {
                output = ip.ToString();
                break;
            }
        }

        return output;
    }
}