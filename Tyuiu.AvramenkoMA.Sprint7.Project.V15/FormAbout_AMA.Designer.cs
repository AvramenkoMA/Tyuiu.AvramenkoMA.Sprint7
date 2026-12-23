namespace Tyuiu.AvramenkoMA.Sprint7.Project.V15
{
    partial class FormAbout_AMA
    {
        private System.ComponentModel.IContainer components = null;
        private Label labelTitleAbout_AMA;
        private Label labelInfoAbout_AMA;
        private Button buttonCloseAbout_AMA;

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
            labelTitleAbout_AMA = new Label();
            labelInfoAbout_AMA = new Label();
            buttonCloseAbout_AMA = new Button();
            SuspendLayout();

            // labelTitleAbout_AMA
            labelTitleAbout_AMA.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            labelTitleAbout_AMA.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            labelTitleAbout_AMA.Location = new Point(20, 20);
            labelTitleAbout_AMA.Name = "labelTitleAbout_AMA";
            labelTitleAbout_AMA.Size = new Size(420, 32);
            labelTitleAbout_AMA.TabIndex = 0;
            labelTitleAbout_AMA.Text = "Учёт договорной деятельности организации";

            // labelInfoAbout_AMA
            labelInfoAbout_AMA.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            labelInfoAbout_AMA.Font = new Font("Segoe UI", 9.5F);
            labelInfoAbout_AMA.Location = new Point(20, 62);
            labelInfoAbout_AMA.Name = "labelInfoAbout_AMA";
            labelInfoAbout_AMA.Size = new Size(420, 145);
            labelInfoAbout_AMA.TabIndex = 1;
            labelInfoAbout_AMA.Text = "Итоговый проект — Спринт #7\r\n" +
                                      "Вариант: 15\r\n" +
                                      "Предметная область: Договорная деятельность организации\r\n\r\n" +
                                      "Выполнил: Авраменко М. А.\r\n" +
                                      "Группа: ПИНб-26-1\r\n" +
                                      "Тюменский индустриальный университет (ТИУ), 2026 г.";

            // buttonCloseAbout_AMA
            buttonCloseAbout_AMA.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonCloseAbout_AMA.Location = new Point(340, 220);
            buttonCloseAbout_AMA.Name = "buttonCloseAbout_AMA";
            buttonCloseAbout_AMA.Size = new Size(100, 32);
            buttonCloseAbout_AMA.TabIndex = 2;
            buttonCloseAbout_AMA.Text = "Закрыть";
            buttonCloseAbout_AMA.UseVisualStyleBackColor = true;
            buttonCloseAbout_AMA.Click += buttonCloseAbout_AMA_Click;

            // FormAbout_AMA
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(460, 268);
            Controls.Add(buttonCloseAbout_AMA);
            Controls.Add(labelInfoAbout_AMA);
            Controls.Add(labelTitleAbout_AMA);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormAbout_AMA";
            StartPosition = FormStartPosition.CenterParent;
            Text = "О программе | Авраменко М. А.";
            ResumeLayout(false);
        }
    }
}
