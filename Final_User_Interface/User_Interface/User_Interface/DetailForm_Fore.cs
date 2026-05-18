using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.Diagnostics;
using System.Globalization;
using System.IO;
namespace User_Interface
{
    public partial class DetailForm_Fore : Form
    {
        private List<SheetRow> dataList = new List<SheetRow>();

        float avgpH, avgTDS, avgTemp;
        double minpH, minTDS, minTemp;
        double maxpH, maxTDS, maxTemp;
        String dateMaxpH, dateMaxTDS, dateMaxTemp;
        String dateMinpH, dateMinTDS, dateMinTemp;

        private void timer1_Tick(object sender, EventArgs e)
        {
            label_time.Text = DateTime.Now.ToString("yyyy/MM/dd - HH:mm:ss");
        }

        private int Hightlight;

        private void DetailForm_Fore_Load(object sender, EventArgs e)
        {
            avgpH = avgTDS = avgTemp = 0;
            minpH = minTDS = minTemp = 0;
            maxpH = maxTDS = maxTemp = 0;

            DrawChart_pH(dataList, Hightlight);
            DrawChart_TDS(dataList, Hightlight);
            DrawChart_Temp(dataList, Hightlight);
            //Console.WriteLine($"Data count Fore: {dataList.Count}");
            //foreach (var item in dataList)
            //{
            //    Console.WriteLine($"[INFO] Data {item.Time} \t {item.pH} \t {item.TDS} \t {item.Temp} \t {item.Water_quality}");
            //}
        }


        private void timer1_Tick_1(object sender, EventArgs e)
        {
            label_time.Text = DateTime.Now.ToString("yyyy/MM/dd - HH:mm:ss");
        }




        public DetailForm_Fore(List<SheetRow> dataList0, int select)
        {
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            InitializeComponent();
            Hightlight = select;
            dataList = dataList0;
            timer1.Interval = 1000;
            timer1.Start();
        }

        public void UpdateData(List<SheetRow> dataList0, int select)
        {
            avgpH = avgTDS = avgTemp = 0;
            minpH = minTDS = minTemp = 0;
            maxpH = maxTDS = maxTemp = 0;
            dataList = dataList0;

            //foreach (var item in dataList0)
            //{
            //    Console.WriteLine($"[INFO] Data {item.Time}");
            //}
            Hightlight = select;
            DrawChart_pH(dataList, Hightlight);
            DrawChart_TDS(dataList, Hightlight);
            DrawChart_Temp(dataList, Hightlight);

        }

        private void DrawChart_pH(List<SheetRow> dataList, int Hightligh)
        {
            if (dataList == null || dataList.Count == 0)
                return;

            chart_pH.Series.Clear();
            chart_pH.ChartAreas.Clear();
            chart_pH.Titles.Clear();

            ChartArea area = new ChartArea("MainArea_pH");
            area.AxisX.Title = "Time";
            area.AxisY.Title = "Value of pH";
            area.AxisX.LabelStyle.Format = "HH:mm:ss";
            area.AxisX.MajorGrid.LineColor = Color.LightGray;
            area.AxisY.MajorGrid.LineColor = Color.LightGray;
            area.AxisX.IntervalAutoMode = IntervalAutoMode.VariableCount;

            chart_pH.ChartAreas.Add(area);

            Series pHSeries = new Series("pH");
            pHSeries.ChartType = SeriesChartType.Line;
            pHSeries.XValueType = ChartValueType.DateTime;
            pHSeries.BorderWidth = 2;
            pHSeries.Color = Color.DeepSkyBlue;
            pHSeries.MarkerStyle = MarkerStyle.Circle;
            pHSeries.MarkerSize = 6;
            pHSeries.MarkerColor = Color.DarkBlue;

            minpH = dataList.First().pH;
            dateMinpH = dataList.First().Time;
            maxpH = dataList.First().pH;
            dateMaxpH = dataList.First().Time;

            foreach (var row in dataList)
            {
                if (DateTime.TryParseExact(
                        row.Time,
                        "yyyy/MM/dd HH:mm:ss",
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out DateTime parsedTime))
                {
                    int index = pHSeries.Points.AddXY(parsedTime, row.pH);
                    pHSeries.Points[index].ToolTip =
                        $"Time: {parsedTime:yyyy/MM/dd HH:mm:ss}\npH: {row.pH:F2}";

                    avgpH += (float)row.pH;

                    if (maxpH <= row.pH)
                    {
                        maxpH = row.pH;
                        dateMaxpH = row.Time;
                    }
                    if (minpH >= row.pH)
                    {
                        minpH = row.pH;
                        dateMinpH = row.Time;
                    }
                }
                else
                {
                    Console.WriteLine($"[WARN] Parse fail: {row.Time}");
                }
            }

            avgpH = (float)Math.Round(avgpH / dataList.Count, 2);

            textBox_data_Avgph.Text = avgpH.ToString();
            textBox_data_Maxph.Text = maxpH.ToString();
            textBox_date_MaxpH.Text = dateMaxpH.ToString();

            textBox_data_Minph.Text = minpH.ToString();
            textBox_date_MinpH.Text = dateMinpH.ToString();

            chart_pH.Series.Add(pHSeries);
            chart_pH.Titles.Add("pH graph over time");

            chart_pH.Legends.Clear();
            chart_pH.ChartAreas[0].RecalculateAxesScale();

            if (Hightligh != 0 && dataList.Count >= 1)
            {
                Series HighlightSeries = new Series("Highlight");
                HighlightSeries.ChartType = SeriesChartType.Point;
                HighlightSeries.XValueType = ChartValueType.DateTime;
                HighlightSeries.MarkerStyle = MarkerStyle.Circle;
                HighlightSeries.MarkerSize = 8;
                HighlightSeries.Color = Color.Red;

                int count = dataList.Count;
                int startIndex = Math.Max(0, count - Hightligh);
                for (int i = startIndex; i < count; i++)
                {
                    var row = dataList[i];
                    if (DateTime.TryParseExact(
                        row.Time,
                        "yyyy/MM/dd HH:mm:ss",
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out DateTime parsedTime))
                    {
                        int idx = HighlightSeries.Points.AddXY(parsedTime, row.pH);
                        HighlightSeries.Points[idx].ToolTip =
                            $"Time: {parsedTime:yyyy/MM/dd HH:mm:ss}\nTemp: {row.pH:F2}";
                    }
                }

                chart_pH.Series.Add(HighlightSeries);
            }
        }


