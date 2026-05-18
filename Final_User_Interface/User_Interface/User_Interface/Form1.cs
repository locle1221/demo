using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Diagnostics;
using System.Net.Http;
using System.Net.NetworkInformation;
using Newtonsoft.Json;
using System.Windows.Forms.DataVisualization.Charting;
using System.Data.SQLite;
using System.IO;
using System.Runtime.InteropServices;

using System.Text.Json;
using FireSharp.Config;
using FireSharp.Interfaces;
using FireSharp.Response;
using Newtonsoft.Json.Linq;
using System.Globalization;
using System.Data.SqlClient;
using System.Windows.Forms;


namespace User_Interface
{
    public partial class Form1 : Form
    {
        /* 
         * Các Console.WriteLine dùng để log trong Output kiểm tra hiện trạng phần mềm hoạt động, về báo lỗi, trạng thái......
            Có thể tắt chúng hoặc xoá 


         * DB = Database
         * FB = Firebase
         * WQ = Water Quality
        */

        // ===========  Khai báo các biến toàn cục trong chương trình =========== //
        private DetailForm detailForm;                                                  // Biến dùng để mở Form chi tiết
        private DetailForm_Fore DetailForm_Fore;                                        // Biến dùng để mở Form dự đoán chi tiết
        private int display = 100;                                                      // Số lượng phần tử muốn hiển thị cuối cùng
        private List<SheetRow> ValidData = new List<SheetRow>();                        // Mảng dữ liệu lấy từ DB - FB
        private List<SheetRow> ValidData_Fore = new List<SheetRow>();                   // Mảng dữ liệu dùng để dự đoán riêng
        private int currentYear, currentMonth;                                          // Thời gian hiện tại tính theo năm và tháng
        private Boolean newDB = false;                                                  // Trạng thái xem thử có phải chương trình mới chưa có DB không
        private int count_fore = 0;                                                     // Số lượng dữ liệu dự đoán được (dùng để hiển thị chi tiết dự đoán)
        private SheetRow last = new SheetRow();                                         // Dữ liệu cuối cùng trong DB (dùng để so sánh với FB nhằm xem xét chênh lệch dữ liệu)

        private DataTable dt = new DataTable();                                         // Biến dùng để lấy hết dữ liệu từ bảng trong DB
        private SQLiteHelper dbHelper;                                                  // Biến dùng để kết nối với DB 

        string dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data.db"); // Tên file DB, dường dẫn đến file đó

        
        private string[] months =   {"Jan", "Feb", "Mar", "Apr", "May", "Jun",         // Mảng tháng dạng chuỗi
                                     "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"};
        
        private string[] days = {"1st", "2nd" , "3rd" , "4th" , "5th" , "6th" , "7th"  // Mảng ngày dạng chuỗi
                                ,"8th", "9th" , "10th","11th", "12th", "13th", "14th", 
                                "15th", "16th", "17th", "18th", "19th", "20th","21st", 
                                "22nd", "23rd", "24th", "25th", "26th", "27th","28th", 
                                "29th", "30th", "31st"};
        // ====================================================================== //


        // ================== Các hàm tương tác với Software ==================== //
        // ====================================================================== //
        public Form1()                                                      // Setup khung Form
        {
            InitializeComponent();                                          // Tạo các dữ liệu hiển thị trên Form (textbox, text, Timer, button....) phục vụ cho việc sử dụng chúng
            timer1.Interval = 1000;                                         // Thiết lập thời gian lặp của Timer (1000 = 1s)
            timer1.Start();                                                 // Bắt đầu cho Timer chạy
            this.FormBorderStyle = FormBorderStyle.FixedSingle;             // Không cho phép điều chỉnh kích thước Form
            this.MaximizeBox = false;                                       // Đóng phóng to thu nhỏ Form => cố định Form
        }

