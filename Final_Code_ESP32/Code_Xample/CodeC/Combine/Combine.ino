/* Chương trình này hạn chế dùng lệnh delay hết sức có thể; vì
-  Nếu delay thì toàn bộ hệ thống sẽ dừng lại => các tiến trình cũng sẽ dừng lại chờ => gây ra lỗi đo
-  Muốn dùng delay thì dùng milies để canh thời gian, TUYỆT ĐỐI KHÔNG CÓ DELAY
*/

// ~~~~~~~~~~~~~~~~~~~~~Khai báo thư viện cần thiết~~~~~~~~~~~~~~~~~~~~~~~~~~~~
#include <EEPROM.h>
#include <WiFi.h>
#include <HTTPClient.h>
#include "time.h"
#include <string>
#include <TaskScheduler.h>
#include <TimeLib.h>
#include <WiFiUdp.h>
#include <Wire.h>
#include <Adafruit_GFX.h>
#include <Adafruit_SSD1306.h>
#include <OneWire.h>
#include <DallasTemperature.h>
// ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~




// ~~~~~~~~~Định nghĩa các giá trị, ngưỡng cho phép, các biến hằng số~~~~~~~~~~
#define SCREEN_WIDTH 128                  // Chiều rộng của OLED
#define SCREEN_HEIGHT 64                  // Chiều cao của OLED
#define PIN_pH 35                         // Định nghĩa chân dùng để đo pH
#define PIN_TDS 34                        // Định nghĩa chân dùng để đo tds
#define PIN_Temp 4                        // Định nghĩa chân dùng để đo Temp
#define BTN 12                            // Chân nút nhấn
#define MAX_Data 10                       // Số lượng dữ liệu lưu trong 1 mảng
#define DEBOUNCE_DELAY 100                // Thời gian chống nhiễu, dội ngược khi nhấn nút

#define AREF_VOLTAGE 4.3
#define PH_CALIBRATION 21.40
#define EC_CALIBRATION 1.0

const char* ssid = "ADMIN-PC 5222";       // Tên Wifi
const char* password = "12345678";        // Mật khẩu Wifi
// Đường dẫn đến google Script
const char* serverName = "https://script.google.com/macros/s/AKfycbzbAZiiME3s_p4FJxY29umG-oUojY2y2d2pL8BuOoPaKDFilYOQ6dyTVuOmdEkInV0Rbw/exec";
// ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~




// ~~~~~~Khai báo các biến đo dữ liệu, mảng lưu giá trị và các đơn vị~~~~~~~~~~
Adafruit_SSD1306 display(SCREEN_WIDTH, SCREEN_HEIGHT, &Wire, -1); 
OneWire oneWire(PIN_Temp);
DallasTemperature tempSensor(&oneWire);
Scheduler runner;                                                                                       // Khai báo biến gốc xử lý tiến trình

String URL;                                                                                             // Biến để gửi serverName kết hợp với các dữ liệu đo được
String Real_time;
static const char ntpServerName[] = "us.pool.ntp.org";
const int timeZone = 7;                                                                                 // Việt Nam ở múi giờ +7
time_t prevDisplay = 0;                                                                                 // 
unsigned int localPort = 8888;                                                                          // Cổng port để lấy truy cập

bool state_BTN = false;
bool lastState_BTN = HIGH;

int pre_data_temp= 25;
int cnt_data_ph = 0, cnt_data_tds = 0, cnt_data_temp = 0;                                               // Biến đếm số lượng data của các mảng dữ liệu tương ứng
float arr_pH[MAX_Data], arr_tds[MAX_Data], arr_temp[MAX_Data];                                          // Mảng lưu các giá trị đo được
float data_ph = 0, data_tds = 0, data_temp = 0;                                                         // Các biến đo dữ liệu từ pH, tds và temp

int Time_Hours = 0, Time_Minutes = 0, Time_Second = 0, Time_Day = 0, Time_Month = 0, Time_Year = 0;     // Các biến thời gian: giờ:phút:giây vad ngày/thánh/năm

WiFiUDP udp;
const int NTP_PACKET_SIZE = 48; 
byte packetBuffer[NTP_PACKET_SIZE]; 
WiFiUDP Udp;

