using System.Windows.Forms.DataVisualization.Charting;

namespace Tyuiu.AvramenkoMA.Sprint7.Project.V15
{
    public partial class FormChart_AMA : Form
    {
        public FormChart_AMA(Dictionary<string, double> sumByType)
        {
            InitializeComponent();
            FillChart(sumByType);
        }

        private void FillChart(Dictionary<string, double> sumByType)
        {
            chartContracts_AMA.Series.Clear();
            Series series = new Series("Сумма договоров (руб.)")
            {
                ChartType = SeriesChartType.Column,
                IsValueShownAsLabel = true,
                Color = Color.SteelBlue
            };

            foreach (var item in sumByType.OrderByDescending(x => x.Value))
            {
                series.Points.AddXY(item.Key, Math.Round(item.Value, 0));
            }

            chartContracts_AMA.Series.Add(series);
            chartContracts_AMA.Titles.Clear();
            chartContracts_AMA.Titles.Add("Распределение сумм договоров по видам");
            chartContracts_AMA.ChartAreas[0].AxisX.Title = "Вид договора";
            chartContracts_AMA.ChartAreas[0].AxisY.Title = "Сумма, руб.";
            chartContracts_AMA.ChartAreas[0].AxisX.Interval = 1;
        }

        private void buttonCloseChart_AMA_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}
