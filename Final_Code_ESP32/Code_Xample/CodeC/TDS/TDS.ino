const int TdsSensorPin = 32;  // Chọn chân ADC1 như GPIO32
float voltage, tdsValue;

void setup() {
  Serial.begin(115200);
}

void loop() {
  int sensorValue = analogRead(TdsSensorPin);
  voltage = sensorValue * (3.3 / 4095.0); // ESP32 có ADC 12-bit (0–4095) và dùng 3.3V
  tdsValue = (133.42 * voltage * voltage * voltage 
             - 255.86 * voltage * voltage 
             + 857.39 * voltage) * 0.5;

  Serial.print("Analog Read: ");
  Serial.print(sensorValue);
  Serial.print("\tTDS: ");
  Serial.print(tdsValue);
  Serial.println(" ppm");

  delay(1000);
}