        private void Form1_Load(object sender, EventArgs e)                 // Khi Form hiển thị (đã Setup xong)
        {
            button_detail_data.Enabled = false;                             // Tắt nút hiển thị chi tiết dữ liệu
            button_detail_fore.Enabled = false;                             // Tắt nủt hiển thị chi tiết dự đoán
            button_detail_data.ForeColor = Color.Black;                     // Thay đổi nền nút hiển thị chi tiết
            //currentYear = 2025;                                           // Năm hiện tại => lấy từ năm lập trình (nếu DB rỗng)
            currentYear = 2020;
            currentMonth = 1;                                               // Lấy tháng đầu tiên của năm

            dbHelper = new SQLiteHelper(dbPath);                            // Kết nối với DB
            newDB = dbHelper.IsNewDatabase;                                 // Lấy trạng thái DB (nếu đã có sẵn thì false, nếu data mới tạo thì true)
            dt = dbHelper.GetData("WaterData");                             // Lấy toàn bộ dữ liệu theo tên Bảng (nếu DB mới tạo thì dt bằng null, vẫn thực thi)
            //Console.WriteLine($"[INFO] The number of dt:  {dt.Rows.Count}");    
            ValidData.Clear();                                              // Làm sạch dữ liệu mảng dữ liệu
            ValidData_Fore.Clear();                                         // Làm sạch dữ liệu mảng dự đoán
            /* Vòng foreach 
             foreach( Type_Data "Variable" in "Array_Data")
             => Type_Data  : int, float, string,... hoặc một kiểu dữ liệu mà người lập trình đã định sẵn (tự thiết lập)
             => Variable   : tiên biến cho vòng lăp: như int i,j,... thường dùng cho for....
             => in         : xét theo mảng cần lặp
             => Array_Data : mảng chứa dữ liệu
             Ở đây dùng kiểu dữ liệu là DataRow, tên biến là row và mảng là dt.Rows 
             * dt.Rows là dữ liệu lấy từ DB theo bảng ở trên, lấy theo bảng không cố định có bao nhiêu cột
            */
            foreach (DataRow row in dt.Rows)
            {
                string time = row["Time"].ToString();                       // Lấy dữ liệu theo cột Time (Primary Key)
                double temp = Convert.ToDouble(row["Temp"]);                // Lấy dữ liệu theo cột Temp, sau đó chuyển sang dữ liệu double
                double ph = Convert.ToDouble(row["pH"]);                    // Lấy dữ liệu theo cột pH  , sau đó chuyển sang dữ liệu double
                int tds = Convert.ToInt32(row["TDS"]);                      // Lấy dữ liệu theo cột TDS , sau đó chuyển sang dữ liệu int
                int wq = Convert.ToInt32(row["WQ"]);                        // Lấy dữ liệu theo cột WQ  , sau đó chuyển sang dữ liệu int
                
                // Tạo mới dữ lệu kiểu SheetRow (dữ liệu tự tạo), lấy dữ liệu từ dữ liệu trên có được
                SheetRow datasql = new SheetRow
                {
                    Time = time,
                    Temp = temp,
                    pH = ph,
                    TDS = tds,
                    Water_quality = wq
                };

                //ValidData.Add(datasql);
                //ValidData_Fore.Add(datasql);
                ValidData.Insert(0, datasql);                               // Chèn vào vị trí đầu tiên của mảng
                ValidData_Fore.Insert(0, datasql);                          // Chèn vào vị trí đầu tiên của mảng
                /* 
                 * Dữ liệu lấy theo khung thời gian (primary key), sắp xếp theo trễ nhất 
                 * => dữ liệu cuối bảng là sớm nhất
                 * => dữ liệu trên cùng là lâu nhất
                 * Lấy từ dưới lên trên => dữ liệu mới lấy được phải chèn lên trên
                 * Khi đó toàn bộ dữ liệu trong mảng đồng bộ với dữ liệu trong DB
                */


            }
            //ValidData.Reverse();
            //ValidData_Fore.Reverse();
        }

        private void button_detail_data_Click(object sender, EventArgs e)   // Hàm xử lý khi nhấn nút xem chi tiết
        {
            List<SheetRow> recentData;                                      // Khởi tạo mảng dữ liệu phụ

            if (ValidData.Count > display)                                  // Nếu dữ liệu trong mảng quá số phần tử muốn xem (ở đây là 100)
            {
                recentData = ValidData.GetRange(ValidData.Count - display, display);    // Chỉ lấy tối đa N phần tử cuối cùng mà thôi
            }
            else
            {
                recentData = new List<SheetRow>(ValidData);                 // Nếu nhỏ hơn số lượng mong muôn => lấy toàn bộ
            }
            detailForm = new DetailForm(recentData);                        // Tạo dialog để hiển thị mảng mới 
            //detailForm.ShowDialog();                                      // Không cho phép dùng giao diện khác ngoài dialog mới hiển thị
            detailForm.Show();                                              // Cho phép dùng song song các dialog khác
        }

