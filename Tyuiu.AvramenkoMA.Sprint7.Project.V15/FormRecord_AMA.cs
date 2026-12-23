using Tyuiu.AvramenkoMA.Sprint7.Project.V15.Lib;

namespace Tyuiu.AvramenkoMA.Sprint7.Project.V15
{
    public partial class FormRecord_AMA : Form
    {
        public string ContractCode => textBoxCode_AMA.Text.Trim();
        public string Organization => textBoxOrganization_AMA.Text.Trim();
        public string ContractType => comboBoxType_AMA.Text.Trim();
        public string Deadline => dateTimePickerDeadline_AMA.Value.ToString("yyyy-MM-dd");
        public string Amount => textBoxAmount_AMA.Text.Trim();
        public string Notes => textBoxNotes_AMA.Text.Trim();
        public string Responsible => textBoxResponsible_AMA.Text.Trim();
        public string Phone => textBoxPhone_AMA.Text.Trim();

        public FormRecord_AMA()
        {
            InitializeComponent();
            Text = "Добавление договора | Авраменко М. А.";
            comboBoxType_AMA.SelectedIndex = 0;
        }

        public FormRecord_AMA(
            string code,
            string organization,
            string type,
            string deadline,
            string amount,
            string notes,
            string responsible,
            string phone)
        {
            InitializeComponent();
            Text = "Редактирование договора | Авраменко М. А.";
            textBoxCode_AMA.Text = code;
            textBoxOrganization_AMA.Text = organization;
            comboBoxType_AMA.Text = type;
            if (DateTime.TryParse(deadline, out DateTime parsedDate))
            {
                dateTimePickerDeadline_AMA.Value = parsedDate;
            }
            textBoxAmount_AMA.Text = amount;
            textBoxNotes_AMA.Text = notes;
            textBoxResponsible_AMA.Text = responsible;
            textBoxPhone_AMA.Text = phone;
        }

        private void buttonSaveRecord_AMA_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxCode_AMA.Text) ||
                string.IsNullOrWhiteSpace(textBoxOrganization_AMA.Text))
            {
                MessageBox.Show(
                    "Заполните поля «Шифр договора» и «Организация».",
                    "Проверка данных",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            double amountValue = DataService.ParseDouble(textBoxAmount_AMA.Text);
            if (amountValue < 0)
            {
                MessageBox.Show(
                    "Сумма договора не может быть отрицательной.",
                    "Проверка данных",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void buttonCancelRecord_AMA_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
