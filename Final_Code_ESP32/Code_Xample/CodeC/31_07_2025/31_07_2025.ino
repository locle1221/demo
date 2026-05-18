#include <OneWire.h>
#include <DallasTemperature.h>
#include <TaskScheduler.h>
#include <WiFi.h>
#include <HTTPClient.h>
#include "time.h"
#include <string>

// ==== Wifi ====
const char* ssid = "BINH_AN";
const char* password = "hkcn35725";

// ==== Google Script URL ====
const char* serverName = "https://script.google.com/macros/s/AKfycbzbAZiiME3s_p4FJxY29umG-oUojY2y2d2pL8BuOoPaKDFilYOQ6dyTVuOmdEkInV0Rbw/exec";

// ==== DS18B20 ====
#define ONE_WIRE_BUS 4
OneWire oneWire(ONE_WIRE_BUS);
DallasTemperature sensors(&oneWire);
float temperature = 25.0;

// ==== TDS ====
#define TDS_SENSOR_PIN 34
#define VREF 3.3
#define SCOUNT 100
#define TDS_POWER_POS 33
#define TDS_POWER_NEG 32
int analogBuffer[SCOUNT];
int analogIndex = 0;
bool tdsBufferFilled = false;
float tdsValue = 0.0;

// ==== pH ====
#define PH_SENSOR_PIN 35
float pHValue = 7.0;

// Biến toàn cục để quản lý trạng thái gửi dữ liệu
bool isSending = false;
unsigned long sendStartTime = 0;
HTTPClient http;
String fullUrl;

//
int hour = 0, month = 0;
String URL;

// !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
bool read_ph= false, read_tds = false, read_temp = false;
float arr_temp[SCOUNT], arr_tds[SCOUNT], arr_ph[SCOUNT];
int cnt_temp = 0, cnt_tds = 0,  cnt_ph = 0;

void check_ReadSensor_Done() {
  if(read_ph && read_tds && read_temp) {
    read_temp = read_tds = read_ph = false;
    
    

  }
}

// !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!

// ==== Median ====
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

// ==== Scheduler ====
Scheduler runner;

// Task declarations
void taskReadTemp();
void taskReadPH();
void taskSampleTDS();
void taskComputeTDS();
void taskDisplay();
void SendToSheet();
void Calculate();

// Task definitions (interval, delay, callback, repeat)
Task t1(1000, TASK_FOREVER, &taskReadTemp);      // Read temperature mỗi 1s
Task t2(1000, TASK_FOREVER, &taskReadPH);        // Read pH mỗi 1s
Task t3(10, TASK_FOREVER, &taskSampleTDS);       // Lấy mẫu TDS mỗi 10ms
Task t4(1000, TASK_FOREVER, &taskComputeTDS);    // Tính TDS mỗi 1s
Task t5(1000, TASK_FOREVER, &taskDisplay);       // In ra mỗi 1s
Task Task_SendToSheet(10000, TASK_FOREVER, &SendToSheet);

// ==== Setup ====
void setup() {
  Serial.begin(115200);
  analogReadResolution(12);

  pinMode(TDS_POWER_POS, OUTPUT);
  pinMode(TDS_POWER_NEG, OUTPUT);
  digitalWrite(TDS_POWER_POS, HIGH);
  digitalWrite(TDS_POWER_NEG, LOW);

  sensors.begin();

  // WiFi.begin(ssid, password);
  // Serial.print("Đang kết nối WiFi");

  // while (WiFi.status() != WL_CONNECTED) {
  //   delay(500);
  //   Serial.print(".");
  // }
  // Serial.println("\nĐã kết nối WiFi");

  // setupTime();

  // Add task vào scheduler
  runner.init();
  runner.addTask(t1);
  runner.addTask(t2);
  runner.addTask(t3);
  runner.addTask(t4);
  runner.addTask(t5);
  runner.addTask(Task_SendToSheet);

  // Enable tasks
  t1.enable();
  t2.enable();
  t3.enable();
  t4.enable();
  t5.enable();
  // Task_SendToSheet.enable();
}

// ==== Loop ====
void loop() {
  runner.execute();  // Thực thi các task theo lịch
}

// ==== Task implementations ====
void taskReadTemp() {
  sensors.requestTemperatures();
  temperature = sensors.getTempCByIndex(0);
}