        private void button_detail_fore_Click(object sender, EventArgs e)   // Hàm xử lý khi nhấn nút xem dự đoán chi tiết
        {
            List<SheetRow> recentData;                                      // Khởi tạo mảng dữ liệu phụ

            if (ValidData_Fore.Count > display)                             // Nếu dữ liệu trong mảng quá số phần tử muốn xem (ở đây là 100)
            {
                recentData = ValidData_Fore.GetRange(ValidData_Fore.Count - display, display);  // Chỉ lấy tối đa N phần tử cuối cùng mà thôi
            }
            else
            {
                recentData = new List<SheetRow>(ValidData_Fore);            // Nếu nhỏ hơn số lượng mong muôn => lấy toàn bộ
            }
            DetailForm_Fore = new DetailForm_Fore(recentData, count_fore);  // Tạo dialog để hiển thị mảng mới 
            //detailForm.ShowDialog();                                      // Không cho phép dùng giao diện khác ngoài dialog mới hiển thị
            DetailForm_Fore.Show();                                         // Cho phép dùng song song các dialog khác
        }


        // =========================================  =========================================//
        private void timer1_Tick(object sender, EventArgs e)
        {
            DateTime now = DateTime.Now;
            // ============================================
            // 0) Hiển thị thời gian lên label_time và kết quả lên các groupBox
            label_time.Text = now.ToString("yyyy/MM/dd - HH:mm:ss");        // Hiển thị thời gian dưới dạng yyyy/MM/dd - HH:mm:ss
            showData(ValidData);                                            // Hiển thị dữ liệu lên groupBox Data
            showData_Fore(ValidData_Fore);                                  // Hiển thị dữ liệu lên groupBox Forecasr
            // ============================================


            // ============================================
            // 1) Đúng HH:mm:00 → Train Forecast                            // 1 tiếng train 1 lần, 1 lần 10 vòng, 1 vòng 14-16s
                                                                            // 2s chuẩn bị dữ liệu, 1s chuẩn bị các model, thời gian còn lại train
            if (now.Minute == 35 && now.Second < 30)
            {
                Show_Forecast(ValidData_Fore);                              // Gọi hàm train và hiển thị dữ liệu
            }
            // ============================================


            // ============================================
            // 2) KHÔNG CÓ INTERNET → Chỉ hiển thị dữ liệu có sẵn
            if (!CheckInternet())
            {
                textBox_status_internet.Text = "NO INTERNET";               // Hiển thị mất kết nối
                textBox_status_internet.BackColor = Color.Red;              // Chuyển sang trạng thái không có Internet
                return;                                                     // Không có thì dừng lại Timer hiện tại, không thực hiện các lệnh dưới
            }
            // ============================================


            // ============================================
            // 3) CÓ INTERNET   
            textBox_status_internet.Text = "INTERNET";                      // Hiển thị có kết nối sẵn Internet
            textBox_status_internet.BackColor = Color.NavajoWhite;          // Chuyển sang có kết nối Internet
            FirebaseHelper fb = new FirebaseHelper();                       // Tạo biến kiểu dữ liệu FirebaseHelper (kiểu dữ liệu tự tạo dưới dạng Class)

            int Mondi;                                                      // Biến Modi tính thời gian chênh lệch tháng
            if (ValidData.Count == 0 || newDB)                              // Nếu trong mảng dữ liệu không có phần tử nào hoặc DB mới tạo chưa có dữ liệu
            {
                currentYear = 2020;                                         // Lấy thời gian hiện tại là 2020 (hoặc có thể thay đổi tính từ lúc lập trình
                currentMonth = 1;                                           // Lấy tháng đầu tiên của năm
                Mondi = MonthsDiff("2020/01/01 00:00:00", now.ToString("yyyy/MM/dd HH:mm:ss")); // Tính toán thời gian giữa năm lấy mốc với thời gian hiện tại => số thánh chênh lệch
                newDB = false;                                              // reset lại biến newDB tránh vòng lặp sau
                //Console.WriteLine($"[Data_0] {currentYear} /{currentMonth} \t\t {Mondi}");
            }
            else if(ValidData.Count > 0)                                    // Nếu đã có dữ liệu trong mảng (DB đã có sẵn dữ liệu)
            {
                DateTime dt = DateTime.ParseExact(                          // Lấy mốc thời gian cuối cùng trong mảng sau đó paraphrase theo dạng time
                    ValidData[ValidData.Count - 1].Time,
                    "yyyy/MM/dd HH:mm:ss",
                    CultureInfo.InvariantCulture
                );                                                          

                if (!IsEmptyRow(last))                                      // Kiểm tra xem thử liệu lấy dữ liệu cuối cùng của tháng current chưa, nếu có dữ liệu thì thực hiện
                { 
                    // Nếu thời gian cuối cùng so với thời gian trong last khác nhau (có sự chênh lệch tháng)
                    if(CompareDateStrings(ValidData[ValidData.Count - 1].Time, last.Time) != 0)
                    {
                        currentYear = dt.Year;
                        currentMonth = dt.Month;
                    }
                }
                else                                                        // Ngược lại nếu chưa có thì vẫn tiếp tục lấy tháng đó
                {
                    currentYear = dt.Year;
                    currentMonth = dt.Month;
                }
                // Chỉ không thực hiện khi mà Last có dữ liệu đồng thời 2 mốc thời gian này đều trung nhau => đã đồng bộ thời gian => dữ liệu trùng

                Mondi = MonthsDiff(dt.ToString("yyyy/MM/dd HH:mm:ss"), now.ToString("yyyy/MM/dd HH:mm:ss"));
                //Console.WriteLine($"[Data_1] {currentYear} /{currentMonth} \t\t {Mondi}");
                newDB = false;
            }
            else 
            {
                String days = currentYear.ToString() + "/" + currentMonth.ToString();
                Mondi = MonthsDiff(days, now.ToString("yyyy/MM/dd HH:mm:ss"));
                //Console.WriteLine($"[Data_2] {currentYear} /{currentMonth} \t\t {Mondi}");
            }

            //Mondi = MonthsDiff(currentYear.ToString() + "/" + currentMonth.ToString(), now.ToString("yyyy/MM/dd HH:mm:ss"));
            if (Mondi != 0 && !(currentYear > now.Year || (currentYear == now.Year && currentMonth > now.Month)))
                // Nếu mà chênh lệch là 0, đồng thời phải thoả mãn, thời gian lấy dữ liệu không được quá thời gian hiện tại
            {
                if (Mondi > 0)   // Chỉ xác định khi mà thời gian chênh lệch là dương, tức là hiện tại 
                {
                    currentMonth++;
                    if (currentMonth == 13)
                    {
                        currentMonth = 1;
                        currentYear++;
                    }
                }
                //Console.WriteLine($"[Data] {currentYear} /{currentMonth} \t\t {Mondi}");

                List<SheetRow> TempDataNow = fb.GetMonthDataAsList(currentYear.ToString(), months[currentMonth - 1]);               // Lấy dữ liệu từ FB trả về mảng SheetRow
                if (TempDataNow != null && TempDataNow.Count > 0)                                                                   // Nếu có dữ liệu và nhiều hơn 0 thì thực hiện 
                {
                    Console.WriteLine("TIME\t\t\t\t\tpH\t\tTDS\t\tTEMP\t\tWater_quality");
                    foreach (var item in TempDataNow)                                                                               // Lặp lấy thứ tự dữ liệu trả về từ FB
                    {
                        Console.WriteLine($"{item.Time}\t\t{item.pH}\t\t{item.TDS}\t\t{item.Temp}\t\t{item.Water_quality}");
                        //if(currentMonth != 9) 
                        //{
                        // Thêm dữ liệu vào mảng dữ liệu, mảng dữ liệu phụ và thêm vào DB
                            ValidData.Add(item);                                                                                    
                            ValidData_Fore.Add(item);
                            dbHelper.InsertRowToSQLite(item);
                        //}
                    }
                    //if (currentMonth != 9)  
                        last = TempDataNow[TempDataNow.Count - 1];                                                                  // Lấy phần tử cuối cùng phục vụ cho tháng tiếp theo
                }
            }

        }


