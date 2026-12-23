using System.Data;
using System.Globalization;
using System.Text;

namespace Tyuiu.AvramenkoMA.Sprint7.Project.V15.Lib
{
    public class ContractStats
    {
        public int Count { get; set; }
        public double Sum { get; set; }
        public double Average { get; set; }
        public double Min { get; set; }
        public double Max { get; set; }
    }

    public class DataService
    {
        public static readonly string[] DefaultHeaders =
        {
            "Шифр договора",
            "Организация",
            "Вид договора",
            "Срок выполнения",
            "Сумма",
            "Примечания",
            "Ответственный",
            "Телефон"
        };

        public DataTable CreateEmptyTable()
        {
            DataTable table = new DataTable();
            foreach (string header in DefaultHeaders)
            {
                table.Columns.Add(header, typeof(string));
            }
            return table;
        }

        public DataTable LoadCsv(string path)
        {
            DataTable table = new DataTable();
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            {
                return CreateEmptyTable();
            }

            string[] lines = File.ReadAllLines(path, Encoding.UTF8);
            if (lines.Length == 0)
            {
                return CreateEmptyTable();
            }

            char delimiter = lines[0].Contains(';') ? ';' : ',';
            string[] headers = lines[0].Split(delimiter);
            foreach (string header in headers)
            {
                table.Columns.Add(header.Trim(), typeof(string));
            }

            for (int i = 1; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i]))
                {
                    continue;
                }

                string[] values = lines[i].Split(delimiter);
                DataRow row = table.NewRow();
                for (int c = 0; c < table.Columns.Count; c++)
                {
                    row[c] = c < values.Length ? values[c].Trim() : string.Empty;
                }
                table.Rows.Add(row);
            }

            return table;
        }

        public void SaveCsv(DataTable table, string path)
        {
            if (table == null || table.Columns.Count == 0 || string.IsNullOrWhiteSpace(path))
            {
                return;
            }

            StringBuilder sb = new StringBuilder();

            for (int c = 0; c < table.Columns.Count; c++)
            {
                sb.Append(table.Columns[c].ColumnName);
                if (c < table.Columns.Count - 1)
                {
                    sb.Append(';');
                }
            }
            sb.AppendLine();

            foreach (DataRow row in table.Rows)
            {
                for (int c = 0; c < table.Columns.Count; c++)
                {
                    string value = Convert.ToString(row[c]) ?? string.Empty;
                    value = value.Replace(';', ',').Replace("\r", " ").Replace("\n", " ");
                    sb.Append(value);
                    if (c < table.Columns.Count - 1)
                    {
                        sb.Append(';');
                    }
                }
                sb.AppendLine();
            }

            File.WriteAllText(path, sb.ToString(), new UTF8Encoding(true));
        }

        public DataTable Search(DataTable table, string query)
        {
            DataTable result = table.Clone();
            if (string.IsNullOrWhiteSpace(query))
            {
                foreach (DataRow row in table.Rows)
                {
                    result.ImportRow(row);
                }
                return result;
            }

            string needle = query.Trim().ToLowerInvariant();
            foreach (DataRow row in table.Rows)
            {
                bool found = false;
                for (int c = 0; c < table.Columns.Count; c++)
                {
                    string cell = (Convert.ToString(row[c]) ?? string.Empty).ToLowerInvariant();
                    if (cell.Contains(needle))
                    {
                        found = true;
                        break;
                    }
                }
                if (found)
                {
                    result.ImportRow(row);
                }
            }

            return result;
        }

        public DataTable FilterByType(DataTable table, string contractType)
        {
            DataTable result = table.Clone();
            if (string.IsNullOrWhiteSpace(contractType) || contractType == "Все")
            {
                foreach (DataRow row in table.Rows)
                {
                    result.ImportRow(row);
                }
                return result;
            }

            string typeColumn = "Вид договора";
            if (!table.Columns.Contains(typeColumn))
            {
                return result;
            }

            foreach (DataRow row in table.Rows)
            {
                string value = Convert.ToString(row[typeColumn]) ?? string.Empty;
                if (string.Equals(value.Trim(), contractType.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    result.ImportRow(row);
                }
            }

            return result;
        }

        public DataTable SortTable(DataTable table, string columnName, bool ascending)
        {
            DataTable result = table.Clone();
            if (!table.Columns.Contains(columnName))
            {
                foreach (DataRow row in table.Rows)
                {
                    result.ImportRow(row);
                }
                return result;
            }

            List<DataRow> rows = new List<DataRow>();
            foreach (DataRow row in table.Rows)
            {
                rows.Add(row);
            }

            bool isSumColumn = columnName == "Сумма";
            rows.Sort((a, b) =>
            {
                int cmp;
                if (isSumColumn)
                {
                    double va = ParseDouble(Convert.ToString(a[columnName]));
                    double vb = ParseDouble(Convert.ToString(b[columnName]));
                    cmp = va.CompareTo(vb);
                }
                else
                {
                    string sa = Convert.ToString(a[columnName]) ?? string.Empty;
                    string sb = Convert.ToString(b[columnName]) ?? string.Empty;
                    cmp = string.Compare(sa, sb, StringComparison.CurrentCultureIgnoreCase);
                }
                return ascending ? cmp : -cmp;
            });

            foreach (DataRow row in rows)
            {
                result.ImportRow(row);
            }

            return result;
        }

        public ContractStats GetStatistics(DataTable table, string sumColumnName = "Сумма")
        {
            ContractStats stats = new ContractStats();
            if (table == null || table.Rows.Count == 0 || !table.Columns.Contains(sumColumnName))
            {
                return stats;
            }

            double sum = 0;
            double min = double.MaxValue;
            double max = double.MinValue;
            int validCount = 0;

            foreach (DataRow row in table.Rows)
            {
                double value = ParseDouble(Convert.ToString(row[sumColumnName]));
                sum += value;
                if (value < min) min = value;
                if (value > max) max = value;
                validCount++;
            }

            stats.Count = validCount;
            stats.Sum = Math.Round(sum, 2);
            stats.Average = validCount > 0 ? Math.Round(sum / validCount, 2) : 0;
            stats.Min = validCount > 0 ? Math.Round(min, 2) : 0;
            stats.Max = validCount > 0 ? Math.Round(max, 2) : 0;
            return stats;
        }

        public Dictionary<string, double> GetSumByType(DataTable table, string typeColumnName = "Вид договора", string sumColumnName = "Сумма")
        {
            Dictionary<string, double> result = new Dictionary<string, double>(StringComparer.CurrentCultureIgnoreCase);
            if (table == null || !table.Columns.Contains(typeColumnName) || !table.Columns.Contains(sumColumnName))
            {
                return result;
            }

            foreach (DataRow row in table.Rows)
            {
                string type = (Convert.ToString(row[typeColumnName]) ?? "Без вида").Trim();
                if (string.IsNullOrEmpty(type))
                {
                    type = "Без вида";
                }
                double value = ParseDouble(Convert.ToString(row[sumColumnName]));
                if (result.ContainsKey(type))
                {
                    result[type] += value;
                }
                else
                {
                    result[type] = value;
                }
            }

            return result;
        }

        public static double ParseDouble(string? text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return 0;
            }
            string cleaned = text.Trim().Replace(" ", "").Replace('\u00A0'.ToString(), "").Replace(',', '.');
            if (double.TryParse(cleaned, NumberStyles.Any, CultureInfo.InvariantCulture, out double value))
            {
                return value;
            }
            return 0;
        }
    }
}
