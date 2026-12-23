namespace Tyuiu.AvramenkoMA.Sprint7.Project.V15
{
    partial class FormMain_AMA
    {
        private System.ComponentModel.IContainer components = null;
        private MenuStrip menuStripMain_AMA;
        private ToolStripMenuItem menuFile_AMA;
        private ToolStripMenuItem menuOpen_AMA;
        private ToolStripMenuItem menuSave_AMA;
        private ToolStripSeparator menuSepFile_AMA;
        private ToolStripMenuItem menuExit_AMA;
        private ToolStripMenuItem menuRecords_AMA;
        private ToolStripMenuItem menuAdd_AMA;
        private ToolStripMenuItem menuEdit_AMA;
        private ToolStripMenuItem menuDelete_AMA;
        private ToolStripMenuItem menuAnalysis_AMA;
        private ToolStripMenuItem menuStats_AMA;
        private ToolStripMenuItem menuChart_AMA;
        private ToolStripMenuItem menuHelp_AMA;
        private ToolStripMenuItem menuGuide_AMA;
        private ToolStripMenuItem menuAbout_AMA;
        private ToolStrip toolStripMain_AMA;
        private ToolStripButton toolButtonOpen_AMA;
        private ToolStripButton toolButtonSave_AMA;
        private ToolStripSeparator toolSep1_AMA;
        private ToolStripButton toolButtonAdd_AMA;
        private ToolStripButton toolButtonEdit_AMA;
        private ToolStripButton toolButtonDelete_AMA;
        private ToolStripSeparator toolSep2_AMA;
        private ToolStripButton toolButtonChart_AMA;
        private ToolStripButton toolButtonGuide_AMA;
        private ToolStripButton toolButtonAbout_AMA;
        private Panel panelControls_AMA;
        private Label labelSearch_AMA;
        private TextBox textBoxSearch_AMA;
        private Button buttonSearch_AMA;
        private Label labelFilterType_AMA;
        private ComboBox comboBoxFilterType_AMA;
        private Label labelSort_AMA;
        private ComboBox comboBoxSort_AMA;
        private Button buttonReset_AMA;
        private GroupBox groupBoxTable_AMA;
        private DataGridView dataGridViewContracts_AMA;
        private GroupBox groupBoxStats_AMA;
        private FlowLayoutPanel flowLayoutPanelStats_AMA;
        private Label labelStatCount_AMA;
        private Label labelStatSum_AMA;
        private Label labelStatAvg_AMA;
        private Label labelStatMin_AMA;
        private Label labelStatMax_AMA;
        private OpenFileDialog openFileDialogCsv_AMA;
        private SaveFileDialog saveFileDialogCsv_AMA;
        private ToolTip toolTipMain_AMA;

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
            components = new System.ComponentModel.Container();
            menuStripMain_AMA = new MenuStrip();
            menuFile_AMA = new ToolStripMenuItem();
            menuOpen_AMA = new ToolStripMenuItem();
            menuSave_AMA = new ToolStripMenuItem();
            menuSepFile_AMA = new ToolStripSeparator();
            menuExit_AMA = new ToolStripMenuItem();
            menuRecords_AMA = new ToolStripMenuItem();
            menuAdd_AMA = new ToolStripMenuItem();
            menuEdit_AMA = new ToolStripMenuItem();
            menuDelete_AMA = new ToolStripMenuItem();
            menuAnalysis_AMA = new ToolStripMenuItem();
            menuStats_AMA = new ToolStripMenuItem();
            menuChart_AMA = new ToolStripMenuItem();
            menuHelp_AMA = new ToolStripMenuItem();
            menuGuide_AMA = new ToolStripMenuItem();
            menuAbout_AMA = new ToolStripMenuItem();
            toolStripMain_AMA = new ToolStrip();
            toolButtonOpen_AMA = new ToolStripButton();
            toolButtonSave_AMA = new ToolStripButton();
            toolSep1_AMA = new ToolStripSeparator();
            toolButtonAdd_AMA = new ToolStripButton();
            toolButtonEdit_AMA = new ToolStripButton();
            toolButtonDelete_AMA = new ToolStripButton();
            toolSep2_AMA = new ToolStripSeparator();
            toolButtonChart_AMA = new ToolStripButton();
            toolButtonGuide_AMA = new ToolStripButton();
            toolButtonAbout_AMA = new ToolStripButton();
            panelControls_AMA = new Panel();
            labelSearch_AMA = new Label();
            textBoxSearch_AMA = new TextBox();
            buttonSearch_AMA = new Button();
            labelFilterType_AMA = new Label();
            comboBoxFilterType_AMA = new ComboBox();
            labelSort_AMA = new Label();
            comboBoxSort_AMA = new ComboBox();
            buttonReset_AMA = new Button();
            groupBoxTable_AMA = new GroupBox();
            dataGridViewContracts_AMA = new DataGridView();
            groupBoxStats_AMA = new GroupBox();
            flowLayoutPanelStats_AMA = new FlowLayoutPanel();
            labelStatCount_AMA = new Label();
            labelStatSum_AMA = new Label();
            labelStatAvg_AMA = new Label();
            labelStatMin_AMA = new Label();
            labelStatMax_AMA = new Label();
            openFileDialogCsv_AMA = new OpenFileDialog();
            saveFileDialogCsv_AMA = new SaveFileDialog();
            toolTipMain_AMA = new ToolTip(components);

            menuStripMain_AMA.SuspendLayout();
            toolStripMain_AMA.SuspendLayout();
            panelControls_AMA.SuspendLayout();
            groupBoxTable_AMA.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewContracts_AMA).BeginInit();
            groupBoxStats_AMA.SuspendLayout();
            flowLayoutPanelStats_AMA.SuspendLayout();
            SuspendLayout();

            // menuStripMain_AMA
            menuStripMain_AMA.Items.AddRange(new ToolStripItem[] { menuFile_AMA, menuRecords_AMA, menuAnalysis_AMA, menuHelp_AMA });
            menuStripMain_AMA.Name = "menuStripMain_AMA";
            menuStripMain_AMA.TabIndex = 0;

            menuFile_AMA.DropDownItems.AddRange(new ToolStripItem[] { menuOpen_AMA, menuSave_AMA, menuSepFile_AMA, menuExit_AMA });
            menuFile_AMA.Name = "menuFile_AMA";
            menuFile_AMA.Text = "Файл";

            menuOpen_AMA.Name = "menuOpen_AMA";
            menuOpen_AMA.Text = "Открыть CSV...";
            menuOpen_AMA.Click += menuOpen_AMA_Click;

            menuSave_AMA.Name = "menuSave_AMA";
            menuSave_AMA.Text = "Сохранить CSV...";
            menuSave_AMA.Click += menuSave_AMA_Click;

            menuSepFile_AMA.Name = "menuSepFile_AMA";

            menuExit_AMA.Name = "menuExit_AMA";
            menuExit_AMA.Text = "Выход";
            menuExit_AMA.Click += menuExit_AMA_Click;

            menuRecords_AMA.DropDownItems.AddRange(new ToolStripItem[] { menuAdd_AMA, menuEdit_AMA, menuDelete_AMA });
            menuRecords_AMA.Name = "menuRecords_AMA";
            menuRecords_AMA.Text = "Записи";

            menuAdd_AMA.Name = "menuAdd_AMA";
            menuAdd_AMA.Text = "Добавить договор";
            menuAdd_AMA.Click += menuAdd_AMA_Click;

            menuEdit_AMA.Name = "menuEdit_AMA";
            menuEdit_AMA.Text = "Редактировать договор";
            menuEdit_AMA.Click += menuEdit_AMA_Click;

            menuDelete_AMA.Name = "menuDelete_AMA";
            menuDelete_AMA.Text = "Удалить договор";
            menuDelete_AMA.Click += menuDelete_AMA_Click;

            menuAnalysis_AMA.DropDownItems.AddRange(new ToolStripItem[] { menuStats_AMA, menuChart_AMA });
            menuAnalysis_AMA.Name = "menuAnalysis_AMA";
            menuAnalysis_AMA.Text = "Анализ";

            menuStats_AMA.Name = "menuStats_AMA";
            menuStats_AMA.Text = "Показать статистику";
            menuStats_AMA.Click += menuStats_AMA_Click;

            menuChart_AMA.Name = "menuChart_AMA";
            menuChart_AMA.Text = "Построить график";
            menuChart_AMA.Click += menuChart_AMA_Click;

            menuHelp_AMA.DropDownItems.AddRange(new ToolStripItem[] { menuGuide_AMA, menuAbout_AMA });
            menuHelp_AMA.Name = "menuHelp_AMA";
            menuHelp_AMA.Text = "Справка";

            menuGuide_AMA.Name = "menuGuide_AMA";
            menuGuide_AMA.Text = "Руководство пользователя";
            menuGuide_AMA.Click += menuGuide_AMA_Click;

            menuAbout_AMA.Name = "menuAbout_AMA";
            menuAbout_AMA.Text = "О программе";
            menuAbout_AMA.Click += menuAbout_AMA_Click;

            // toolStripMain_AMA
            toolStripMain_AMA.GripStyle = ToolStripGripStyle.Hidden;
            toolStripMain_AMA.Items.AddRange(new ToolStripItem[]
            {
                toolButtonOpen_AMA,
                toolButtonSave_AMA,
                toolSep1_AMA,
                toolButtonAdd_AMA,
                toolButtonEdit_AMA,
                toolButtonDelete_AMA,
                toolSep2_AMA,
                toolButtonChart_AMA,
                toolButtonGuide_AMA,
                toolButtonAbout_AMA
            });
            toolStripMain_AMA.Name = "toolStripMain_AMA";
            toolStripMain_AMA.Padding = new Padding(4, 2, 4, 2);

            toolButtonOpen_AMA.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
            toolButtonOpen_AMA.Name = "toolButtonOpen_AMA";
            toolButtonOpen_AMA.Text = "Открыть CSV";
            toolButtonOpen_AMA.ToolTipText = "Загрузить таблицу договоров из CSV-файла";
            toolButtonOpen_AMA.Click += menuOpen_AMA_Click;

            toolButtonSave_AMA.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
            toolButtonSave_AMA.Name = "toolButtonSave_AMA";
            toolButtonSave_AMA.Text = "Сохранить CSV";
            toolButtonSave_AMA.ToolTipText = "Сохранить все договоры в CSV-файл";
            toolButtonSave_AMA.Click += menuSave_AMA_Click;

            toolSep1_AMA.Name = "toolSep1_AMA";

            toolButtonAdd_AMA.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
            toolButtonAdd_AMA.Name = "toolButtonAdd_AMA";
            toolButtonAdd_AMA.Text = "Добавить";
            toolButtonAdd_AMA.ToolTipText = "Добавить новый договор";
            toolButtonAdd_AMA.Click += menuAdd_AMA_Click;

            toolButtonEdit_AMA.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
            toolButtonEdit_AMA.Name = "toolButtonEdit_AMA";
            toolButtonEdit_AMA.Text = "Изменить";
            toolButtonEdit_AMA.ToolTipText = "Редактировать выбранный договор";
            toolButtonEdit_AMA.Click += menuEdit_AMA_Click;

            toolButtonDelete_AMA.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
            toolButtonDelete_AMA.Name = "toolButtonDelete_AMA";
            toolButtonDelete_AMA.Text = "Удалить";
            toolButtonDelete_AMA.ToolTipText = "Удалить выбранный договор";
            toolButtonDelete_AMA.Click += menuDelete_AMA_Click;

            toolSep2_AMA.Name = "toolSep2_AMA";

            toolButtonChart_AMA.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
            toolButtonChart_AMA.Name = "toolButtonChart_AMA";
            toolButtonChart_AMA.Text = "График";
            toolButtonChart_AMA.ToolTipText = "Построить гистограмму сумм по видам договоров";
            toolButtonChart_AMA.Click += menuChart_AMA_Click;

            toolButtonGuide_AMA.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
            toolButtonGuide_AMA.Name = "toolButtonGuide_AMA";
            toolButtonGuide_AMA.Text = "Руководство";
            toolButtonGuide_AMA.ToolTipText = "Открыть краткое руководство пользователя";
            toolButtonGuide_AMA.Click += menuGuide_AMA_Click;

            toolButtonAbout_AMA.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
            toolButtonAbout_AMA.Name = "toolButtonAbout_AMA";
            toolButtonAbout_AMA.Text = "О программе";
            toolButtonAbout_AMA.ToolTipText = "Справочная информация о программе";
            toolButtonAbout_AMA.Click += menuAbout_AMA_Click;

            // panelControls_AMA
            panelControls_AMA.Controls.Add(buttonReset_AMA);
            panelControls_AMA.Controls.Add(comboBoxSort_AMA);
            panelControls_AMA.Controls.Add(labelSort_AMA);
            panelControls_AMA.Controls.Add(comboBoxFilterType_AMA);
            panelControls_AMA.Controls.Add(labelFilterType_AMA);
            panelControls_AMA.Controls.Add(buttonSearch_AMA);
            panelControls_AMA.Controls.Add(textBoxSearch_AMA);
            panelControls_AMA.Controls.Add(labelSearch_AMA);
            panelControls_AMA.Dock = DockStyle.Top;
            panelControls_AMA.Height = 46;
            panelControls_AMA.Name = "panelControls_AMA";
            panelControls_AMA.Padding = new Padding(10, 8, 10, 8);

            labelSearch_AMA.AutoSize = true;
            labelSearch_AMA.Location = new Point(12, 15);
            labelSearch_AMA.Name = "labelSearch_AMA";
            labelSearch_AMA.Text = "Поиск:";

            textBoxSearch_AMA.Location = new Point(62, 11);
            textBoxSearch_AMA.Name = "textBoxSearch_AMA";
            textBoxSearch_AMA.Size = new Size(190, 23);
            toolTipMain_AMA.SetToolTip(textBoxSearch_AMA, "Введите слово или шифр для поиска по всем столбцам");

            buttonSearch_AMA.Location = new Point(260, 10);
            buttonSearch_AMA.Name = "buttonSearch_AMA";
            buttonSearch_AMA.Size = new Size(76, 26);
            buttonSearch_AMA.Text = "Найти";
            buttonSearch_AMA.UseVisualStyleBackColor = true;
            toolTipMain_AMA.SetToolTip(buttonSearch_AMA, "Выполнить поиск в таблице");
            buttonSearch_AMA.Click += buttonSearch_AMA_Click;

            labelFilterType_AMA.AutoSize = true;
            labelFilterType_AMA.Location = new Point(352, 15);
            labelFilterType_AMA.Name = "labelFilterType_AMA";
            labelFilterType_AMA.Text = "Вид:";

            comboBoxFilterType_AMA.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxFilterType_AMA.Items.AddRange(new object[] { "Все", "Подряд", "Услуги", "Поставка", "Аренда", "Лицензирование" });
            comboBoxFilterType_AMA.Location = new Point(390, 11);
            comboBoxFilterType_AMA.Name = "comboBoxFilterType_AMA";
            comboBoxFilterType_AMA.Size = new Size(140, 23);
            toolTipMain_AMA.SetToolTip(comboBoxFilterType_AMA, "Фильтрация договоров по виду");
            comboBoxFilterType_AMA.SelectedIndexChanged += comboBoxFilterType_AMA_SelectedIndexChanged;

            labelSort_AMA.AutoSize = true;
            labelSort_AMA.Location = new Point(546, 15);
            labelSort_AMA.Name = "labelSort_AMA";
            labelSort_AMA.Text = "Сортировка:";

            comboBoxSort_AMA.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxSort_AMA.Items.AddRange(new object[]
            {
                "Без сортировки",
                "Сумма (возр.)",
                "Сумма (убыв.)",
                "Организация (А-Я)",
                "Срок выполнения"
            });
            comboBoxSort_AMA.Location = new Point(630, 11);
            comboBoxSort_AMA.Name = "comboBoxSort_AMA";
            comboBoxSort_AMA.Size = new Size(155, 23);
            toolTipMain_AMA.SetToolTip(comboBoxSort_AMA, "Выбор поля для сортировки таблицы");
            comboBoxSort_AMA.SelectedIndexChanged += comboBoxSort_AMA_SelectedIndexChanged;

            buttonReset_AMA.Location = new Point(795, 10);
            buttonReset_AMA.Name = "buttonReset_AMA";
            buttonReset_AMA.Size = new Size(78, 26);
            buttonReset_AMA.Text = "Сброс";
            buttonReset_AMA.UseVisualStyleBackColor = true;
            toolTipMain_AMA.SetToolTip(buttonReset_AMA, "Сбросить поиск, фильтр и сортировку");
            buttonReset_AMA.Click += buttonReset_AMA_Click;

            // groupBoxTable_AMA
            groupBoxTable_AMA.Controls.Add(dataGridViewContracts_AMA);
            groupBoxTable_AMA.Dock = DockStyle.Fill;
            groupBoxTable_AMA.Name = "groupBoxTable_AMA";
            groupBoxTable_AMA.Padding = new Padding(8);
            groupBoxTable_AMA.Text = "Список договоров";

            // dataGridViewContracts_AMA
            dataGridViewContracts_AMA.AllowUserToAddRows = false;
            dataGridViewContracts_AMA.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewContracts_AMA.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewContracts_AMA.Dock = DockStyle.Fill;
            dataGridViewContracts_AMA.MultiSelect = false;
            dataGridViewContracts_AMA.Name = "dataGridViewContracts_AMA";
            dataGridViewContracts_AMA.ReadOnly = true;
            dataGridViewContracts_AMA.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            toolTipMain_AMA.SetToolTip(dataGridViewContracts_AMA, "Двойной клик по строке открывает окно редактирования договора");
            dataGridViewContracts_AMA.CellDoubleClick += dataGridViewContracts_AMA_CellDoubleClick;

            // groupBoxStats_AMA
            groupBoxStats_AMA.Controls.Add(flowLayoutPanelStats_AMA);
            groupBoxStats_AMA.Dock = DockStyle.Bottom;
            groupBoxStats_AMA.Height = 56;
            groupBoxStats_AMA.Name = "groupBoxStats_AMA";
            groupBoxStats_AMA.Padding = new Padding(8, 4, 8, 4);
            groupBoxStats_AMA.Text = "Статистика по отображаемым договорам";

            flowLayoutPanelStats_AMA.Controls.Add(labelStatCount_AMA);
            flowLayoutPanelStats_AMA.Controls.Add(labelStatSum_AMA);
            flowLayoutPanelStats_AMA.Controls.Add(labelStatAvg_AMA);
            flowLayoutPanelStats_AMA.Controls.Add(labelStatMin_AMA);
            flowLayoutPanelStats_AMA.Controls.Add(labelStatMax_AMA);
            flowLayoutPanelStats_AMA.Dock = DockStyle.Fill;
            flowLayoutPanelStats_AMA.Name = "flowLayoutPanelStats_AMA";

            Font statFont = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            Padding statMargin = new Padding(10, 4, 24, 4);

            labelStatCount_AMA.AutoSize = true;
            labelStatCount_AMA.Font = statFont;
            labelStatCount_AMA.Margin = statMargin;
            labelStatCount_AMA.Name = "labelStatCount_AMA";
            labelStatCount_AMA.Text = "Записей: 0";

            labelStatSum_AMA.AutoSize = true;
            labelStatSum_AMA.Font = statFont;
            labelStatSum_AMA.Margin = statMargin;
            labelStatSum_AMA.Name = "labelStatSum_AMA";
            labelStatSum_AMA.Text = "Сумма: 0 руб.";

            labelStatAvg_AMA.AutoSize = true;
            labelStatAvg_AMA.Font = statFont;
            labelStatAvg_AMA.Margin = statMargin;
            labelStatAvg_AMA.Name = "labelStatAvg_AMA";
            labelStatAvg_AMA.Text = "Среднее: 0 руб.";

            labelStatMin_AMA.AutoSize = true;
            labelStatMin_AMA.Font = statFont;
            labelStatMin_AMA.Margin = statMargin;
            labelStatMin_AMA.Name = "labelStatMin_AMA";
            labelStatMin_AMA.Text = "Мин.: 0 руб.";

            labelStatMax_AMA.AutoSize = true;
            labelStatMax_AMA.Font = statFont;
            labelStatMax_AMA.Margin = statMargin;
            labelStatMax_AMA.Name = "labelStatMax_AMA";
            labelStatMax_AMA.Text = "Макс.: 0 руб.";

            // FormMain_AMA
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1024, 600);
            Controls.Add(groupBoxTable_AMA);
            Controls.Add(groupBoxStats_AMA);
            Controls.Add(panelControls_AMA);
            Controls.Add(toolStripMain_AMA);
            Controls.Add(menuStripMain_AMA);
            MainMenuStrip = menuStripMain_AMA;
            MinimumSize = new Size(920, 480);
            Name = "FormMain_AMA";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 7 | Вариант 15 | Договорная деятельность организации | Авраменко М. А.";

            menuStripMain_AMA.ResumeLayout(false);
            menuStripMain_AMA.PerformLayout();
            toolStripMain_AMA.ResumeLayout(false);
            toolStripMain_AMA.PerformLayout();
            panelControls_AMA.ResumeLayout(false);
            panelControls_AMA.PerformLayout();
            groupBoxTable_AMA.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewContracts_AMA).EndInit();
            groupBoxStats_AMA.ResumeLayout(false);
            flowLayoutPanelStats_AMA.ResumeLayout(false);
            flowLayoutPanelStats_AMA.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
