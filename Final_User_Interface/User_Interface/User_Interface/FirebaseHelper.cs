using FireSharp.Config;
using FireSharp.Interfaces;
using FireSharp.Response;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace User_Interface
{
    public class FirebaseHelper
    {
        private IFirebaseClient client;

        public FirebaseHelper()
        {
            IFirebaseConfig config = new FirebaseConfig
            {
                AuthSecret = "qagMj4oaSbgPyJflp49pdIK9LKnC9FvZXTJJpiJz",
                BasePath = "https://example-for-connect-default-rtdb.asia-southeast1.firebasedatabase.app/"
            };
            client = new FireSharp.FirebaseClient(config);
        }


        // Hàm dùng để lấy dữ liệu từ firebase, lấy theo năm và theo tháng, có thể thay đổi tuỳ
        public List<SheetRow> GetMonthDataAsList(string year, string month)
        {
            try
            {
                string path = $"Data/{year}/{month}";
                FirebaseResponse response = client.Get(path);

                var list = new List<SheetRow>();

                if (response.Body != "null")
                {
                    try
                    {
                        JObject data = JObject.Parse(response.Body);
                        foreach (var day in data)
                        {
                            string dayKey = day.Key;
                            try
                            {
                                if (day.Value is JObject hoursObj)
                                {
                                    foreach (var hour in hoursObj)
                                    {
                                        try
                                        {
                                            JObject values = (JObject)hour.Value;
                                            var row = new SheetRow
                                            {
                                                Time = $"{year}/{month}/{dayKey} {hour.Key}:00:00",
                                                pH = values["pH"].Value<double>(),
                                                TDS = values["TDS"].Value<double>(),
                                                Temp = values["Temp"].Value<double>(),
                                                Water_quality = 0
                                            };
                                            list.Add(row);
                                        }
                                        catch (Exception ex)
                                        {
                                            Console.WriteLine($"[WARN] Error reading hour data {hour.Key}: {ex.Message}");
                                        }
                                    }
                                }
                                else if (day.Value is JArray hoursArray)
                                {
                                    int hourIndex = 0;
                                    foreach (var hour in hoursArray)
                                    {
                                        try
                                        {
                                            JObject values = (JObject)hour;
                                            var row = new SheetRow
                                            {
                                                Time = $"{year}/{month}/{dayKey} {hourIndex:00}:00:00",
                                                pH = values["pH"].Value<double>(),
                                                TDS = values["TDS"].Value<double>(),
                                                Temp = values["Temp"].Value<double>(),
                                                Water_quality = 0
                                            };
                                            list.Add(row);
                                            hourIndex++;
                                        }
                                        catch (Exception ex)
                                        {
                                            Console.WriteLine($"[WARN]Error reading data from JArray: {ex.Message}");
                                        }
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"[WARN] Date processing error {dayKey}: {ex.Message}");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"[ERROR] Error parsing JSON from Firebase: {ex.Message}");
                    }
                }
                else
                {
                    Console.WriteLine($"[INFO] No data in {path}");
                }
                QC_Water(list, 1);
                return list;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Error connected with Firebase: {ex.Message}");
                return new List<SheetRow>();
            }
        }

        private void QC_Water(List<SheetRow> dataList, int select)
        {
            foreach (var row in dataList)
            {
                int qc_pH = 4;
                int qc_tds = 4;
                int qc_temp = 4;
                if (row.pH >= 6.5 && row.pH <= 8.5) qc_pH = 0;
                else if ((row.pH >= 6 && row.pH < 6.5) || (row.pH > 8.5 && row.pH <= 9)) qc_pH = 1;
                else if ((row.pH >= 5.5 && row.pH < 6) || (row.pH > 9 && row.pH <= 9.5)) qc_pH = 2;
                else if ((row.pH >= 5 && row.pH < 5.5) || (row.pH > 9.5 && row.pH <= 10)) qc_pH = 3;

                if (row.TDS <= 300) { qc_tds = 0; }
                else if (row.TDS <= 600) { qc_temp = 1; }
                else if (row.TDS <= 900) { qc_temp = 2; }
                else if (row.TDS <= 1200) { qc_temp = 3; }

                if (row.Temp >= 20 && row.Temp <= 28) { qc_temp = 0; }
                else if ((row.Temp >= 18 && row.Temp < 20) || (row.Temp > 28 && row.Temp <= 30)) { qc_temp = 1; }
                else if ((row.Temp >= 16 && row.Temp < 18) || (row.Temp > 30 && row.Temp <= 32)) { qc_temp = 2; }
                else if ((row.Temp >= 14 && row.Temp < 16) || (row.Temp > 32 && row.Temp <= 35)) { qc_temp = 3; }

                row.Water_quality = Math.Max(qc_pH, Math.Max(qc_tds, qc_temp));
                if (select == 1)
                {
                    string time = row.Time;
                    DateTime parsedTime;

                    bool isValid = DateTime.TryParseExact(
                        time,
                        "yyyy/MM/dd HH:mm:ss",
                        System.Globalization.CultureInfo.InvariantCulture,
                        System.Globalization.DateTimeStyles.None,
                        out parsedTime
                    );

                    if (!isValid)
                    {
                        row.Time = FormatTime(time);
                    }
                }
            }
        }

        private string FormatTime(string rawTime)
        {
            if (string.IsNullOrWhiteSpace(rawTime))
                return "---";

            // Loại bỏ st, nd, rd, th
            string cleanTime = rawTime
                .Replace("st", "")
                .Replace("nd", "")
                .Replace("rd", "")
                .Replace("th", "");

            string[] formats = { "yyyy/MMM/dd HH:mm:ss", "yyyy/MMM/d HH:mm:ss" };

            if (DateTime.TryParseExact(
                cleanTime,
                formats,
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None,
                out DateTime parsedTime))
            {
                return parsedTime.ToString("yyyy/MM/dd HH:mm:ss");
            }

            Console.WriteLine($"[ERROR] ERROR data time: {rawTime}");
            return "---";
        }

    }
}