void taskReadPH() {
  int phAnalog = analogRead(PH_SENSOR_PIN);
  float phVoltage = phAnalog * (3.3 / 4095.0);
  pHValue = 3.5 * phVoltage;
}

void taskSampleTDS() {
  analogBuffer[analogIndex++] = analogRead(TDS_SENSOR_PIN);
  if (analogIndex >= SCOUNT) {
    analogIndex = 0;
    tdsBufferFilled = true;
  }
}

void taskComputeTDS() {
  if (!tdsBufferFilled) return;
  int median = getMedianNum(analogBuffer, SCOUNT);
  float voltage = median * (float)VREF / 4095.0;
  float compensationCoefficient = 1.0 + 0.02 * (temperature - 25.0);
  float compensationVoltage = voltage / compensationCoefficient;

  tdsValue = (133.42 * pow(compensationVoltage, 3)
              - 255.86 * pow(compensationVoltage, 2)
              + 857.39 * compensationVoltage) * 0.5;

  tdsBufferFilled = false;
}

void taskDisplay() {
  time_t now = time(nullptr);
  struct tm *timeinfo = localtime(&now);

  // Hiển thị thời gian: DD/MM/YYYY HH:MM:SS
  char buffer[30];
  strftime(buffer, sizeof(buffer), "%d/%m/%Y %H:%M:%S", timeinfo);
  Serial.print("[");
  Serial.print(buffer);
  Serial.print("] ");

  // Hiển thị giá trị cảm biến
  Serial.print("Temp: ");
  Serial.print(temperature, 1);
  Serial.print(" °C | TDS: ");
  Serial.print(tdsValue, 0);
  Serial.print(" ppm | pH: ");
  Serial.println(pHValue, 2);
}

// ------------- Time -------------------------

void setupTime() {
  configTime(7 * 3600, 0, "pool.ntp.org", "time.nist.gov"); // GMT+7
  while (time(nullptr) < 100000) {
    delay(500);
    Serial.print(".");
  }
  Serial.println("\nĐã đồng bộ thời gian.");
}

void Calculate() {
  time_t now = time(nullptr);
  struct tm *timeinfo = localtime(&now);
  char buffer_url[1000];
  sprintf(buffer_url,"?mode=write&ph=%.2f&tds=%d&temp=%.1f&datetime=%02d/%02d/%04d_%02d:%02d:%02d",
              pHValue, (int)tdsValue, temperature,             
              timeinfo->tm_mday,
              timeinfo->tm_mon + 1,
              timeinfo->tm_year + 1900,
              timeinfo->tm_hour,
              timeinfo->tm_min,
              timeinfo->tm_sec);
  URL = String(buffer_url);
}

void SendToSheet() {
  if (!isSending) {
    if (WiFi.status() == WL_CONNECTED) {
      // Tạo URL
      time_t now = time(nullptr);
      struct tm *timeinfo = localtime(&now);
      char buffer_url[1000];
      sprintf(buffer_url,"?mode=write&ph=%.2f&tds=%d&temp=%.1f&datetime=%02d/%02d/%04d_%02d:%02d:%02d",
              pHValue, (int)tdsValue, temperature,             
              timeinfo->tm_mday,
              timeinfo->tm_mon + 1,
              timeinfo->tm_year + 1900,
              timeinfo->tm_hour,
              timeinfo->tm_min,
              timeinfo->tm_sec);
      URL = String(buffer_url);
      fullUrl = String(serverName) + URL;

      http.begin(fullUrl);  // Bắt đầu khởi tạo
      sendStartTime = millis();
      isSending = true;     // Đánh dấu đang gửi
    } else {
      Serial.println("⚠️ Mất kết nối WiFi.");
    }
  } else {
    if (millis() - sendStartTime > 1000) {
      int httpResponseCode = http.GET();  // Gọi sau delay
      if (httpResponseCode > 0) {
        Serial.println("✅ Đã gửi dữ liệu lên Google Sheet.");
      } else {
        Serial.printf("❌ Lỗi gửi: %d\n", httpResponseCode);
      }
      http.end();         // Giải phóng bộ nhớ
      isSending = false;  // Đánh dấu xong
    }
  }
}