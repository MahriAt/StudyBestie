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

namespace StudyBestie
{
    public partial class StatisticsControl : UserControl
    {
        DataBaseManager dataBaseManager = new DataBaseManager();
        DesignManager designManager = new DesignManager();
        public StatisticsControl()
        {
            InitializeComponent();
            DataTable dataSource = dataBaseManager.CalculateStatistics();
            //dataGridView1.DataSource = dataSource;
            chartPieChart.Series.Clear();

            lblNoDataYet.Visible = false;
            designManager.lableTimerDesign(lblNoDataYet);

            designManager.labelDesign(lblStudyTime);
            designManager.labelDesign(lblStudyTimeH);

            chartBarChart.BackColor = Color.Transparent;
            chartPieChart.BackColor = Color.Transparent;


            designManager.lableTimerDesign(lblHours);

            double hours = Math.Round(dataBaseManager.TotalHours() / 60.0, 2);
            if (hours <= 0)
            {
                chartPieChart.Visible = false;
                chartBarChart.Visible = false;
                lblNoDataYet.Visible = true;

            }
            lblHours.Text = hours.ToString();


            ChartArea area = new ChartArea();
            area.BackColor = Color.Transparent;
            area.BorderWidth = 0;

            chartPieChart.ChartAreas.Clear();
            chartPieChart.ChartAreas.Add(area);

            Series series = chartPieChart.Series.Add("Category");
            series.ChartType = SeriesChartType.Pie;
            
            
            series.Label = "#PERCENT{P0}"; // Show percentage on the pie chart
            series.LegendText = "#VALX"; // Show category name and percentage in the legend


            foreach (Legend legend in chartPieChart.Legends)
            {
                legend.BackColor = Color.Transparent;
                legend.BorderColor = Color.Transparent;
                legend.ForeColor = Color.White;
            }

            foreach (DataRow row in dataSource.Rows)
            {
                series.Points.AddXY(row["CategoryName"], row["TotalTime"]);
                series.Points[series.Points.Count - 1].Color = Color.FromArgb(Convert.ToInt32(row["ColorCode"]));
                
            }


        }

        private void LoadWeeklyChart()
        {
            var weeklyData = dataBaseManager.GetWeeklyStudyHours();

            chartBarChart.Series.Clear();
            chartBarChart.ChartAreas.Clear();

            ChartArea area = new ChartArea();

            area.AxisX.Title = "Weekdays";
            area.AxisY.Title = "Hours";
            area.AxisX.LabelStyle.Angle = -45;
            area.AxisY.Minimum = 0;

            area.AxisX.TitleForeColor = Color.White;
            area.AxisY.TitleForeColor = Color.White;
            area.AxisX.LineColor = Color.White;
            area.AxisY.LineColor = Color.White;

            area.AxisY.MajorGrid.Enabled = false;
            area.AxisX.MajorGrid.Enabled = false;
            area.BackColor = Color.Transparent;

            chartBarChart.ChartAreas.Add(area);

            Series series = new Series("Study Hours");

            series.ChartType = SeriesChartType.Column;
            series.Color = Color.FromArgb(100, 140, 220);
            series.IsValueShownAsLabel = true;
            series.LabelFormat = "0.##";

            foreach (var item in weeklyData)
            {
                series.Points.AddXY(item.Key, item.Value);
            }

            chartBarChart.Series.Add(series);
            chartBarChart.Legends.Clear();
        }

        private void chartPieChart_Click(object sender, EventArgs e)
        {

        }

        private void StatisticsControl_Load(object sender, EventArgs e)
        {
            LoadWeeklyChart();
        }

        private void chartBarChart_Click(object sender, EventArgs e)
        {

        }
    }
}
