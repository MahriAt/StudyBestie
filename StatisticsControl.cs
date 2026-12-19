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
        public StatisticsControl()
        {
            InitializeComponent();
            DataTable dataSource = dataBaseManager.CalculateStatistics();
            //dataGridView1.DataSource = dataSource;
            chartPieChart.Series.Clear();
            Series series = chartPieChart.Series.Add("Category");
            series.ChartType = SeriesChartType.Pie;
            
            series.Label = "#PERCENT{P0}"; // Show percentage on the pie chart
            series.LegendText = "#VALX"; // Show category name and percentage in the legend


            foreach (DataRow row in dataSource.Rows)
            {
                series.Points.AddXY(row["CategoryName"], row["TotalTime"]);
                series.Points[series.Points.Count - 1].Color = Color.FromArgb(Convert.ToInt32(row["ColorCode"]));
                
            }


        }

        
    }
}
