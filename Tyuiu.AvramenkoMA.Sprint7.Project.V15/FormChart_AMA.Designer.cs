using System.Windows.Forms.DataVisualization.Charting;

namespace Tyuiu.AvramenkoMA.Sprint7.Project.V15
{
    partial class FormChart_AMA
    {
        private System.ComponentModel.IContainer components = null;
        private Chart chartContracts_AMA;
        private Button buttonCloseChart_AMA;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            ChartArea chartArea_AMA = new ChartArea();
            Legend legend_AMA = new Legend();
            chartContracts_AMA = new Chart();
            buttonCloseChart_AMA = new Button();
            ((System.ComponentModel.ISupportInitialize)chartContracts_AMA).BeginInit();
            SuspendLayout();

            // chartContracts_AMA
            chartContracts_AMA.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            chartArea_AMA.Name = "ChartAreaMain_AMA";
            chartContracts_AMA.ChartAreas.Add(chartArea_AMA);
            legend_AMA.Docking = Docking.Bottom;
            legend_AMA.Name = "LegendMain_AMA";
            chartContracts_AMA.Legends.Add(legend_AMA);
            chartContracts_AMA.Location = new Point(12, 12);
            chartContracts_AMA.Name = "chartContracts_AMA";
            chartContracts_AMA.Size = new Size(760, 410);
            chartContracts_AMA.TabIndex = 0;

            // buttonCloseChart_AMA
            buttonCloseChart_AMA.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonCloseChart_AMA.Location = new Point(672, 434);
            buttonCloseChart_AMA.Name = "buttonCloseChart_AMA";
            buttonCloseChart_AMA.Size = new Size(100, 32);
            buttonCloseChart_AMA.TabIndex = 1;
            buttonCloseChart_AMA.Text = "Закрыть";
            buttonCloseChart_AMA.UseVisualStyleBackColor = true;
            buttonCloseChart_AMA.Click += buttonCloseChart_AMA_Click;

            // FormChart_AMA
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 478);
            Controls.Add(buttonCloseChart_AMA);
            Controls.Add(chartContracts_AMA);
            MinimumSize = new Size(600, 400);
            Name = "FormChart_AMA";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Диаграмма сумм договоров | Авраменко М. А.";
            ((System.ComponentModel.ISupportInitialize)chartContracts_AMA).EndInit();
            ResumeLayout(false);
        }
    }
}
