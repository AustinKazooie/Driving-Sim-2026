#include <WiFi.h>
#include <WiFiUdp.h>

//////////////////////////////////////////////////
// ACCESS POINT SETTINGS
//////////////////////////////////////////////////

const char* apSSID = "DrivingSim";
const char* apPassword = "drivingsim";

//////////////////////////////////////////////////
// NETWORK
//////////////////////////////////////////////////

const int udpPort = 4210;

WiFiUDP udp;

//////////////////////////////////////////////////
// HEADSET CONNECTION
//////////////////////////////////////////////////

IPAddress headsetIP;
bool headsetConnected = false;

//////////////////////////////////////////////////
// ANALOG PEDALS
//////////////////////////////////////////////////

const int throttlePin = 32;
const int brakePin = 35;

//////////////////////////////////////////////////
// ENCODER
//////////////////////////////////////////////////

const int encoderA = 25;
const int encoderB = 26;

volatile int encoderPos = 0;
volatile uint8_t lastState = 0;

//////////////////////////////////////////////////
// TIMING
//////////////////////////////////////////////////

unsigned long lastSend = 0;
const int sendInterval = 20;

char message[64];

//////////////////////////////////////////////////
// ENCODER ISR
//////////////////////////////////////////////////

void IRAM_ATTR encoderISR()
{
    uint8_t a = digitalRead(encoderA);
    uint8_t b = digitalRead(encoderB);

    uint8_t state = (a << 1) | b;
    uint8_t transition = (lastState << 2) | state;

    switch (transition)
    {
        case 0b0001:
        case 0b0111:
        case 0b1110:
        case 0b1000:
            encoderPos++;
            break;

        case 0b0010:
        case 0b0100:
        case 0b1101:
        case 0b1011:
            encoderPos--;
            break;
    }

    lastState = state;
}

//////////////////////////////////////////////////
// SETUP
//////////////////////////////////////////////////

void setup()
{
    Serial.begin(115200);

    analogReadResolution(12);

    pinMode(encoderA, INPUT_PULLUP);
    pinMode(encoderB, INPUT_PULLUP);

    lastState = (digitalRead(encoderA) << 1) | digitalRead(encoderB);

    attachInterrupt(digitalPinToInterrupt(encoderA), encoderISR, CHANGE);
    attachInterrupt(digitalPinToInterrupt(encoderB), encoderISR, CHANGE);

    WiFi.mode(WIFI_AP);

    bool result = WiFi.softAP(apSSID, apPassword);

    if (result)
        Serial.println("Access Point Started");
    else
        Serial.println("AP FAILED");

    Serial.print("ESP32 AP IP: ");
    Serial.println(WiFi.softAPIP());

    udp.begin(udpPort);

    Serial.println("UDP Ready");
}

//////////////////////////////////////////////////
// LOOP
//////////////////////////////////////////////////

void loop()
{
    //////////////////////////////////////////////////
    // RECEIVE
    //////////////////////////////////////////////////

    int packetSize = udp.parsePacket();

    if (packetSize)
    {
        char incoming[32];

        int len = udp.read(incoming, sizeof(incoming) - 1);

        if (len > 0)
            incoming[len] = 0;

        String msg = String(incoming);

        Serial.print("RX: ");
        Serial.println(msg);

        if (msg == "HELLO")
        {
            headsetIP = udp.remoteIP();
            headsetConnected = true;

            Serial.print("HEADSET IP: ");
            Serial.println(headsetIP);
        }
    }

    //////////////////////////////////////////////////
    // SEND
    //////////////////////////////////////////////////

    unsigned long now = millis();

    if (now - lastSend >= sendInterval)
    {
        lastSend = now;

        //////////////////////////////////////////////////
        // PEDALS
        //////////////////////////////////////////////////

        int throttle = analogRead(throttlePin);
        int brake = analogRead(brakePin);

        //////////////////////////////////////////////////
        // ENCODER
        //////////////////////////////////////////////////

        noInterrupts();
        int pos = encoderPos;
        interrupts();

        //////////////////////////////////////////////////
        // OPTIONAL CENTER DRIFT CORRECTION
        //////////////////////////////////////////////////

        if (abs(pos) <= 2)
            pos = 0;

        //////////////////////////////////////////////////
        // SCALE
        //////////////////////////////////////////////////

        float steering = pos / 118.0f;

        steering = constrain(steering, -1.0f, 1.0f);

        //////////////////////////////////////////////////
        // SEND STRING
        //////////////////////////////////////////////////

        snprintf(message, sizeof(message), "%.3f,%d,%d", steering, throttle, brake);

        //////////////////////////////////////////////////
        // DEBUG
        //////////////////////////////////////////////////

        static unsigned long lastDebug = 0;

        if (millis() - lastDebug > 500)
        {
            lastDebug = millis();

            Serial.print("ENCODER: ");
            Serial.print(pos);

            Serial.print(" | TX -> ");
            Serial.print(headsetIP);

            Serial.print(" : ");
            Serial.println(message);
            Serial.println(pos);
        }

        //////////////////////////////////////////////////
        // UDP SEND
        //////////////////////////////////////////////////

        if (!headsetConnected)
            return;

        udp.beginPacket(headsetIP, udpPort);
        udp.write((uint8_t*)message, strlen(message));
        udp.endPacket();
    }
}