        // ================== Các hàm hỗ trợ Software ==================== //
        private bool IsEmptyRow(SheetRow row)
        {
            if (row == null)
                return true;
            bool isTimeEmpty = string.IsNullOrWhiteSpace(row.Time);
            bool isNumericDefault =
                row.pH == 0 &&
                row.TDS == 0 &&
                row.Temp == 0 &&
                row.Water_quality == 0;

            return isTimeEmpty && isNumericDefault;
        }


        private int CompareDateStrings(string s1, string s2)
        {
            const string format = "yyyy/MM/dd HH:mm:ss";
            CultureInfo culture = CultureInfo.InvariantCulture;

            DateTime d1 = DateTime.ParseExact(s1, format, culture);
            DateTime d2 = DateTime.ParseExact(s2, format, culture);

            d1 = d1.Date;
            d2 = d2.Date;

            if (d1 == d2)
                return 0;

            return d1 < d2 ? -1 : 1;
        }


        public int MonthsDiff(string time1, string time2)
        {
            // Chuyển string → DateTime
            DateTime t1 = DateTime.Parse(time1);
            DateTime t2 = DateTime.Parse(time2);

            // Tính khoảng cách theo tháng
            int months = (t2.Year - t1.Year) * 12 + (t2.Month - t1.Month);

            return months;
        }

