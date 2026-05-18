#include <OneWire.h>
#include <DallasTemperature.h>

// DS18B20 temperature sensor
#define ONE_WIRE_BUS 4
OneWire oneWire(ONE_WIRE_BUS);
DallasTemperature sensors(&oneWire);

// TDS setup
#define TDS_SENSOR_PIN 34
#define VREF 3.3
#define SCOUNT 30
int analogBuffer[SCOUNT];
int analogBufferIndex = 0;

// TDS Power control
#define TDS_POWER_POS 33
#define TDS_POWER_NEG 32

// pH setup
#define PH_SENSOR_PIN 35

// Global values
float temperature = 25.0;
float tdsValue = 0.0;
float pHValue = 7.0;

unsigned long lastReadTime = 0;

void setup() {
  Serial.begin(115200);

  pinMode(TDS_POWER_POS, OUTPUT);
  pinMode(TDS_POWER_NEG, OUTPUT);

  digitalWrite(TDS_POWER_POS, HIGH);  
  digitalWrite(TDS_POWER_NEG, LOW);

  analogReadResolution(12); // ESP32 dùng 0–4095
  sensors.begin();          // Khởi động cảm biến nhiệt độ
  Serial.println("Waitting......");
  delay(2000);
}

int getMedianNum(int bArray[], int iFilterLen) {
  int bTab[iFilterLen];
  for (int i = 0; i < iFilterLen; i++) bTab[i] = bArray[i];
  for (int i = 0; i < iFilterLen - 1; i++) {
    for (int j = i + 1; j < iFilterLen; j++) {
      if (bTab[i] > bTab[j]) {
        int temp = bTab[i];
        bTab[i] = bTab[j];
        bTab[j] = temp;
      }
    }
  }
  return bTab[(iFilterLen - 1) / 2];
}

void loop() {
  unsigned long now = millis();
  if (now - lastReadTime >= 1000) {
    lastReadTime = now;

    // === Đọc nhiệt độ ===
    sensors.requestTemperatures();
    temperature = sensors.getTempCByIndex(0);

    // === Bật nguồn TDS ===
    delayMicroseconds(500); // thời gian ổn định

    // Đọc TDS
    for (int i = 0; i < SCOUNT; i++) {
      analogBuffer[i] = analogRead(TDS_SENSOR_PIN);
      delay(10);
    }

    // Tính toán TDS
    int median = getMedianNum(analogBuffer, SCOUNT);
    float voltage = median * (float)VREF / 4095.0;
    float compensationCoefficient = 1.0 + 0.02 * (temperature - 25.0);
    float compensationVoltage = voltage / compensationCoefficient;
    tdsValue = (133.42 * pow(compensationVoltage, 3)
                - 255.86 * pow(compensationVoltage, 2)
                + 857.39 * compensationVoltage) * 0.5;

    // === Đọc pH ===
    int phAnalog = analogRead(PH_SENSOR_PIN);
    float phVoltage = phAnalog * (3.3 / 4095.0);
    pHValue = 3.5 * phVoltage;

    // === In trên 1 dòng ===
    Serial.print("Temp: ");
    Serial.print(temperature, 1);
    Serial.print(" °C | TDS ADC: ");
    Serial.print(median);
    Serial.print(" | TDS: ");
    Serial.print(tdsValue, 0);
    Serial.print(" ppm | pH ADC: ");
    Serial.print(phAnalog);
    Serial.print(" | pH: ");
    Serial.println(pHValue, 2);

  }
}