bool done_ph = false, done_tds = false, done_temp = false, state_read = false;

// ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~





// ~~~~~~~~~~~~~~~~~~~~~~~~~Khai báo các hàm xử lý~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
void init_OLED();
void init_RealTime();

time_t getNtpTime();
void sendNTPpacket(IPAddress &address);

void handle_BTN();

void Read_pH();
void Read_TDS();
void Read_Temp();
void CheckReadSensor();
void DisplayData();
void RealTime();

void SendDataToSheet();
void Calculate();
void CheckConnectInternet();
void Connect_Internet();

// ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
Task ReadSensor_pH(100       , TASK_FOREVER, &Read_pH             , &runner, true);
Task ReadSensor_TDS(100      , TASK_FOREVER, &Read_TDS            , &runner, true);
Task ReadSensor_Temp(100     , TASK_FOREVER, &Read_Temp           , &runner, true);
Task CheckRead(DEBOUNCE_DELAY, TASK_FOREVER, &CheckReadSensor     , &runner, true);
Task Display(1000            , TASK_FOREVER, &DisplayData         , &runner, true);
Task Internet(1000           , TASK_FOREVER, &CheckConnectInternet, &runner, true);
Task SendData(100            , TASK_FOREVER, &SendDataToSheet     , &runner, true);
Task Task_BTN(DEBOUNCE_DELAY , TASK_FOREVER, &handle_BTN          , &runner, true);
// ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~




// ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~Các hàm xử lý~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
void init_OLED()  // DONE
{
  if (!display.begin(SSD1306_PAGEADDR, 0x3C)) {
    Serial.println("\nKhởi tạo OLED thất bại!");          // In ra Serial Khởi tạo OLED thất bại, reset hệ thống
    while (1);
  }
  display.clearDisplay();
  display.setTextColor(SSD1306_WHITE);
  display.setTextSize(1);
}

void init_RealTime()   // DONE
{
  if(!WiFi.status() == WL_CONNECTED){
    Connect_Internet();
  }else{
    Udp.begin(localPort);
    setSyncProvider(getNtpTime);
    setSyncInterval(300);
  }
}

void Connect_Internet()   // DONE
{
  if(WiFi.status() != WL_CONNECTED){
    WiFi.begin(ssid, password);
  }
}

void Read_pH()  //
{
  if(cnt_data_ph==MAX_Data)
  {
    cnt_data_ph=0;
    float sum = 0;
    for(int i = 0; i < MAX_Data; i++)
    {
      sum += arr_pH[i];
    }

    data_ph = sum/MAX_Data;
    done_ph = true;
    ReadSensor_pH.disable();
  } else 
  {
    int raw = analogRead(PIN_pH);
    float voltage = raw * 3.3 / 4096.0;
    // float ph = -5.70 * voltage + PH_CALIBRATION;
    arr_pH[cnt_data_ph] = -5.70 * voltage + PH_CALIBRATION;
    cnt_data_ph++;
  }
}

void Read_TDS()  //
{
  if(cnt_data_tds==MAX_Data)
  {
    cnt_data_tds=0;
    float sum = 0;
    for(int i = 0; i < MAX_Data; i++)
    {
      sum += arr_tds[i];
    }

    data_tds = sum/MAX_Data;
    done_tds = true;
    ReadSensor_TDS.disable();
  } else 
  {
    int raw = analogRead(PIN_TDS);
    float voltage = raw * AREF_VOLTAGE / 4096.0;
    // Dùng nhiệt độ gần nhất nếu chưa đủ mẫu
    float t = (cnt_data_tds > 0) ? pre_data_temp : 25.0;

    float tempCoef = 1.0 + 0.02 * (t - 25.0);
    // float ec = (voltage / tempCoef) * EC_CALIBRATION;
    arr_tds[cnt_data_tds] = (voltage / tempCoef) * EC_CALIBRATION;
    cnt_data_tds++;
  }
}

