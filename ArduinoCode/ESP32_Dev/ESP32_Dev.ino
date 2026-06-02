#include <WiFi.h>
#include <WiFiUdp.h>

const char* ssid = "YOUR_WIFI_NAME";
const char* password = "YOUR_WIFI_PASSWORD";

WiFiUDP udp;
IPAddress questIP(192, 168, 1, 100);
const int questPort = 5005;

// Encoder
const int encA = 25;
const int encB = 26;
volatile int encoderCount = 0;

// Gear pins (1–6)
const int gearPins[6] = {4, 5, 6, 7, 8, 9};

void IRAM_ATTR handleEncoder()
{
  if (digitalRead(encA) == digitalRead(encB))
    encoderCount++;
  else
    encoderCount--;
}

void setup()
{
  Serial.begin(115200);

  pinMode(encA, INPUT_PULLUP);
  pinMode(encB, INPUT_PULLUP);

  attachInterrupt(digitalPinToInterrupt(encA), handleEncoder, CHANGE);

  for (int i = 0; i < 6; i++)
    pinMode(gearPins[i], INPUT_PULLUP);

  WiFi.begin(ssid, password);
  while (WiFi.status() != WL_CONNECTED)
  {
    delay(500);
    Serial.print(".");
  }

  Serial.println("\nConnected to WiFi");
}

void loop()
{
  float throttle = analogRead(35) / 4095.0f;
  float brake = analogRead(32) / 4095.0f;
  float clutch = analogRead(33) / 4095.0f;

  // Steering angle accumulation
  float steeringAngle = encoderCount * 0.25f; 
  // 0.25 deg per pulse (tune this)

  int gear = 0;
  for (int i = 0; i < 6; i++)
  {
    if (digitalRead(gearPins[i]) == LOW)
    {
      gear = i + 1;
      break;
    }
  }

  String packet =
    "STEERING:" + String(steeringAngle, 2) +
    ";THROTTLE:" + String(throttle, 3) +
    ";BRAKE:" + String(brake, 3) +
    ";CLUTCH:" + String(clutch, 3) +
    ";GEAR:" + String(gear);

  udp.beginPacket(questIP, questPort);
  udp.print(packet);
  udp.endPacket();

  delay(20); // 50 Hz
}