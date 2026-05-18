#include <OneWire.h>
#include <DallasTemperature.h>
#include <TaskScheduler.h>
#include <WiFi.h>
#include <HTTPClient.h>
#include "time.h"
#include <string>

#include <Wire.h>
#include <Adafruit_GFX.h>
#include <Adafruit_SH110X.h>
#include <ESP32Firebase.h>

// ==== OLED ====
#define SCREEN_WIDTH 128
#define SCREEN_HEIGHT 64
#define OLED_RESET -1

Adafruit_SH1106G display = Adafruit_SH1106G(SCREEN_WIDTH, SCREEN_HEIGHT, &Wire, OLED_RESET);


// ==== Wifi ====
const char* ssid = "ADMIN-PC 5222";
const char* password = "12345678";
bool Internet_connect = false;
#define LED_PIN 13

// ==== Firebase URL ====
#define REFERENCE_URL "https://example-for-connect-default-rtdb.asia-southeast1.firebasedatabase.app/" 
Firebase firebase(REFERENCE_URL);
// Cờ báo cần gửi dữ liệu
volatile bool needSend = false;

// ==== DS18B20 ====
#define ONE_WIRE_BUS 4
OneWire oneWire(ONE_WIRE_BUS);
DallasTemperature sensors(&oneWire);
float temperature = 25.0;

// ==== TDS ====
#define TDS_SENSOR_PIN 34
#define VREF 3.3
#define SCOUNT 100
int analogBuffer[SCOUNT];
int analogIndex = 0;
bool tdsBufferFilled = false;
float tdsValue = 0.0;

// ==== pH ====
#define PH_SENSOR_PIN 35
float pHValue = 7.0;

// ==== Biến toàn cục để quản lý trạng thái gửi dữ liệu ====
bool isSending = false;
unsigned long sendStartTime = 0;


// === Biến toàn cục về thời gian ===
int hours = 0   , minute = 0, second = 0;
int years = 2025, months = 10, days   = 1;
const char* months_of_years[] = {
    "Jan", "Feb", "Mar", "Apr", "May", "Jun",
    "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"
};

const char* days_of_months[] = {
    "1st", "2nd", "3rd", "4th", "5th", "6th", "7th", "8th", "9th", "10th",
    "11th", "12th", "13th", "14th", "15th", "16th", "17th", "18th", "19th", "20th",
    "21st", "22nd", "23rd", "24th", "25th", "26th", "27th", "28th", "29th", "30th", "31st"
};

void Init_OLED()
{
  if (!display.begin(0x3C)) {
    Serial.println("SH1106 allocation failed");
    for(;;);
  }

  display.clearDisplay();
  display.setTextColor(SH110X_WHITE);
  display.setTextSize(2);
  display.setCursor(0, 0);
  display.println("QC Water");
  display.setTextSize(1);
  display.println("1.3 inch OLED");
  display.println("Initialized!");
  display.display();
  delay(5000);
  Serial.println("OLED initialized!");
}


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
void DisplayOLED();
void CheckInternet();
void RealTime();
void SendDataToFirebase();

// Task definitions (interval, delay, callback, repeat)
Task t1(1000, TASK_FOREVER, &taskReadTemp);      // Read temperature mỗi 1s
Task t2(1000, TASK_FOREVER, &taskReadPH);        // Read pH mỗi 1s
Task t3(10  , TASK_FOREVER, &taskSampleTDS);     // Lấy mẫu TDS mỗi 10ms
Task t4(1000, TASK_FOREVER, &taskComputeTDS);    // Tính TDS mỗi 1s
Task t5(50  , TASK_FOREVER, &DisplayOLED);       // In ra OLED
Task t6(10000, TASK_FOREVER, &CheckInternet);     // Internet và Timing
Task t7(1000*60, TASK_FOREVER, &SendDataToFirebase);    // Gửi dữ liệu lên firebase
Task t8(1000, TASK_FOREVER, &RealTime);