void Read_Temp()  //
{
  if(cnt_data_temp==MAX_Data)
  {
    cnt_data_temp=0;
    float sum = 0;
    for(int i = 0; i < MAX_Data; i++)
    {
      sum += arr_temp[i];
    }

    data_temp = sum/MAX_Data;
    done_temp = true;
    ReadSensor_Temp.disable();
  } else 
  {
    tempSensor.requestTemperatures();
    // float temp = tempSensor.getTempCByIndex(0);
    arr_temp[cnt_data_temp] = tempSensor.getTempCByIndex(0);
    cnt_data_temp++;
  }
}

void CheckReadSensor()
{
  if(done_ph && done_tds && done_temp && state_read)
  {
    state_read = false;
    done_ph = done_tds = done_temp = false;
    ReadSensor_pH.disable();
    ReadSensor_TDS.disable();
    ReadSensor_Temp.disable();

    Calculate();
    SendData.enable();
    CheckRead.disable();
  } else
  {
    if(!state_read)
    {
      ReadSensor_pH.enable();
      ReadSensor_TDS.enable();
      ReadSensor_Temp.enable();
      state_read = true;
    }
  }
}

void Calculate()    // DONE
{
  time_t now = time(nullptr);
  struct tm *timeinfo = localtime(&now);
  char buffer_url[1000];
  sprintf(buffer_url,"?mode=write&ph=%.2f&tds=%d&temp=%.1f&datetime=%02d/%02d/%04d_%02d:%02d:%02d",
              data_ph, data_tds, data_temp,             
              timeinfo->tm_mday,
              timeinfo->tm_mon + 1,
              timeinfo->tm_year + 1900,
              timeinfo->tm_hour,
              timeinfo->tm_min,
              timeinfo->tm_sec);
  URL = String(buffer_url);
  pre_data_temp = data_tds;
}

void SendDataToSheet()   // DONE
{
  if(WiFi.status() == WL_CONNECTED)
  {
    HTTPClient http;
    //
    // Calculate();
    //
    String url = String(serverName) + URL;
    http.begin(url);
    int httpResponseCode = http.GET();
    if (httpResponseCode > 0) {
      Serial.println("✅ Data sent to Google Sheet");
    } else {
      Serial.printf("❌ Error: %d\n", httpResponseCode);
    }
    http.end();
    SendData.disable();
    // Task_BTN.enable();
  } else
  {
    Serial.println("⚠️No Internet");
  }
}

void CheckConnectInternet()    // DONE
{
  if(! WiFi.status() == WL_CONNECTED)
  {
    Connect_Internet();
  }
}

void RealTime()  // DONE
{
  if(WiFi.status() == WL_CONNECTED)
  {
    if(timeStatus() != timeNotSet)
    {
      if(now() != prevDisplay)
      {
        prevDisplay = now();
        Time_Hours = hour();
        Time_Minutes = minute();
        Time_Second = second();
        Time_Day = day();
        Time_Month = month();
        Time_Year = year();
      }
    }
  } else 
  {
    Time_Second++;
    if(Time_Second == 60)
    {
      Time_Second = 0;
      Time_Minutes ++;
      if(Time_Minutes == 60)
      {
        Time_Minutes = 0;
        Time_Hours ++;
        if(Time_Hours == 24)
        {
          Time_Hours = 0;
          if(Time_Month == 1 || Time_Month == 3 || Time_Month == 5 || Time_Month == 7 || Time_Month == 8 || Time_Month == 10 || Time_Month == 12)
          {
            if(Time_Day < 31)  Time_Day ++;
            else
            {
              Time_Day = 1;
              if(Time_Month == 12)
              {
                Time_Month = 1;
                Time_Year ++;
              } else Time_Month ++;
            }
          } else if (Time_Month == 4 || Time_Month == 6 || Time_Month == 9 || Time_Month == 11)
          {
            if(Time_Day < 30) Time_Day ++;
            else
            {
              Time_Day = 1;
              Time_Month ++;
            }
          } else
          {
            if(Time_Year % 100 != 0 && Time_Year % 4 == 0)
            {
              if(Time_Day < 29)  Time_Day ++;
              else
              {
                Time_Day = 1;
                Time_Month ++;
              }
            } else
            {
              if(Time_Day < 28) Time_Day ++;
              else
              {
                Time_Day = 1;
                Time_Month ++;
              }
            }
          }
        }
      }
    }
  }

  // In ra thời gian thực ra Serial: hh:mm:ss - d.m.y   : giờ:phút"giây - ngày/tháng/năm
  Real_time = String(Time_Hours) + ":" + String(Time_Minutes) + ":" + String(Time_Second) + " - " + String(Time_Day) + "/" + String(Time_Month) + "/" + String(Time_Year);



}

