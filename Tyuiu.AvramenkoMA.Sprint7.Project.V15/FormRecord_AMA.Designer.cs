namespace Tyuiu.AvramenkoMA.Sprint7.Project.V15
{
    partial class FormRecord_AMA
    {
        private System.ComponentModel.IContainer components = null;
        private Label labelCode_AMA;
        private TextBox textBoxCode_AMA;
        private Label labelOrganization_AMA;
        private TextBox textBoxOrganization_AMA;
        private Label labelType_AMA;
        private ComboBox comboBoxType_AMA;
        private Label labelDeadline_AMA;
        private DateTimePicker dateTimePickerDeadline_AMA;
        private Label labelAmount_AMA;
        private TextBox textBoxAmount_AMA;
        private Label labelNotes_AMA;
        private TextBox textBoxNotes_AMA;
        private Label labelResponsible_AMA;
        private TextBox textBoxResponsible_AMA;
        private Label labelPhone_AMA;
        private TextBox textBoxPhone_AMA;
        private Button buttonSaveRecord_AMA;
        private Button buttonCancelRecord_AMA;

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
            labelCode_AMA = new Label();
            textBoxCode_AMA = new TextBox();
            labelOrganization_AMA = new Label();
            textBoxOrganization_AMA = new TextBox();
            labelType_AMA = new Label();
            comboBoxType_AMA = new ComboBox();
            labelDeadline_AMA = new Label();
            dateTimePickerDeadline_AMA = new DateTimePicker();
            labelAmount_AMA = new Label();
            textBoxAmount_AMA = new TextBox();
            labelNotes_AMA = new Label();
            textBoxNotes_AMA = new TextBox();
            labelResponsible_AMA = new Label();
            textBoxResponsible_AMA = new TextBox();
            labelPhone_AMA = new Label();
            textBoxPhone_AMA = new TextBox();
            buttonSaveRecord_AMA = new Button();
            buttonCancelRecord_AMA = new Button();
            SuspendLayout();

            int labelX = 20;
            int inputX = 165;
            int inputW = 280;
            int y = 20;
            int step = 36;

            // Шифр договора
            labelCode_AMA.AutoSize = true;
            labelCode_AMA.Location = new Point(labelX, y + 3);
            labelCode_AMA.Name = "labelCode_AMA";
            labelCode_AMA.Text = "Шифр договора:";
            textBoxCode_AMA.Location = new Point(inputX, y);
            textBoxCode_AMA.Name = "textBoxCode_AMA";
            textBoxCode_AMA.Size = new Size(inputW, 23);
            y += step;

            // Организация
            labelOrganization_AMA.AutoSize = true;
            labelOrganization_AMA.Location = new Point(labelX, y + 3);
            labelOrganization_AMA.Name = "labelOrganization_AMA";
            labelOrganization_AMA.Text = "Организация:";
            textBoxOrganization_AMA.Location = new Point(inputX, y);
            textBoxOrganization_AMA.Name = "textBoxOrganization_AMA";
            textBoxOrganization_AMA.Size = new Size(inputW, 23);
            y += step;

            // Вид договора
            labelType_AMA.AutoSize = true;
            labelType_AMA.Location = new Point(labelX, y + 3);
            labelType_AMA.Name = "labelType_AMA";
            labelType_AMA.Text = "Вид договора:";
            comboBoxType_AMA.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxType_AMA.Items.AddRange(new object[] { "Подряд", "Услуги", "Поставка", "Аренда", "Лицензирование" });
            comboBoxType_AMA.Location = new Point(inputX, y);
            comboBoxType_AMA.Name = "comboBoxType_AMA";
            comboBoxType_AMA.Size = new Size(inputW, 23);
            y += step;

            // Срок выполнения
            labelDeadline_AMA.AutoSize = true;
            labelDeadline_AMA.Location = new Point(labelX, y + 3);
            labelDeadline_AMA.Name = "labelDeadline_AMA";
            labelDeadline_AMA.Text = "Срок выполнения:";
            dateTimePickerDeadline_AMA.Format = DateTimePickerFormat.Short;
            dateTimePickerDeadline_AMA.Location = new Point(inputX, y);
            dateTimePickerDeadline_AMA.Name = "dateTimePickerDeadline_AMA";
            dateTimePickerDeadline_AMA.Size = new Size(inputW, 23);
            y += step;

            // Сумма
            labelAmount_AMA.AutoSize = true;
            labelAmount_AMA.Location = new Point(labelX, y + 3);
            labelAmount_AMA.Name = "labelAmount_AMA";
            labelAmount_AMA.Text = "Сумма (руб.):";
            textBoxAmount_AMA.Location = new Point(inputX, y);
            textBoxAmount_AMA.Name = "textBoxAmount_AMA";
            textBoxAmount_AMA.Size = new Size(inputW, 23);
            y += step;

            // Примечания
            labelNotes_AMA.AutoSize = true;
            labelNotes_AMA.Location = new Point(labelX, y + 3);
            labelNotes_AMA.Name = "labelNotes_AMA";
            labelNotes_AMA.Text = "Примечания:";
            textBoxNotes_AMA.Location = new Point(inputX, y);
            textBoxNotes_AMA.Name = "textBoxNotes_AMA";
            textBoxNotes_AMA.Size = new Size(inputW, 23);
            y += step;

            // Ответственный
            labelResponsible_AMA.AutoSize = true;
            labelResponsible_AMA.Location = new Point(labelX, y + 3);
            labelResponsible_AMA.Name = "labelResponsible_AMA";
            labelResponsible_AMA.Text = "Ответственный:";
            textBoxResponsible_AMA.Location = new Point(inputX, y);
            textBoxResponsible_AMA.Name = "textBoxResponsible_AMA";
            textBoxResponsible_AMA.Size = new Size(inputW, 23);
            y += step;

            // Телефон
            labelPhone_AMA.AutoSize = true;
            labelPhone_AMA.Location = new Point(labelX, y + 3);
            labelPhone_AMA.Name = "labelPhone_AMA";
            labelPhone_AMA.Text = "Телефон:";
            textBoxPhone_AMA.Location = new Point(inputX, y);
            textBoxPhone_AMA.Name = "textBoxPhone_AMA";
            textBoxPhone_AMA.Size = new Size(inputW, 23);
            y += step + 10;

            // Кнопки
            buttonSaveRecord_AMA.Location = new Point(235, y);
            buttonSaveRecord_AMA.Name = "buttonSaveRecord_AMA";
            buttonSaveRecord_AMA.Size = new Size(100, 32);
            buttonSaveRecord_AMA.Text = "Сохранить";
            buttonSaveRecord_AMA.UseVisualStyleBackColor = true;
            buttonSaveRecord_AMA.Click += buttonSaveRecord_AMA_Click;

            buttonCancelRecord_AMA.Location = new Point(345, y);
            buttonCancelRecord_AMA.Name = "buttonCancelRecord_AMA";
            buttonCancelRecord_AMA.Size = new Size(100, 32);
            buttonCancelRecord_AMA.Text = "Отмена";
            buttonCancelRecord_AMA.UseVisualStyleBackColor = true;
            buttonCancelRecord_AMA.Click += buttonCancelRecord_AMA_Click;

            // FormRecord_AMA
            AcceptButton = buttonSaveRecord_AMA;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = buttonCancelRecord_AMA;
            ClientSize = new Size(468, y + 48);
            Controls.Add(labelCode_AMA);
            Controls.Add(textBoxCode_AMA);
            Controls.Add(labelOrganization_AMA);
            Controls.Add(textBoxOrganization_AMA);
            Controls.Add(labelType_AMA);
            Controls.Add(comboBoxType_AMA);
            Controls.Add(labelDeadline_AMA);
            Controls.Add(dateTimePickerDeadline_AMA);
            Controls.Add(labelAmount_AMA);
            Controls.Add(textBoxAmount_AMA);
            Controls.Add(labelNotes_AMA);
            Controls.Add(textBoxNotes_AMA);
            Controls.Add(labelResponsible_AMA);
            Controls.Add(textBoxResponsible_AMA);
            Controls.Add(labelPhone_AMA);
            Controls.Add(textBoxPhone_AMA);
            Controls.Add(buttonSaveRecord_AMA);
            Controls.Add(buttonCancelRecord_AMA);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormRecord_AMA";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Договор | Авраменко М. А.";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