        private void DrawChart_TDS(List<SheetRow> dataList, int Hightligh)
        {
            if (dataList == null || dataList.Count == 0)
                return;

            chart_TDS.Series.Clear();
            chart_TDS.ChartAreas.Clear();
            chart_TDS.Titles.Clear();

            ChartArea area = new ChartArea("MainArea_TDS");
            area.AxisX.Title = "Time";
            area.AxisY.Title = "Value of TDS";
            area.AxisX.LabelStyle.Format = "HH:mm:ss";
            area.AxisX.MajorGrid.LineColor = Color.LightGray;
            area.AxisY.MajorGrid.LineColor = Color.LightGray;
            area.AxisX.IntervalAutoMode = IntervalAutoMode.VariableCount;

            chart_TDS.ChartAreas.Add(area);

            Series TdsSeries = new Series("TDS");
            TdsSeries.ChartType = SeriesChartType.Line;
            TdsSeries.XValueType = ChartValueType.DateTime;
            TdsSeries.BorderWidth = 2;
            TdsSeries.Color = Color.DeepSkyBlue;
            TdsSeries.MarkerStyle = MarkerStyle.Circle;
            TdsSeries.MarkerSize = 6;
            TdsSeries.MarkerColor = Color.DarkBlue;

            minTDS = dataList.First().TDS;
            dateMinTDS = dataList.First().Time;
            maxTDS = dataList.First().TDS;
            dateMaxTDS = dataList.First().Time;

            foreach (var row in dataList)
            {
                if (DateTime.TryParseExact(
                        row.Time,
                        "yyyy/MM/dd HH:mm:ss",
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out DateTime parsedTime))
                {
                    int index = TdsSeries.Points.AddXY(parsedTime, row.TDS);
                    TdsSeries.Points[index].ToolTip =
                        $"Time: {parsedTime:yyyy/MM/dd HH:mm:ss}\nTDS: {row.TDS:F2}";

                    avgTDS += (float)row.TDS;

                    if (maxTDS <= row.TDS)
                    {
                        maxTDS = row.TDS;
                        dateMaxTDS = row.Time;
                    }
                    if (minTDS >= row.TDS)
                    {
                        minTDS = row.TDS;
                        dateMinTDS = row.Time;
                    }
                }
                else
                {
                    Console.WriteLine($"[WARN] Parse fail: {row.Time}");
                }
            }

            avgTDS = (float)Math.Round(avgTDS / dataList.Count, 2);

            textBox_data_AvgTDS.Text = avgTDS.ToString();
            textBox_data_MaxTDS.Text = maxTDS.ToString();
            textBox_date_MaxTDS.Text = dateMaxTDS.ToString();

            textBox_data_MinTDS.Text = minTDS.ToString();
            textBox_date_MinTDS.Text = dateMinTDS.ToString();

            chart_TDS.Series.Add(TdsSeries);
            chart_TDS.Titles.Add("TDS graph over time");

            chart_TDS.Legends.Clear();
            chart_TDS.ChartAreas[0].RecalculateAxesScale();

            if (Hightligh != 0 && dataList.Count >= 1)
            {
                Series HighlightSeries = new Series("Highlight");
                HighlightSeries.ChartType = SeriesChartType.Point;
                HighlightSeries.XValueType = ChartValueType.DateTime;
                HighlightSeries.MarkerStyle = MarkerStyle.Circle;
                HighlightSeries.MarkerSize = 8;
                HighlightSeries.Color = Color.Red;

                int count = dataList.Count;
                int startIndex = Math.Max(0, count - Hightligh);
                for (int i = startIndex; i < count; i++)
                {
                    var row = dataList[i];
                    if (DateTime.TryParseExact(
                        row.Time,
                        "yyyy/MM/dd HH:mm:ss",
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out DateTime parsedTime))
                    {
                        int idx = HighlightSeries.Points.AddXY(parsedTime, row.TDS);
                        HighlightSeries.Points[idx].ToolTip =
                            $"Time: {parsedTime:yyyy/MM/dd HH:mm:ss}\nTemp: {row.TDS:F2}";
                    }
                }

                chart_TDS.Series.Add(HighlightSeries);
            }
        }