void DisplayData()
{
  String ShowSerial;

  char buffer_data[1000];
  char buffer_time[1000];
  sprintf(buffer_data,"pH = %5.2f; tds = %5.2f; temp = %5.2f", data_ph, data_tds, data_temp);
  sprintf(buffer_time, "Time:%02d/%02d/%04d_%02d:%02d:%02d", Time_Day, Time_Month, Time_Year, Time_Hours, Time_Minutes, Time_Second);

  ShowSerial = String(buffer_data) + "\t" + String(buffer_time);
  Serial.println(ShowSerial);
  

  // display.fillRect(0, 56, 128, 8, SSD1306_BLACK);
  // display.setCursor(0, 56);    display.println( String(stateU2 ? RealTime : ""));
  // display.display();
}

time_t getNtpTime() // DONE
{
  IPAddress ntpServerIP; 
  while (Udp.parsePacket() > 0) ; 
  WiFi.hostByName(ntpServerName, ntpServerIP);
  sendNTPpacket(ntpServerIP);
  uint32_t beginWait = millis();
  while (millis() - beginWait < 1500) {
    int size = Udp.parsePacket();
    if (size >= NTP_PACKET_SIZE) {
      Udp.read(packetBuffer, NTP_PACKET_SIZE);  
      unsigned long secsSince1900;
      secsSince1900 =  (unsigned long)packetBuffer[40] << 24;
      secsSince1900 |= (unsigned long)packetBuffer[41] << 16;
      secsSince1900 |= (unsigned long)packetBuffer[42] << 8;
      secsSince1900 |= (unsigned long)packetBuffer[43];
      return secsSince1900 - 2208988800UL + timeZone * SECS_PER_HOUR;
    }
  }
  return 0; 
}

void sendNTPpacket(IPAddress &address) // DONE
{
  memset(packetBuffer, 0, NTP_PACKET_SIZE);
  packetBuffer[0] = 0b11100011;  
  packetBuffer[1] = 0;    
  packetBuffer[2] = 6;     
  packetBuffer[3] = 0xEC;  
  packetBuffer[12] = 49;
  packetBuffer[13] = 0x4E;
  packetBuffer[14] = 49;
  packetBuffer[15] = 52;
  Udp.beginPacket(address, 123); 
  Udp.write(packetBuffer, NTP_PACKET_SIZE);
  Udp.endPacket();
}

void handle_BTN()
{
  bool currentStatu_BTN = digitalRead(BTN);
  if(currentStatu_BTN == LOW && lastState_BTN == HIGH)
  {
    state_BTN = !state_BTN;
    Serial.println(state_BTN ? "Chế độ đo....." : "Chế độ tắt");
    if(state_BTN)
    {
      CheckRead.enable();
      // Task_BTN.disable();
    } else
    {
      ReadSensor_pH.disable();
      ReadSensor_TDS.disable();
      ReadSensor_Temp.disable();
      Display.disable();
      SendData.disable();
    }
  }
  lastState_BTN = currentStatu_BTN;
}

// ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~



// ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~Set up và Loop~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
void setup() {
  // put your setup code here, to run once:
  Serial.begin(115200);
  Wire.begin();
  runner.addTask(ReadSensor_pH);
  runner.addTask(ReadSensor_TDS);
  runner.addTask(ReadSensor_Temp);
  runner.addTask(Display);
  runner.addTask(Internet);
  runner.addTask(SendData);
  runner.addTask(Task_BTN);
  runner.addTask(CheckRead);

  init_OLED();

  //Internet.enable();
  Task_BTN.enable();
}

void loop() {
  // put your main code here, to run repeatedly:
  runner.execute();
}
// ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~