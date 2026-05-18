#include <OneWire.h>
#include <DallasTemperature.h>

// -------------------- Cảm biến DS18B20 ---------------------
#define TDS_PWR_POS  33   // Vcc
#define TDS_PWR_NEG  32   // GND

#define ONE_WIRE_BUS 4
OneWire oneWire(ONE_WIRE_BUS);
DallasTemperature sensors(&oneWire);

// -------------------- Cảm biến TDS -------------------------
#define TdsSensorPin 34
#define VREF 3.3      // Điện áp tham chiếu của ESP32 (hoặc 5.0 nếu dùng 5V)
#define SCOUNT 30     // Số mẫu lấy trung vị

int analogBuffer[SCOUNT];
int analogBufferTemp[SCOUNT];
int analogBufferIndex = 0, copyIndex = 0;
float averageVoltage = 0;
float tdsValue = 0;
float temperature = 25;  // Giá trị nhiệt độ cập nhật từ DS18B20

// -------------------- Setup -------------------------
void setup() {
  Serial.begin(115200);

  pinMode(TdsSensorPin, INPUT);

  sensors.begin(); // Khởi động cảm biến nhiệt độ

  pinMode(TDS_PWR_POS, OUTPUT);
  pinMode(TDS_PWR_NEG, OUTPUT);

  delay(1000);
  digitalWrite(TDS_PWR_POS, HIGH);
  digitalWrite(TDS_PWR_NEG, LOW);
  delay(1000);
}

// -------------------- Loop chính -------------------------
void loop() {
  static unsigned long analogSampleTimepoint = millis();
  if (millis() - analogSampleTimepoint > 40U) {
    analogSampleTimepoint = millis();
    analogBuffer[analogBufferIndex] = analogRead(TdsSensorPin);
    analogBufferIndex++;
    if (analogBufferIndex == SCOUNT)
      analogBufferIndex = 0;
  }

  static unsigned long printTimepoint = millis();
  if (millis() - printTimepoint > 1000U) {
    printTimepoint = millis();

    // Đọc nhiệt độ
    sensors.requestTemperatures();
    float tempC = sensors.getTempCByIndex(0);
    if (tempC != DEVICE_DISCONNECTED_C) {
      temperature = tempC;
    } else {
      Serial.println("Lỗi: Không đọc được nhiệt độ");
      temperature = 25; // fallback
    }

    // Lọc trung vị giá trị analog
    for (copyIndex = 0; copyIndex < SCOUNT; copyIndex++)
      analogBufferTemp[copyIndex] = analogBuffer[copyIndex];

    averageVoltage = getMedianNum(analogBufferTemp, SCOUNT) * (float)VREF / 4096.0;

    // Bù nhiệt độ
    float compensationCoefficient = 1.0 + 0.02 * (temperature - 25.0);
    float compensationVoltage = averageVoltage / compensationCoefficient;

    // Tính giá trị TDS theo công thức từ DFRobot
    tdsValue = (133.42 * compensationVoltage * compensationVoltage * compensationVoltage
                - 255.86 * compensationVoltage * compensationVoltage
                + 857.39 * compensationVoltage) * 0.5;

    // In kết quả
    Serial.print("Temp: ");
    Serial.print(temperature, 1);
    Serial.print(" °C | Voltage: ");
    Serial.print(averageVoltage, 2);
    Serial.print(" V | TDS: ");
    Serial.print(tdsValue, 0);
    Serial.println(" ppm");
  }
}

// -------------------- Hàm lọc trung vị -------------------------
int getMedianNum(int bArray[], int iFilterLen) {
  int bTab[iFilterLen];
  for (byte i = 0; i < iFilterLen; i++)
    bTab[i] = bArray[i];

  int i, j, bTemp;
  for (j = 0; j < iFilterLen - 1; j++) {
    for (i = 0; i < iFilterLen - j - 1; i++) {
      if (bTab[i] > bTab[i + 1]) {
        bTemp = bTab[i];
        bTab[i] = bTab[i + 1];
        bTab[i + 1] = bTemp;
      }
    }
  }

  if ((iFilterLen & 1) > 0)
    bTemp = bTab[(iFilterLen - 1) / 2];
  else
    bTemp = (bTab[iFilterLen / 2] + bTab[iFilterLen / 2 - 1]) / 2;

  return bTemp;
}
