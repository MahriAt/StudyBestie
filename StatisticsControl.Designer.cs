namespace StudyBestie
{
    partial class StatisticsControl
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea5 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend5 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series5 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea6 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend6 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series6 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.label1 = new System.Windows.Forms.Label();
            this.chartPieChart = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartBarChart = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.lblStudyTime = new System.Windows.Forms.Label();
            this.lblHours = new System.Windows.Forms.Label();
            this.lblStudyTimeH = new System.Windows.Forms.Label();
            this.lblNoDataYet = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.chartPieChart)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartBarChart)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(379, 69);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(71, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "this is stats";
            // 
            // chartPieChart
            // 
            chartArea5.Name = "ChartArea1";
            this.chartPieChart.ChartAreas.Add(chartArea5);
            legend5.Name = "Legend1";
            this.chartPieChart.Legends.Add(legend5);
            this.chartPieChart.Location = new System.Drawing.Point(332, 29);
            this.chartPieChart.Name = "chartPieChart";
            series5.ChartArea = "ChartArea1";
            series5.Legend = "Legend1";
            series5.Name = "Series1";
            this.chartPieChart.Series.Add(series5);
            this.chartPieChart.Size = new System.Drawing.Size(298, 150);
            this.chartPieChart.TabIndex = 2;
            this.chartPieChart.Click += new System.EventHandler(this.chartPieChart_Click);
            // 
            // chartBarChart
            // 
            chartArea6.Name = "ChartArea1";
            this.chartBarChart.ChartAreas.Add(chartArea6);
            legend6.Name = "Legend1";
            this.chartBarChart.Legends.Add(legend6);
            this.chartBarChart.Location = new System.Drawing.Point(18, 170);
            this.chartBarChart.Name = "chartBarChart";
            series6.ChartArea = "ChartArea1";
            series6.Legend = "Legend1";
            series6.Name = "Series1";
            this.chartBarChart.Series.Add(series6);
            this.chartBarChart.Size = new System.Drawing.Size(489, 210);
            this.chartBarChart.TabIndex = 3;
            this.chartBarChart.Text = "chart1";
            this.chartBarChart.Click += new System.EventHandler(this.chartBarChart_Click);
            // 
            // lblStudyTime
            // 
            this.lblStudyTime.AutoSize = true;
            this.lblStudyTime.Location = new System.Drawing.Point(69, 45);
            this.lblStudyTime.Name = "lblStudyTime";
            this.lblStudyTime.Size = new System.Drawing.Size(118, 16);
            this.lblStudyTime.TabIndex = 4;
            this.lblStudyTime.Text = "You studies in total";
            // 
            // lblHours
            // 
            this.lblHours.AutoSize = true;
            this.lblHours.Location = new System.Drawing.Point(69, 78);
            this.lblHours.Name = "lblHours";
            this.lblHours.Size = new System.Drawing.Size(14, 16);
            this.lblHours.TabIndex = 5;
            this.lblHours.Text = "0";
            // 
            // lblStudyTimeH
            // 
            this.lblStudyTimeH.AutoSize = true;
            this.lblStudyTimeH.Location = new System.Drawing.Point(173, 78);
            this.lblStudyTimeH.Name = "lblStudyTimeH";
            this.lblStudyTimeH.Size = new System.Drawing.Size(14, 16);
            this.lblStudyTimeH.TabIndex = 6;
            this.lblStudyTimeH.Text = "h";
            // 
            // lblNoDataYet
            // 
            this.lblNoDataYet.AutoSize = true;
            this.lblNoDataYet.Location = new System.Drawing.Point(228, 182);
            this.lblNoDataYet.Name = "lblNoDataYet";
            this.lblNoDataYet.Size = new System.Drawing.Size(133, 16);
            this.lblNoDataYet.TabIndex = 7;
            this.lblNoDataYet.Text = "You have no data yet";
            // 
            // StatisticsControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lblNoDataYet);
            this.Controls.Add(this.lblStudyTimeH);
            this.Controls.Add(this.lblHours);
            this.Controls.Add(this.lblStudyTime);
            this.Controls.Add(this.chartBarChart);
            this.Controls.Add(this.chartPieChart);
            this.Controls.Add(this.label1);
            this.Name = "StatisticsControl";
            this.Size = new System.Drawing.Size(657, 435);
            this.Load += new System.EventHandler(this.StatisticsControl_Load);
            ((System.ComponentModel.ISupportInitialize)(this.chartPieChart)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartBarChart)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartPieChart;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartBarChart;
        private System.Windows.Forms.Label lblStudyTime;
        private System.Windows.Forms.Label lblHours;
        private System.Windows.Forms.Label lblStudyTimeH;
        private System.Windows.Forms.Label lblNoDataYet;
    }
}