        private void DrawChart_Temp(List<SheetRow> dataList, int Hightligh)
        {
            if (dataList == null || dataList.Count == 0)
                return;

            chart_Temp.Series.Clear();
            chart_Temp.ChartAreas.Clear();
            chart_Temp.Titles.Clear();

            ChartArea area = new ChartArea("MainArea_Temp");
            area.AxisX.Title = "Time";
            area.AxisY.Title = "Value of Temp";
            area.AxisX.LabelStyle.Format = "HH:mm:ss";
            area.AxisX.MajorGrid.LineColor = Color.LightGray;
            area.AxisY.MajorGrid.LineColor = Color.LightGray;
            area.AxisX.IntervalAutoMode = IntervalAutoMode.VariableCount;
            chart_Temp.ChartAreas.Add(area);

            Series TempSeries = new Series("Temp");
            TempSeries.ChartType = SeriesChartType.Line;
            TempSeries.XValueType = ChartValueType.DateTime;
            TempSeries.BorderWidth = 2;
            TempSeries.Color = Color.DeepSkyBlue;
            TempSeries.MarkerStyle = MarkerStyle.Circle;
            TempSeries.MarkerSize = 6;
            TempSeries.MarkerColor = Color.DarkBlue;

            minTemp = dataList.First().Temp;
            dateMinTemp = dataList.First().Time;
            maxTemp = dataList.First().Temp;
            dateMaxTemp = dataList.First().Time;

            int indexPoint = 0;
            foreach (var row in dataList)
            {
                if (DateTime.TryParseExact(
                        row.Time,
                        "yyyy/MM/dd HH:mm:ss",
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out DateTime parsedTime))
                {
                    int index = TempSeries.Points.AddXY(parsedTime, row.Temp);
                    TempSeries.Points[index].ToolTip =
                        $"Time: {parsedTime:yyyy/MM/dd HH:mm:ss}\nTemp: {row.Temp:F2}";

                    avgTemp += (float)row.Temp;

                    if (maxTemp <= row.Temp)
                    {
                        maxTemp = row.Temp;
                        dateMaxTemp = row.Time;
                    }
                    if (minTemp >= row.Temp)
                    {
                        minTemp = row.Temp;
                        dateMinTemp = row.Time;
                    }

                    indexPoint++;
                }
                else
                {
                    Console.WriteLine($"[WARN] Parse fail: {row.Time}");
                }
            }

            avgTemp = (float)Math.Round(avgTemp / dataList.Count, 2);

            textBox_data_AvgTemp.Text = avgTemp.ToString();
            textBox_data_MaxTemp.Text = maxTemp.ToString();
            textBox_date_MaxTemp.Text = dateMaxTemp.ToString();
            textBox_data_MinTemp.Text = minTemp.ToString();
            textBox_date_MinTemp.Text = dateMinTemp.ToString();

            chart_Temp.Series.Add(TempSeries);
            chart_Temp.Titles.Add("Temp graph over time");
            chart_Temp.Legends.Clear();
            chart_Temp.ChartAreas[0].RecalculateAxesScale();


            if (Hightligh != 0 && dataList.Count >= 1)
            {
                Series HighlightSeries = new Series("Highlight");
                HighlightSeries.ChartType = SeriesChartType.Point;
                HighlightSeries.XValueType = ChartValueType.DateTime;
                HighlightSeries.MarkerStyle = MarkerStyle.Circle;
                HighlightSeries.MarkerSize = 8;
                HighlightSeries.Color = Color.Red;

                int count = dataList.Count;
                int startIndex = Math.Max(0, count - Hightligh); // 10 điểm cuối
                for (int i = startIndex; i < count; i++)
                {
                    var row = dataList[i];
                    if (DateTime.TryParseExact(
                        row.Time,
                        "yyyy/MM/dd HH:mm:ss",
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out DateTime parsedTime))
                    {
                        int idx = HighlightSeries.Points.AddXY(parsedTime, row.Temp);
                        HighlightSeries.Points[idx].ToolTip =
                            $"Time: {parsedTime:yyyy/MM/dd HH:mm:ss}\nTemp: {row.Temp:F2}";
                    }
                }

                chart_Temp.Series.Add(HighlightSeries);
            }
        }


    }
}
