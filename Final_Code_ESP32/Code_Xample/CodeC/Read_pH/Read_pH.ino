#define PH_SENSOR_PIN 32
#define PH_before  35
unsigned long lastReadTime = 0;

void setup() {
  Serial.begin(115200);
  analogReadResolution(12); 
}

void loop() {
  unsigned long currentTime = millis();

  if (currentTime - lastReadTime >= 1000) {
    lastReadTime = currentTime;

    int analogValue = analogRead(PH_SENSOR_PIN); 
    float voltage = analogValue * (3.3 / 4095.0); 
    float pHValue = 3.5 * voltage;

    Serial.print("Analog 32: ");
    Serial.print(analogValue);
    Serial.print("  | Voltage: ");
    Serial.print(voltage, 3);
    Serial.print(" V  | pH: ");
    Serial.println(pHValue, 2);

    analogValue = analogRead(PH_before); 
    voltage = analogValue * (3.3 / 4095.0); 
    pHValue = 3.5 * voltage;

    Serial.print("Analog 35: ");
    Serial.print(analogValue);
    Serial.print("  | Voltage: ");
    Serial.print(voltage, 3);
    Serial.print(" V  | pH: ");
    Serial.println(pHValue, 2);
    Serial.print("\n\n\n");
  }
}