        private void Show_Forecast(List<SheetRow> dataList)
        {
            var backupList = new List<SheetRow>(dataList);

            bool hasError = false;
            for (int step = 0; step < 10; step++)
            {

                List<float> values_ph = dataList.Select(r => (float)r.pH).ToList();
                List<float> values_tds = dataList.Select(r => (float)r.TDS).ToList();
                List<float> values_temp = dataList.Select(r => (float)r.Temp).ToList();

                List<string> timestamps = dataList.Select(r => r.Time).ToList();
                (float prediction_ph, string nextTime0) = PredictLSTM(values_ph, timestamps, "ph");
                (float prediction_tds, string nextTime1) = PredictLSTM(values_tds, timestamps, "tds");
                (float prediction_temp, string nextTime2) = PredictLSTM(values_temp, timestamps, "temp");
                if (nextTime0 == "A" || nextTime1 == "A" || nextTime2 == "A" ||
                    nextTime0 == "B" || nextTime1 == "B" || nextTime2 == "B" ||
                    nextTime0 == "C" || nextTime1 == "C" || nextTime2 == "C")
                {
                    hasError = true;
                    break;
                }
                Console.WriteLine($"Setps: {step + 1}");
                Console.WriteLine($"Predict the next pH  : {prediction_ph}, time: {nextTime0}");
                Console.WriteLine($"Predict the next TDS : {prediction_tds}, time: {nextTime1}");
                Console.WriteLine($"Predict the next Temp: {prediction_temp}, time: {nextTime2}");

                if (DetailForm_Fore != null && !DetailForm_Fore.IsDisposed && DetailForm_Fore.Visible)
                {
                    List<SheetRow> recentData;
                    if (dataList.Count > 100)
                        recentData = dataList.GetRange(dataList.Count - display, display);
                    else
                        recentData = new List<SheetRow>(dataList);
                    DetailForm_Fore.UpdateData(recentData, count_fore);
                }

                count_fore = step + 1;

                var row = new SheetRow
                {
                    Time = nextTime0,
                    pH = prediction_ph,
                    TDS = prediction_tds,
                    Temp = prediction_temp,
                    Water_quality = 0
                };
                dataList.Add(row);
                //QC_Water(dataList, 0);
            }

            // Nếu có lỗi thì khôi phục lại dữ liệu cũ
            if (hasError)
            {
                dataList.Clear();
                dataList.AddRange(backupList);

                textBox_ForeTime.BackColor = Color.Red;
                textBox_ForeTime.Text = "Dự đoán lỗi";
                textBox_ForepH.Text = "NaN";
                textBox_ForeTDS.Text = "NaN";
                textBox_ForeTemp.Text = "NaN";
                textBox__Fore_WQ.Text = "NaN";
                button_detail_fore.Enabled = false;
            }
            else button_detail_fore.Enabled = true;
        }