// ==== Setup ====
void setup() {
  Serial.begin(115200);

  pinMode(LED_PIN, OUTPUT);
  digitalWrite(LED_PIN, LOW);

  analogReadResolution(12);

  sensors.begin();
  Init_OLED();
  WiFi.mode(WIFI_STA);
  WiFi.begin(ssid, password);

  // Add task vào scheduler
  runner.init();
  runner.addTask(t1);
  runner.addTask(t2);
  runner.addTask(t3);
  runner.addTask(t4);
  runner.addTask(t5);
  runner.addTask(t6);
  runner.addTask(t7);
  runner.addTask(t8);

  xTaskCreatePinnedToCore(FirebaseTask, "FirebaseTask", 8192, NULL, 1, NULL, 1);
  // Enable tasks
  t1.enable();
  t2.enable();
  t3.enable();
  t4.enable();
  t5.enable();
  t6.enable();
  t7.enable();
  t8.enable();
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

// ------------- Time -------------------------

void setupTime() {
  configTime(7 * 3600, 0, "pool.ntp.org", "time.nist.gov"); // GMT+7
  while (time(nullptr) < 100000) {}

  time_t now = time(nullptr);
  struct tm *timeinfo = localtime(&now);

  hours  = timeinfo->tm_hour;
  minute = timeinfo->tm_min;
  second = timeinfo->tm_sec;
  years  = timeinfo->tm_year + 1900;
  months = timeinfo->tm_mon + 1;
  days   = timeinfo->tm_mday;
}

void DisplayOLED()
{
  time_t now = time(nullptr);
  struct tm *timeinfo = localtime(&now);

  // Hiển thị thời gian: DD/MM/YYYY HH:MM:SS
  char buffer[30];
  strftime(buffer, sizeof(buffer), "%d/%m/%Y %H:%M:%S", timeinfo);
  // In ra Serial kết quả từng giây
  // Serial.print("[");
  // Serial.print(buffer);
  // Serial.print("] ");

  // Serial.print("Temp: ");
  // Serial.print(temperature, 1);
  // Serial.print(" °C | TDS: ");
  // Serial.print(tdsValue, 0);
  // Serial.print(" ppm | pH: ");
  // Serial.println(pHValue, 2);

  // In ra OLED
  display.clearDisplay();

  // Header
  display.setTextSize(2);
  display.setTextColor(SH110X_WHITE);
  display.setCursor(0, 0);
  display.println(" QC WATER");

  display.setTextSize(1);
  display.setCursor(0, 15);
  display.print("pH   : ");  display.print(pHValue, 2);
  
  display.setCursor(0, 25);
  display.print("Temp : ");  display.print(temperature); display.print("*C");

  display.setCursor(0, 35);
  display.print("TDS  : ");  display.print(tdsValue);     display.print("ppm");

  display.setTextSize(0.5);
  display.setCursor(0, 45);
  display.print(buffer);

  // Footer
  display.setCursor(0, 56);
  display.println("Q.Huy + L.Tung");

  display.display();
  // delay(50); 
}


// ------------- Internet and Realtime-------------------------
void Connect_Internet(){
  if (WiFi.status() != WL_CONNECTED) {
    // WiFi.begin(ssid, password);
    WiFi.reconnect();
  }
}

void CheckInternet()
{
  if(WiFi.status() != WL_CONNECTED) {
    Connect_Internet();
    digitalWrite(LED_PIN, HIGH);
  }else digitalWrite(LED_PIN, LOW);
}

void RealTime()
{
  if(WiFi.status() != WL_CONNECTED || minute != 0) 
  {
    second++;
    if(second==60){
      second=0;
      minute++;
      if(minute==60){
        minute=0;
        hours++;
        if(hours==24){
          hours=0;
          if(months == 1 || months == 3 || months == 5 || months == 7 || months == 8 || months == 10 || months == 12){
            if(days < 31) days++;
            else {
              days = 1;
              if(months == 12){
                months = 1;
                years ++;
              }
              else months ++;
            }
          }
          else if (months == 4 || months == 6 || months == 9 || months == 11){
            if(days < 30) days++;
            else {
              days = 1;
              months ++;
            }
          }
          else{
            if(years%100 != 0 && years % 4 == 0){
              if(days < 29) days++;
              else{
                days = 1;
                months++;
              }
            }
            else{
              if(days < 28) days;
              else{
                days=1;
                months++;
              }
            }
          }
        }
      }
    }
  }
  else if(Internet_connect && minute == 0 && second < 2)
  {
    time_t now = time(nullptr);
    struct tm *timeinfo = localtime(&now);

    hours  = timeinfo->tm_hour;
    minute = timeinfo->tm_min;
    second = timeinfo->tm_sec;
    years  = timeinfo->tm_year + 1900;
    months = timeinfo->tm_mon + 1;
    days   = timeinfo->tm_mday;
  }
  else if (WiFi.status() == WL_CONNECTED)
  {
    setupTime();
    Internet_connect = true;
  }
}


///////////////////////////////

void SendDataToFirebase()
{
  needSend = true;  // chỉ bật cờ, không gửi trực tiếp
}


// ================== Task Firebase =====================
void FirebaseTask(void *pvParameters) {
  for(;;) {
    if (needSend && WiFi.status() == WL_CONNECTED) {
      needSend = false;  // reset cờ

      String URL = "Data/" + String(years) + "/" + months_of_years[months-1] + "/" 
                             + days_of_months[days-1] + "/" + String(hours);

      firebase.setInt(URL + "/TDS", tdsValue);      
      firebase.setFloat(URL + "/Temp", temperature);  
      firebase.setFloat(URL + "/pH", pHValue);  

      Serial.print("🔥 Data sent to Firebase!");
      Serial.print("Temp: ");        Serial.print(temperature, 1);
      Serial.print(" °C | TDS: ");   Serial.print(tdsValue, 0);
      Serial.print(" ppm | pH: ");   Serial.println(pHValue, 2);
    }

    vTaskDelay(100 / portTICK_PERIOD_MS); // nghỉ 100ms
  }
}