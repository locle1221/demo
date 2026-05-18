float calibration = 21.34; //change this value to calibrate
const int analogInPin = 32;
int sensorValue = 0;
unsigned long int avgValue;
float b;
int buf[10],temp;
void setup() {
  Serial.begin(115200);
}
void loop() {
  for(int i=0;i<10;i++)
  {
    buf[i]=analogRead(analogInPin);
    delay(30);
  }
  for(int i=0;i<9;i++)
  {
    for(int j=i+1;j<10;j++)
    {
      if(buf[i]>buf[j])
      {
        temp=buf[i];
        buf[i]=buf[j];
        buf[j]=temp;
      }
    }
  }
  avgValue=0;
  for(int i=0;i<10;i++)
      avgValue+=buf[i];
  float pHVol=(float)avgValue*3.3/4095/10;
  float phValue = -5.70 * pHVol + calibration;
  Serial.print("Analog Read = ");
  Serial.print(avgValue/10);
  Serial.print("\tsensor = ");
  Serial.println(phValue);
  delay(500);
}