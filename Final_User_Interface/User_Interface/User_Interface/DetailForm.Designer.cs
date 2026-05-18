namespace User_Interface
{
    partial class DetailForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea7 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend7 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series7 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea8 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend8 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series8 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea9 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend9 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series9 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.label_TDS_Min = new System.Windows.Forms.Label();
            this.groupBox_pH = new System.Windows.Forms.GroupBox();
            this.textBox_data_Avgph = new System.Windows.Forms.TextBox();
            this.textBox_data_Minph = new System.Windows.Forms.TextBox();
            this.textBox_data_Maxph = new System.Windows.Forms.TextBox();
            this.textBox_date_MinpH = new System.Windows.Forms.TextBox();
            this.textBox_date_MaxpH = new System.Windows.Forms.TextBox();
            this.label_pH_Avg = new System.Windows.Forms.Label();
            this.label_pH_Min = new System.Windows.Forms.Label();
            this.label_pH_Max = new System.Windows.Forms.Label();
            this.textBox_date_MinTDS = new System.Windows.Forms.TextBox();
            this.chart_Temp = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chart_TDS = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chart_pH = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.label_time = new System.Windows.Forms.Label();
            this.groupBox_TDS = new System.Windows.Forms.GroupBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.textBox_data_AvgTDS = new System.Windows.Forms.TextBox();
            this.textBox_data_MinTDS = new System.Windows.Forms.TextBox();
            this.textBox_data_MaxTDS = new System.Windows.Forms.TextBox();
            this.textBox_date_MaxTDS = new System.Windows.Forms.TextBox();
            this.label_TDS_Avg = new System.Windows.Forms.Label();
            this.label_TDS_Max = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.groupBox_Temp = new System.Windows.Forms.GroupBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.textBox_data_AvgTemp = new System.Windows.Forms.TextBox();
            this.textBox_data_MinTemp = new System.Windows.Forms.TextBox();
            this.textBox_data_MaxTemp = new System.Windows.Forms.TextBox();
            this.textBox_date_MinTemp = new System.Windows.Forms.TextBox();
            this.textBox_date_MaxTemp = new System.Windows.Forms.TextBox();
            this.label_Temp_Avg = new System.Windows.Forms.Label();
            this.label_Temp_Min = new System.Windows.Forms.Label();
            this.label_Temp_Max = new System.Windows.Forms.Label();
            this.label_App = new System.Windows.Forms.Label();
            this.groupBox_pH.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chart_Temp)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart_TDS)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart_pH)).BeginInit();
            this.groupBox_TDS.SuspendLayout();
            this.groupBox_Temp.SuspendLayout();
            this.SuspendLayout();
            // 
            // label_TDS_Min
            // 
            this.label_TDS_Min.AutoSize = true;
            this.label_TDS_Min.Location = new System.Drawing.Point(16, 75);
            this.label_TDS_Min.Name = "label_TDS_Min";
            this.label_TDS_Min.Size = new System.Drawing.Size(95, 24);
            this.label_TDS_Min.TabIndex = 1;
            this.label_TDS_Min.Text = "Thấp nhất";
            // 
            // groupBox_pH
            // 
            this.groupBox_pH.Controls.Add(this.textBox_data_Avgph);
            this.groupBox_pH.Controls.Add(this.textBox_data_Minph);
            this.groupBox_pH.Controls.Add(this.textBox_data_Maxph);
            this.groupBox_pH.Controls.Add(this.textBox_date_MinpH);
            this.groupBox_pH.Controls.Add(this.textBox_date_MaxpH);
            this.groupBox_pH.Controls.Add(this.label_pH_Avg);
            this.groupBox_pH.Controls.Add(this.label_pH_Min);
            this.groupBox_pH.Controls.Add(this.label_pH_Max);
            this.groupBox_pH.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox_pH.Location = new System.Drawing.Point(502, 64);
            this.groupBox_pH.Name = "groupBox_pH";
            this.groupBox_pH.Size = new System.Drawing.Size(469, 185);
            this.groupBox_pH.TabIndex = 22;
            this.groupBox_pH.TabStop = false;
            this.groupBox_pH.Text = "pH";
            // 
            // textBox_data_Avgph
            // 
            this.textBox_data_Avgph.Enabled = false;
            this.textBox_data_Avgph.Location = new System.Drawing.Point(315, 113);
            this.textBox_data_Avgph.Name = "textBox_data_Avgph";
            this.textBox_data_Avgph.ReadOnly = true;
            this.textBox_data_Avgph.Size = new System.Drawing.Size(76, 29);
            this.textBox_data_Avgph.TabIndex = 8;
            // 
            // textBox_data_Minph
            // 
            this.textBox_data_Minph.Enabled = false;
            this.textBox_data_Minph.Location = new System.Drawing.Point(315, 76);
            this.textBox_data_Minph.Name = "textBox_data_Minph";
            this.textBox_data_Minph.ReadOnly = true;
            this.textBox_data_Minph.Size = new System.Drawing.Size(76, 29);
            this.textBox_data_Minph.TabIndex = 7;
            // 
            // textBox_data_Maxph
            // 
            this.textBox_data_Maxph.Enabled = false;
            this.textBox_data_Maxph.Location = new System.Drawing.Point(315, 38);
            this.textBox_data_Maxph.Name = "textBox_data_Maxph";
            this.textBox_data_Maxph.ReadOnly = true;
            this.textBox_data_Maxph.Size = new System.Drawing.Size(76, 29);
            this.textBox_data_Maxph.TabIndex = 6;
            // 
            // textBox_date_MinpH
            // 
            this.textBox_date_MinpH.Enabled = false;
            this.textBox_date_MinpH.Location = new System.Drawing.Point(107, 75);
            this.textBox_date_MinpH.Name = "textBox_date_MinpH";
            this.textBox_date_MinpH.ReadOnly = true;
            this.textBox_date_MinpH.Size = new System.Drawing.Size(187, 29);
            this.textBox_date_MinpH.TabIndex = 4;
            // 
            // textBox_date_MaxpH
            // 
            this.textBox_date_MaxpH.Enabled = false;
            this.textBox_date_MaxpH.Location = new System.Drawing.Point(107, 38);
            this.textBox_date_MaxpH.Name = "textBox_date_MaxpH";
            this.textBox_date_MaxpH.ReadOnly = true;
            this.textBox_date_MaxpH.Size = new System.Drawing.Size(187, 29);
            this.textBox_date_MaxpH.TabIndex = 3;
            // 
            // label_pH_Avg
            // 
            this.label_pH_Avg.AutoSize = true;
            this.label_pH_Avg.Location = new System.Drawing.Point(16, 116);
            this.label_pH_Avg.Name = "label_pH_Avg";
            this.label_pH_Avg.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.label_pH_Avg.Size = new System.Drawing.Size(103, 24);
            this.label_pH_Avg.TabIndex = 2;
            this.label_pH_Avg.Text = "Trung bình";
            // 
            // label_pH_Min
            // 
            this.label_pH_Min.AutoSize = true;
            this.label_pH_Min.Location = new System.Drawing.Point(16, 75);
            this.label_pH_Min.Name = "label_pH_Min";
            this.label_pH_Min.Size = new System.Drawing.Size(95, 24);
            this.label_pH_Min.TabIndex = 1;
            this.label_pH_Min.Text = "Thấp nhất";
            // 
            // label_pH_Max
            // 
            this.label_pH_Max.AutoSize = true;
            this.label_pH_Max.Location = new System.Drawing.Point(16, 38);
            this.label_pH_Max.Name = "label_pH_Max";
            this.label_pH_Max.Size = new System.Drawing.Size(85, 24);
            this.label_pH_Max.TabIndex = 0;
            this.label_pH_Max.Text = "Cao nhất";
            // 
            // textBox_date_MinTDS
            // 
            this.textBox_date_MinTDS.Enabled = false;
            this.textBox_date_MinTDS.Location = new System.Drawing.Point(107, 72);
            this.textBox_date_MinTDS.Name = "textBox_date_MinTDS";
            this.textBox_date_MinTDS.ReadOnly = true;
            this.textBox_date_MinTDS.Size = new System.Drawing.Size(187, 29);
            this.textBox_date_MinTDS.TabIndex = 4;
            // 
            // chart_Temp
            // 
            chartArea7.Name = "ChartArea1";
            this.chart_Temp.ChartAreas.Add(chartArea7);
            legend7.Name = "Legend1";
            this.chart_Temp.Legends.Add(legend7);
            this.chart_Temp.Location = new System.Drawing.Point(22, 468);
            this.chart_Temp.Name = "chart_Temp";
            series7.ChartArea = "ChartArea1";
            series7.Legend = "Legend1";
            series7.Name = "Series1";
            this.chart_Temp.Series.Add(series7);
            this.chart_Temp.Size = new System.Drawing.Size(474, 185);
            this.chart_Temp.TabIndex = 21;
            this.chart_Temp.Text = "chart3";
            // 
            // chart_TDS
            // 
            chartArea8.Name = "ChartArea1";
            this.chart_TDS.ChartAreas.Add(chartArea8);
            legend8.Name = "Legend1";
            this.chart_TDS.Legends.Add(legend8);
            this.chart_TDS.Location = new System.Drawing.Point(22, 267);
            this.chart_TDS.Name = "chart_TDS";
            series8.ChartArea = "ChartArea1";
            series8.Legend = "Legend1";
            series8.Name = "Series1";
            this.chart_TDS.Series.Add(series8);
            this.chart_TDS.Size = new System.Drawing.Size(474, 185);
            this.chart_TDS.TabIndex = 20;
            this.chart_TDS.Text = "chart2";
            // 
            // chart_pH
            // 
            chartArea9.Name = "ChartArea1";
            this.chart_pH.ChartAreas.Add(chartArea9);
            legend9.Name = "Legend1";
            this.chart_pH.Legends.Add(legend9);
            this.chart_pH.Location = new System.Drawing.Point(22, 64);
            this.chart_pH.Name = "chart_pH";
            series9.ChartArea = "ChartArea1";
            series9.Legend = "Legend1";
            series9.Name = "Series1";
            this.chart_pH.Series.Add(series9);
            this.chart_pH.Size = new System.Drawing.Size(474, 185);
            this.chart_pH.TabIndex = 19;
            this.chart_pH.Text = "chart1";
            // 
            // label_time
            // 
            this.label_time.AutoSize = true;
            this.label_time.BackColor = System.Drawing.Color.White;
            this.label_time.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_time.Location = new System.Drawing.Point(667, 34);
            this.label_time.Name = "label_time";
            this.label_time.Size = new System.Drawing.Size(147, 16);
            this.label_time.TabIndex = 26;
            this.label_time.Text = "hh:mm:ss - dd/mm/yyyy";
            // 
            // groupBox_TDS
            // 
            this.groupBox_TDS.Controls.Add(this.label2);
            this.groupBox_TDS.Controls.Add(this.label1);
            this.groupBox_TDS.Controls.Add(this.label3);
            this.groupBox_TDS.Controls.Add(this.textBox_data_AvgTDS);
            this.groupBox_TDS.Controls.Add(this.textBox_data_MinTDS);
            this.groupBox_TDS.Controls.Add(this.textBox_data_MaxTDS);
            this.groupBox_TDS.Controls.Add(this.textBox_date_MinTDS);
            this.groupBox_TDS.Controls.Add(this.textBox_date_MaxTDS);
            this.groupBox_TDS.Controls.Add(this.label_TDS_Avg);
            this.groupBox_TDS.Controls.Add(this.label_TDS_Min);
            this.groupBox_TDS.Controls.Add(this.label_TDS_Max);
            this.groupBox_TDS.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox_TDS.Location = new System.Drawing.Point(502, 267);
            this.groupBox_TDS.Name = "groupBox_TDS";
            this.groupBox_TDS.Size = new System.Drawing.Size(469, 185);
            this.groupBox_TDS.TabIndex = 25;
            this.groupBox_TDS.TabStop = false;
            this.groupBox_TDS.Text = "TDS";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(397, 77);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(48, 24);
            this.label2.TabIndex = 12;
            this.label2.Text = "ppm";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(397, 116);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(48, 24);
            this.label1.TabIndex = 11;
            this.label1.Text = "ppm";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(397, 43);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(48, 24);
            this.label3.TabIndex = 10;
            this.label3.Text = "ppm";
            // 
            // textBox_data_AvgTDS
            // 
            this.textBox_data_AvgTDS.Enabled = false;
            this.textBox_data_AvgTDS.Location = new System.Drawing.Point(315, 79);
            this.textBox_data_AvgTDS.Name = "textBox_data_AvgTDS";
            this.textBox_data_AvgTDS.ReadOnly = true;
            this.textBox_data_AvgTDS.Size = new System.Drawing.Size(76, 29);
            this.textBox_data_AvgTDS.TabIndex = 8;
            // 
            // textBox_data_MinTDS
            // 
            this.textBox_data_MinTDS.Enabled = false;
            this.textBox_data_MinTDS.Location = new System.Drawing.Point(315, 114);
            this.textBox_data_MinTDS.Name = "textBox_data_MinTDS";
            this.textBox_data_MinTDS.ReadOnly = true;
            this.textBox_data_MinTDS.Size = new System.Drawing.Size(76, 29);
            this.textBox_data_MinTDS.TabIndex = 7;
            // 
            // textBox_data_MaxTDS
            // 
            this.textBox_data_MaxTDS.Enabled = false;
            this.textBox_data_MaxTDS.Location = new System.Drawing.Point(315, 35);
            this.textBox_data_MaxTDS.Name = "textBox_data_MaxTDS";
            this.textBox_data_MaxTDS.ReadOnly = true;
            this.textBox_data_MaxTDS.Size = new System.Drawing.Size(76, 29);
            this.textBox_data_MaxTDS.TabIndex = 6;
            // 
            // textBox_date_MaxTDS
            // 
            this.textBox_date_MaxTDS.Enabled = false;
            this.textBox_date_MaxTDS.Location = new System.Drawing.Point(107, 35);
            this.textBox_date_MaxTDS.Name = "textBox_date_MaxTDS";
            this.textBox_date_MaxTDS.ReadOnly = true;
            this.textBox_date_MaxTDS.Size = new System.Drawing.Size(187, 29);
            this.textBox_date_MaxTDS.TabIndex = 3;
            // 
            // label_TDS_Avg
            // 
            this.label_TDS_Avg.AutoSize = true;
            this.label_TDS_Avg.Location = new System.Drawing.Point(16, 116);
            this.label_TDS_Avg.Name = "label_TDS_Avg";
            this.label_TDS_Avg.Size = new System.Drawing.Size(103, 24);
            this.label_TDS_Avg.TabIndex = 2;
            this.label_TDS_Avg.Text = "Trung bình";
            // 
            // label_TDS_Max
            // 
            this.label_TDS_Max.AutoSize = true;
            this.label_TDS_Max.Location = new System.Drawing.Point(16, 38);
            this.label_TDS_Max.Name = "label_TDS_Max";
            this.label_TDS_Max.Size = new System.Drawing.Size(85, 24);
            this.label_TDS_Max.TabIndex = 0;
            this.label_TDS_Max.Text = "Cao nhất";
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // groupBox_Temp
            // 
            this.groupBox_Temp.Controls.Add(this.label6);
            this.groupBox_Temp.Controls.Add(this.label5);
            this.groupBox_Temp.Controls.Add(this.label4);
            this.groupBox_Temp.Controls.Add(this.textBox_data_AvgTemp);
            this.groupBox_Temp.Controls.Add(this.textBox_data_MinTemp);
            this.groupBox_Temp.Controls.Add(this.textBox_data_MaxTemp);
            this.groupBox_Temp.Controls.Add(this.textBox_date_MinTemp);
            this.groupBox_Temp.Controls.Add(this.textBox_date_MaxTemp);
            this.groupBox_Temp.Controls.Add(this.label_Temp_Avg);
            this.groupBox_Temp.Controls.Add(this.label_Temp_Min);
            this.groupBox_Temp.Controls.Add(this.label_Temp_Max);
            this.groupBox_Temp.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox_Temp.Location = new System.Drawing.Point(502, 468);
            this.groupBox_Temp.Name = "groupBox_Temp";
            this.groupBox_Temp.Size = new System.Drawing.Size(469, 185);
            this.groupBox_Temp.TabIndex = 23;
            this.groupBox_Temp.TabStop = false;
            this.groupBox_Temp.Text = "Nhiệt độ";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(416, 114);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(29, 24);
            this.label6.TabIndex = 13;
            this.label6.Text = "°C";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(416, 75);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(29, 24);
            this.label5.TabIndex = 12;
            this.label5.Text = "°C";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(416, 38);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(29, 24);
            this.label4.TabIndex = 11;
            this.label4.Text = "°C";
            // 
            // textBox_data_AvgTemp
            // 
            this.textBox_data_AvgTemp.Enabled = false;
            this.textBox_data_AvgTemp.Location = new System.Drawing.Point(315, 111);
            this.textBox_data_AvgTemp.Name = "textBox_data_AvgTemp";
            this.textBox_data_AvgTemp.ReadOnly = true;
            this.textBox_data_AvgTemp.Size = new System.Drawing.Size(76, 29);
            this.textBox_data_AvgTemp.TabIndex = 8;
            // 
            // textBox_data_MinTemp
            // 
            this.textBox_data_MinTemp.Enabled = false;
            this.textBox_data_MinTemp.Location = new System.Drawing.Point(315, 75);
            this.textBox_data_MinTemp.Name = "textBox_data_MinTemp";
            this.textBox_data_MinTemp.ReadOnly = true;
            this.textBox_data_MinTemp.Size = new System.Drawing.Size(76, 29);
            this.textBox_data_MinTemp.TabIndex = 7;
            // 
            // textBox_data_MaxTemp
            // 
            this.textBox_data_MaxTemp.Enabled = false;
            this.textBox_data_MaxTemp.Location = new System.Drawing.Point(315, 35);
            this.textBox_data_MaxTemp.Name = "textBox_data_MaxTemp";
            this.textBox_data_MaxTemp.ReadOnly = true;
            this.textBox_data_MaxTemp.Size = new System.Drawing.Size(76, 29);
            this.textBox_data_MaxTemp.TabIndex = 6;
            // 
            // textBox_date_MinTemp
            // 
            this.textBox_date_MinTemp.Enabled = false;
            this.textBox_date_MinTemp.Location = new System.Drawing.Point(107, 76);
            this.textBox_date_MinTemp.Name = "textBox_date_MinTemp";
            this.textBox_date_MinTemp.ReadOnly = true;
            this.textBox_date_MinTemp.Size = new System.Drawing.Size(187, 29);
            this.textBox_date_MinTemp.TabIndex = 4;
            // 
            // textBox_date_MaxTemp
            // 
            this.textBox_date_MaxTemp.Enabled = false;
            this.textBox_date_MaxTemp.Location = new System.Drawing.Point(107, 35);
            this.textBox_date_MaxTemp.Name = "textBox_date_MaxTemp";
            this.textBox_date_MaxTemp.ReadOnly = true;
            this.textBox_date_MaxTemp.Size = new System.Drawing.Size(187, 29);
            this.textBox_date_MaxTemp.TabIndex = 3;
            // 
            // label_Temp_Avg
            // 
            this.label_Temp_Avg.AutoSize = true;
            this.label_Temp_Avg.Location = new System.Drawing.Point(16, 116);
            this.label_Temp_Avg.Name = "label_Temp_Avg";
            this.label_Temp_Avg.Size = new System.Drawing.Size(103, 24);
            this.label_Temp_Avg.TabIndex = 2;
            this.label_Temp_Avg.Text = "Trung bình";
            // 
            // label_Temp_Min
            // 
            this.label_Temp_Min.AutoSize = true;
            this.label_Temp_Min.Location = new System.Drawing.Point(16, 75);
            this.label_Temp_Min.Name = "label_Temp_Min";
            this.label_Temp_Min.Size = new System.Drawing.Size(95, 24);
            this.label_Temp_Min.TabIndex = 1;
            this.label_Temp_Min.Text = "Thấp nhất";
            // 
            // label_Temp_Max
            // 
            this.label_Temp_Max.AutoSize = true;
            this.label_Temp_Max.Location = new System.Drawing.Point(16, 38);
            this.label_Temp_Max.Name = "label_Temp_Max";
            this.label_Temp_Max.Size = new System.Drawing.Size(85, 24);
            this.label_Temp_Max.TabIndex = 0;
            this.label_Temp_Max.Text = "Cao nhất";
            // 
            // label_App
            // 
            this.label_App.AutoSize = true;
            this.label_App.BackColor = System.Drawing.Color.White;
            this.label_App.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_App.Location = new System.Drawing.Point(333, 9);
            this.label_App.Name = "label_App";
            this.label_App.Size = new System.Drawing.Size(379, 25);
            this.label_App.TabIndex = 24;
            this.label_App.Text = "Chi tiết các thông số dư đoán được";
            // 
            // DetailForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(986, 667);
            this.Controls.Add(this.groupBox_pH);
            this.Controls.Add(this.chart_Temp);
            this.Controls.Add(this.chart_TDS);
            this.Controls.Add(this.chart_pH);
            this.Controls.Add(this.label_time);
            this.Controls.Add(this.groupBox_TDS);
            this.Controls.Add(this.groupBox_Temp);
            this.Controls.Add(this.label_App);
            this.Name = "DetailForm";
            this.Text = "DetailForm";
            this.Load += new System.EventHandler(this.DetailForm_Load);
            this.groupBox_pH.ResumeLayout(false);
            this.groupBox_pH.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chart_Temp)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart_TDS)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart_pH)).EndInit();
            this.groupBox_TDS.ResumeLayout(false);
            this.groupBox_TDS.PerformLayout();
            this.groupBox_Temp.ResumeLayout(false);
            this.groupBox_Temp.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label_TDS_Min;
        private System.Windows.Forms.GroupBox groupBox_pH;
        private System.Windows.Forms.TextBox textBox_data_Avgph;
        private System.Windows.Forms.TextBox textBox_data_Minph;
        private System.Windows.Forms.TextBox textBox_data_Maxph;
        private System.Windows.Forms.TextBox textBox_date_MinpH;
        private System.Windows.Forms.TextBox textBox_date_MaxpH;
        private System.Windows.Forms.Label label_pH_Avg;
        private System.Windows.Forms.Label label_pH_Min;
        private System.Windows.Forms.Label label_pH_Max;
        private System.Windows.Forms.TextBox textBox_date_MinTDS;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart_Temp;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart_TDS;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart_pH;
        private System.Windows.Forms.Label label_time;
        private System.Windows.Forms.GroupBox groupBox_TDS;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textBox_data_AvgTDS;
        private System.Windows.Forms.TextBox textBox_data_MinTDS;
        private System.Windows.Forms.TextBox textBox_data_MaxTDS;
        private System.Windows.Forms.TextBox textBox_date_MaxTDS;
        private System.Windows.Forms.Label label_TDS_Avg;
        private System.Windows.Forms.Label label_TDS_Max;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.GroupBox groupBox_Temp;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textBox_data_AvgTemp;
        private System.Windows.Forms.TextBox textBox_data_MinTemp;
        private System.Windows.Forms.TextBox textBox_data_MaxTemp;
        private System.Windows.Forms.TextBox textBox_date_MinTemp;
        private System.Windows.Forms.TextBox textBox_date_MaxTemp;
        private System.Windows.Forms.Label label_Temp_Avg;
        private System.Windows.Forms.Label label_Temp_Min;
        private System.Windows.Forms.Label label_Temp_Max;
        private System.Windows.Forms.Label label_App;
    }
}