        private void showData(List<SheetRow> dataList)
        {
            try
            {
                if (dataList != null && dataList.Count > 0)
                {
                    var latest = dataList[dataList.Count - 1];
                    DateTime dt = DateTime.ParseExact(
                        latest.Time,
                        "yyyy/MM/dd HH:mm:ss",
                        CultureInfo.InvariantCulture
                    );
                    textBox_DataTime.Text = dt.ToString("yyyy/MM/dd HH:mm:ss");

                    //textBox_DataTime.Text = latest.TimeFormatted;
                    textBox_data_pH.Text = latest.pH.ToString();
                    textBox_data_TDS.Text = latest.TDS.ToString();
                    textBox_data_Temp.Text = latest.Temp.ToString();
                    textBox_data_WQ.Text = latest.Water_quality == 0 ? "Rất Tốt" :
                                           latest.Water_quality == 1 ? "Tốt" :
                                           latest.Water_quality == 2 ? "Bình thường" :
                                           latest.Water_quality == 3 ? "Tệ" : "Rất tệ";

                    button_detail_data.Enabled = true;

                    if (detailForm != null && !detailForm.IsDisposed && detailForm.Visible)
                    {
                        List<SheetRow> recentData;
                        if (dataList.Count > 100)
                            recentData = dataList.GetRange(dataList.Count - display, display);
                        else
                            recentData = new List<SheetRow>(dataList);
                        detailForm.UpdateData(recentData, 0);
                    }
                }
                else
                {
                    throw new Exception("Empty or null dataList");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("showData_01 Error: " + ex.Message);
            }
        }

        private void showData_Fore(List<SheetRow> dataList)
        {
            try
            {
                if (dataList != null && dataList.Count > 0)
                {
                    var latest = dataList[dataList.Count - 1];


                    textBox_ForeTime.BackColor = SystemColors.Control;

                    DateTime dt = DateTime.ParseExact(
                        latest.Time,
                        "yyyy/MM/dd HH:mm:ss",
                        CultureInfo.InvariantCulture
                    );
                    textBox_ForeTime.Text = dt.ToString("yyyy/MM/dd HH:mm:ss");

                    //textBox_ForeTime.Text = latest.TimeFormatted;
                    textBox_ForepH.Text = latest.pH.ToString();
                    textBox_ForeTDS.Text = latest.TDS.ToString();
                    textBox_ForeTemp.Text = latest.Temp.ToString();

                    textBox__Fore_WQ.Text = latest.Water_quality == 0 ? "Rất Tốt" :
                                           latest.Water_quality == 1 ? "Tốt" :
                                           latest.Water_quality == 2 ? "Bình thường" :
                                           latest.Water_quality == 3 ? "Tệ" : "Rất tệ";

                    if (DetailForm_Fore != null && !DetailForm_Fore.IsDisposed && DetailForm_Fore.Visible)
                    {
                        List<SheetRow> recentData;
                        if (dataList.Count > 100)
                            recentData = dataList.GetRange(dataList.Count - display, display);
                        else
                            recentData = new List<SheetRow>(dataList);
                        DetailForm_Fore.UpdateData(recentData, count_fore);
                    }
                }
                else
                {
                    throw new Exception("Empty or null dataList");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("showData_01 Error: " + ex.Message);
            }
        }

        // Hàm kiểm tra Internet có sẵn hay không, bằng cách ping lên máy chủ Google,
        // nếu có thông tin trả về thì đang có Internet, còn không thì đã bị ngắt
        private bool CheckInternet()
        {
            try
            {
                using (Ping ping = new Ping())
                {
                    PingReply reply = ping.Send("8.8.8.8", 2000); // Google DNS
                    return reply.Status == IPStatus.Success;
                }
            }
            catch
            {
                return false;
            }
        }


        private (float, string) PredictLSTM(List<float> values, List<string> timestamps, string label)
        {
            // Chuẩn bị dữ liệu train
            // ============================================
            if (values.Count > 100)
                values = values.Skip(values.Count - 100).ToList();
            if (timestamps.Count > 100)
                timestamps = timestamps.Skip(timestamps.Count - 100).ToList();

            if (values.Count < 10 || timestamps.Count < 10)
            {
                Console.WriteLine("Not enough data to predict (need at least 10).");
                return (0.0f, "A");
            }
            string floatArgs = string.Join(" ", values.Select(v => v.ToString(CultureInfo.InvariantCulture)));
            string timeArgs = string.Join(";", timestamps);
            string allArgs = $"{floatArgs} | {timeArgs} | {label}";
            ProcessStartInfo psi = new ProcessStartInfo
            {
                FileName = "C:\\Users\\ASUS\\AppData\\Local\\Programs\\Python\\Python313\\python.exe",
                Arguments = $"\"D:\\Tung_Huy\\Final\\Final_User_Interface\\User_Interface\\Module_Fore.py\" {allArgs}",
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };
            // ============================================


            // Tiến hành train
            try
            {
                using (Process process = Process.Start(psi))
                using (StreamReader reader = process.StandardOutput)
                {
                    string result = reader.ReadToEnd().Trim();
                    string[] parts = result.Split(',');
                    if (parts.Length == 2 && float.TryParse(parts[0], NumberStyles.Float, CultureInfo.InvariantCulture, out float val))
                    {
                        return (val, parts[1]);
                    }
                    else
                    {
                        Console.WriteLine("Error parsing results: " + result);
                        return (0.0f, "B");
                    }
                }
            }
            // Có lỗi trong quá trình train, trả về 0.0 và C => Lỗi train
            catch (Exception ex)
            {
                Console.WriteLine("Error running Python: " + ex.Message);
                return (0.0f, "C");
            }
        }

    }
}
