using System.Data;
using Tyuiu.AvramenkoMA.Sprint7.Project.V15.Lib;

namespace Tyuiu.AvramenkoMA.Sprint7.Project.V15
{
    public partial class FormMain_AMA : Form
    {
        private readonly DataService dataService = new DataService();
        private DataTable sourceTable;
        private DataTable viewTable;
        private string currentFilePath = string.Empty;

        public FormMain_AMA()
        {
            InitializeComponent();
            sourceTable = dataService.CreateEmptyTable();
            viewTable = sourceTable.Copy();
            comboBoxFilterType_AMA.SelectedIndex = 0;
            comboBoxSort_AMA.SelectedIndex = 0;
            LoadIcons();
            ApplyView();
        }

        private Image? LoadIcon(string fileName)
        {
            string path = Path.Combine(AppContext.BaseDirectory, "Icons", fileName);
            if (!File.Exists(path))
            {
                return null;
            }
            return Image.FromFile(path);
        }

        private void LoadIcons()
        {
            Image? iconOpen = LoadIcon("folder_table.png");
            Image? iconSave = LoadIcon("disk.png");
            Image? iconExit = LoadIcon("door_out.png");
            Image? iconAdd = LoadIcon("add.png");
            Image? iconEdit = LoadIcon("pencil.png");
            Image? iconDelete = LoadIcon("delete.png");
            Image? iconStats = LoadIcon("help.png");
            Image? iconChart = LoadIcon("chart_bar.png");
            Image? iconGuide = LoadIcon("page_white_text.png");
            Image? iconAbout = LoadIcon("information.png");
            Image? iconSearch = LoadIcon("magnifier.png");
            Image? iconReset = LoadIcon("arrow_refresh.png");

            // Меню
            menuOpen_AMA.Image = iconOpen;
            menuSave_AMA.Image = iconSave;
            menuExit_AMA.Image = iconExit;
            menuAdd_AMA.Image = iconAdd;
            menuEdit_AMA.Image = iconEdit;
            menuDelete_AMA.Image = iconDelete;
            menuStats_AMA.Image = iconStats;
            menuChart_AMA.Image = iconChart;
            menuGuide_AMA.Image = iconGuide;
            menuAbout_AMA.Image = iconAbout;

            // Панель инструментов
            toolButtonOpen_AMA.Image = iconOpen;
            toolButtonSave_AMA.Image = iconSave;
            toolButtonAdd_AMA.Image = iconAdd;
            toolButtonEdit_AMA.Image = iconEdit;
            toolButtonDelete_AMA.Image = iconDelete;
            toolButtonChart_AMA.Image = iconChart;
            toolButtonGuide_AMA.Image = iconGuide;
            toolButtonAbout_AMA.Image = iconAbout;

            // Кнопки поиска и сброса
            buttonSearch_AMA.Image = iconSearch;
            buttonSearch_AMA.ImageAlign = ContentAlignment.MiddleLeft;
            buttonSearch_AMA.TextImageRelation = TextImageRelation.ImageBeforeText;

            buttonReset_AMA.Image = iconReset;
            buttonReset_AMA.ImageAlign = ContentAlignment.MiddleLeft;
            buttonReset_AMA.TextImageRelation = TextImageRelation.ImageBeforeText;
        }

        private void ApplyView()
        {
            DataTable temp = dataService.FilterByType(sourceTable, comboBoxFilterType_AMA.Text);
            temp = dataService.Search(temp, textBoxSearch_AMA.Text);

            switch (comboBoxSort_AMA.SelectedIndex)
            {
                case 1:
                    temp = dataService.SortTable(temp, "Сумма", true);
                    break;
                case 2:
                    temp = dataService.SortTable(temp, "Сумма", false);
                    break;
                case 3:
                    temp = dataService.SortTable(temp, "Организация", true);
                    break;
                case 4:
                    temp = dataService.SortTable(temp, "Срок выполнения", true);
                    break;
            }

            viewTable = temp;
            dataGridViewContracts_AMA.DataSource = viewTable;
            UpdateStatistics();
        }

        private void UpdateStatistics()
        {
            ContractStats stats = dataService.GetStatistics(viewTable, "Сумма");
            labelStatCount_AMA.Text = $"Записей: {stats.Count}";
            labelStatSum_AMA.Text = $"Сумма: {stats.Sum:N0} руб.";
            labelStatAvg_AMA.Text = $"Среднее: {stats.Average:N0} руб.";
            labelStatMin_AMA.Text = $"Мин.: {stats.Min:N0} руб.";
            labelStatMax_AMA.Text = $"Макс.: {stats.Max:N0} руб.";
        }

        private DataRow? FindSelectedSourceRow()
        {
            if (dataGridViewContracts_AMA.CurrentRow == null)
            {
                return null;
            }

            string code = Convert.ToString(dataGridViewContracts_AMA.CurrentRow.Cells["Шифр договора"].Value) ?? string.Empty;
            string org = Convert.ToString(dataGridViewContracts_AMA.CurrentRow.Cells["Организация"].Value) ?? string.Empty;

            foreach (DataRow row in sourceTable.Rows)
            {
                string rowCode = Convert.ToString(row["Шифр договора"]) ?? string.Empty;
                string rowOrg = Convert.ToString(row["Организация"]) ?? string.Empty;
                if (rowCode == code && rowOrg == org)
                {
                    return row;
                }
            }
            return null;
        }

