#include <WiFi.h>
#include <HTTPClient.h>
#include "time.h"
#include <string>
#include <TaskScheduler.h>

// WiFi credentials
const char* ssid = "ADMIN-PC 5222";
const char* password = "12345678";

// Google Script URL
const char* serverName = "https://script.google.com/macros/s/AKfycbzbAZiiME3s_p4FJxY29umG-oUojY2y2d2pL8BuOoPaKDFilYOQ6dyTVuOmdEkInV0Rbw/exec";

Scheduler runner;

float ph = 0;
int tds = 0;
float temp = 0;
int hour = 0, month = 0;
String URL;


void Read_pH();
void Read_TDS();
void Read_Temp();
// void Read_Time();
void Calculate();
void SendToSheet();

Task Task_Read_pH(     1000, TASK_FOREVER, &Read_pH    , &runner);
Task Task_Read_TDS(    1000, TASK_FOREVER, &Read_TDS   , &runner);
Task Task_Read_Temp(   1000, TASK_FOREVER, &Read_Temp  , &runner);
// Task Task_Read_Time(   1000, TASK_FOREVER, &Read_Time  , &runner);
// Task Task_Calculate(  10000, TASK_FOREVER, &Calculate  , &runner);
Task Task_SendToSheet(10000, TASK_FOREVER, &SendToSheet, &runner);

// Lấy giờ và tháng
void updateTime() {
  time_t now = time(nullptr);
  struct tm *timeinfo = localtime(&now);
  hour = timeinfo->tm_hour;
  month = timeinfo->tm_mon + 1;
}

void setupTime() {
  configTime(7 * 3600, 0, "pool.ntp.org", "time.nist.gov"); // GMT+7
  while (time(nullptr) < 100000) {
    delay(500);
    Serial.print(".");
  }
  Serial.println("\nĐã đồng bộ thời gian.");
}

// Random giá trị
float randomPH() {
  return random(650, 740) / 100.0;
}

int randomTDS() {
  return random(80, 400);
}

float randomTemp(int hour, int month) {
  float tMin = 24, tMax = 30;

  if (month >= 3 && month <= 5) {
    tMin = 26; tMax = 34;
  } else if (month >= 12 || month <= 2) {
    tMin = 22; tMax = 28;
  }

  if (hour < 6 || hour > 20) {
    tMin -= 2; tMax -= 2;
  } else if (hour >= 12 && hour <= 15) {
    tMin += 2; tMax += 2;
  }

  return random((int)(tMin * 10), (int)(tMax * 10)) / 10.0;
}



// Các hàm Task
void Read_pH() {
  updateTime();
  ph = randomPH();
}

void Read_TDS() {
  tds = randomTDS();
}

void Read_Temp() {
  temp = randomTemp(hour, month);
}

void Calculate() {
  time_t now = time(nullptr);
  struct tm *timeinfo = localtime(&now);
  char buffer_url[1000];
  sprintf(buffer_url,"?mode=write&ph=%.2f&tds=%d&temp=%.1f&datetime=%02d/%02d/%04d_%02d:%02d:%02d",
              ph, tds, temp,             
              timeinfo->tm_mday,
              timeinfo->tm_mon + 1,
              timeinfo->tm_year + 1900,
              timeinfo->tm_hour,
              timeinfo->tm_min,
              timeinfo->tm_sec);
  URL = String(buffer_url);
}

void SendToSheet() {

  if (WiFi.status() == WL_CONNECTED) {
    HTTPClient http;
    Calculate();
    String url = String(serverName) + URL ;
    Serial.println(url);
    http.begin(url);
    int httpResponseCode = http.GET();
    if (httpResponseCode > 0) {
      Serial.println("✅ Đã gửi dữ liệu lên Google Sheet.");
    } else {
      Serial.printf("❌ Lỗi gửi: %d\n", httpResponseCode);
    }
    http.end();
  } else {
    Serial.println("⚠️ Mất kết nối WiFi.");
  }
}

void setup() {
  Serial.begin(115200);
  WiFi.begin(ssid, password);
  Serial.print("Đang kết nối WiFi");

  while (WiFi.status() != WL_CONNECTED) {
    delay(500);
    Serial.print(".");
  }
  Serial.println("\nĐã kết nối WiFi");

  setupTime();
  runner.enableAll();
}

void loop() {
  runner.execute();
}
