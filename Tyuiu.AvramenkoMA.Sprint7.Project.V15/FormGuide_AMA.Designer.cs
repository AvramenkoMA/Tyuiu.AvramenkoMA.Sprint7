namespace Tyuiu.AvramenkoMA.Sprint7.Project.V15
{
    partial class FormGuide_AMA
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox textBoxGuide_AMA;
        private Button buttonCloseGuide_AMA;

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
            textBoxGuide_AMA = new TextBox();
            buttonCloseGuide_AMA = new Button();
            SuspendLayout();

            // textBoxGuide_AMA
            textBoxGuide_AMA.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            textBoxGuide_AMA.BackColor = Color.White;
            textBoxGuide_AMA.Font = new Font("Segoe UI", 9.5F);
            textBoxGuide_AMA.Location = new Point(16, 16);
            textBoxGuide_AMA.Multiline = true;
            textBoxGuide_AMA.Name = "textBoxGuide_AMA";
            textBoxGuide_AMA.ReadOnly = true;
            textBoxGuide_AMA.ScrollBars = ScrollBars.Vertical;
            textBoxGuide_AMA.Size = new Size(528, 290);
            textBoxGuide_AMA.TabIndex = 0;
            textBoxGuide_AMA.Text =
                "КРАТКОЕ РУКОВОДСТВО ПОЛЬЗОВАТЕЛЯ\r\n" +
                "====================================\r\n\r\n" +
                "1. Открытие и сохранение файлов CSV:\r\n" +
                "   • Нажмите «Файл -> Открыть CSV» или кнопку «Открыть» на панели.\r\n" +
                "   • Выберите файл формата CSV с разделителем «;» (например, Contracts.csv).\r\n" +
                "   • Для сохранения изменений нажмите «Файл -> Сохранить CSV» или кнопку «Сохранить».\r\n\r\n" +
                "2. Работа с записями:\r\n" +
                "   • «Добавить» — открывает окно создания нового договора.\r\n" +
                "   • «Изменить» (или двойной клик по строке) — редактирует выбранный договор.\r\n" +
                "   • «Удалить» — удаляет выбранную строку из таблицы.\r\n\r\n" +
                "3. Поиск, фильтрация и сортировка:\r\n" +
                "   • Введите текст в поле поиска и нажмите «Найти» — поиск выполняется по всем столбцам.\r\n" +
                "   • Выберите вид договора в списке «Фильтр» для отображения нужной категории.\r\n" +
                "   • Выберите критерий в списке «Сортировка» для упорядочивания таблицы.\r\n" +
                "   • Кнопка «Сброс» возвращает отображение всех записей.\r\n\r\n" +
                "4. Статистика и график:\r\n" +
                "   • В нижней части окна отображается статистика по отфильтрованным договорам.\r\n" +
                "   • Нажмите «График» (или «Анализ -> Построить график»), чтобы открыть диаграмму сумм по видам договоров.";

            // buttonCloseGuide_AMA
            buttonCloseGuide_AMA.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonCloseGuide_AMA.Location = new Point(444, 318);
            buttonCloseGuide_AMA.Name = "buttonCloseGuide_AMA";
            buttonCloseGuide_AMA.Size = new Size(100, 32);
            buttonCloseGuide_AMA.TabIndex = 1;
            buttonCloseGuide_AMA.Text = "Закрыть";
            buttonCloseGuide_AMA.UseVisualStyleBackColor = true;
            buttonCloseGuide_AMA.Click += buttonCloseGuide_AMA_Click;

            // FormGuide_AMA
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(560, 366);
            Controls.Add(buttonCloseGuide_AMA);
            Controls.Add(textBoxGuide_AMA);
            MinimumSize = new Size(460, 300);
            Name = "FormGuide_AMA";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Руководство пользователя | Авраменко М. А.";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