        private void OpenCsvFile()
        {
            openFileDialogCsv_AMA.Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";
            if (openFileDialogCsv_AMA.ShowDialog() == DialogResult.OK)
            {
                currentFilePath = openFileDialogCsv_AMA.FileName;
                sourceTable = dataService.LoadCsv(currentFilePath);
                ApplyView();
            }
        }

        private void SaveCsvFile()
        {
            saveFileDialogCsv_AMA.Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";
            saveFileDialogCsv_AMA.FileName = string.IsNullOrEmpty(currentFilePath)
                ? "Contracts.csv"
                : Path.GetFileName(currentFilePath);

            if (saveFileDialogCsv_AMA.ShowDialog() == DialogResult.OK)
            {
                currentFilePath = saveFileDialogCsv_AMA.FileName;
                dataService.SaveCsv(sourceTable, currentFilePath);
                MessageBox.Show(
                    "Данные успешно сохранены в файл.",
                    "Сохранение CSV",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void AddRecord()
        {
            using FormRecord_AMA form = new FormRecord_AMA();
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                sourceTable.Rows.Add(
                    form.ContractCode,
                    form.Organization,
                    form.ContractType,
                    form.Deadline,
                    form.Amount,
                    form.Notes,
                    form.Responsible,
                    form.Phone);
                ApplyView();
            }
        }

        private void EditRecord()
        {
            DataRow? row = FindSelectedSourceRow();
            if (row == null)
            {
                MessageBox.Show("Выберите договор для редактирования.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using FormRecord_AMA form = new FormRecord_AMA(
                Convert.ToString(row["Шифр договора"]) ?? string.Empty,
                Convert.ToString(row["Организация"]) ?? string.Empty,
                Convert.ToString(row["Вид договора"]) ?? string.Empty,
                Convert.ToString(row["Срок выполнения"]) ?? string.Empty,
                Convert.ToString(row["Сумма"]) ?? string.Empty,
                Convert.ToString(row["Примечания"]) ?? string.Empty,
                Convert.ToString(row["Ответственный"]) ?? string.Empty,
                Convert.ToString(row["Телефон"]) ?? string.Empty);

            if (form.ShowDialog(this) == DialogResult.OK)
            {
                row["Шифр договора"] = form.ContractCode;
                row["Организация"] = form.Organization;
                row["Вид договора"] = form.ContractType;
                row["Срок выполнения"] = form.Deadline;
                row["Сумма"] = form.Amount;
                row["Примечания"] = form.Notes;
                row["Ответственный"] = form.Responsible;
                row["Телефон"] = form.Phone;
                ApplyView();
            }
        }

        private void DeleteRecord()
        {
            DataRow? row = FindSelectedSourceRow();
            if (row == null)
            {
                MessageBox.Show("Выберите договор для удаления.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Удалить договор «{row["Шифр договора"]}» ({row["Организация"]})?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                sourceTable.Rows.Remove(row);
                ApplyView();
            }
        }

        private void ShowChart()
        {
            if (viewTable.Rows.Count == 0)
            {
                MessageBox.Show("Нет данных для построения графика.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Dictionary<string, double> sumByType = dataService.GetSumByType(viewTable);
            using FormChart_AMA form = new FormChart_AMA(sumByType);
            form.ShowDialog(this);
        }

        private void ShowStatisticsMessage()
        {
            ContractStats stats = dataService.GetStatistics(viewTable, "Сумма");
            MessageBox.Show(
                $"Количество договоров: {stats.Count}\r\n" +
                $"Общая сумма: {stats.Sum:N2} руб.\r\n" +
                $"Средняя сумма: {stats.Average:N2} руб.\r\n" +
                $"Минимальная сумма: {stats.Min:N2} руб.\r\n" +
                $"Максимальная сумма: {stats.Max:N2} руб.",
                "Статистика по договорам",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        // Обработчики меню и панели инструментов
        private void menuOpen_AMA_Click(object? sender, EventArgs e) => OpenCsvFile();
        private void menuSave_AMA_Click(object? sender, EventArgs e) => SaveCsvFile();
        private void menuExit_AMA_Click(object? sender, EventArgs e) => Close();
        private void menuAdd_AMA_Click(object? sender, EventArgs e) => AddRecord();
        private void menuEdit_AMA_Click(object? sender, EventArgs e) => EditRecord();
        private void menuDelete_AMA_Click(object? sender, EventArgs e) => DeleteRecord();
        private void menuStats_AMA_Click(object? sender, EventArgs e) => ShowStatisticsMessage();
        private void menuChart_AMA_Click(object? sender, EventArgs e) => ShowChart();
        private void menuGuide_AMA_Click(object? sender, EventArgs e)
        {
            using FormGuide_AMA form = new FormGuide_AMA();
            form.ShowDialog(this);
        }
        private void menuAbout_AMA_Click(object? sender, EventArgs e)
        {
            using FormAbout_AMA form = new FormAbout_AMA();
            form.ShowDialog(this);
        }

        // Обработчики поиска, фильтрации и сортировки
        private void buttonSearch_AMA_Click(object? sender, EventArgs e) => ApplyView();
        private void comboBoxFilterType_AMA_SelectedIndexChanged(object? sender, EventArgs e) => ApplyView();
        private void comboBoxSort_AMA_SelectedIndexChanged(object? sender, EventArgs e) => ApplyView();
        private void buttonReset_AMA_Click(object? sender, EventArgs e)
        {
            textBoxSearch_AMA.Clear();
            comboBoxFilterType_AMA.SelectedIndex = 0;
            comboBoxSort_AMA.SelectedIndex = 0;
            ApplyView();
        }
        private void dataGridViewContracts_AMA_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                EditRecord();
            }
        }
    }
}
