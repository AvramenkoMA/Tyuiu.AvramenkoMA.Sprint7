using System.Data;
using Tyuiu.AvramenkoMA.Sprint7.Project.V15.Lib;

namespace Tyuiu.AvramenkoMA.Sprint7.Project.V15.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        private DataTable CreateSampleTable()
        {
            DataService ds = new DataService();
            DataTable table = ds.CreateEmptyTable();
            table.Rows.Add("ДГ-001", "ООО Альфа", "Подряд", "2026-05-01", "300000", "Ремонт", "Иванов И.И.", "+7 111");
            table.Rows.Add("ДГ-002", "АО Бета", "Услуги", "2026-03-10", "100000", "Поддержка", "Петров П.П.", "+7 222");
            table.Rows.Add("ДГ-003", "ООО Гамма", "Подряд", "2026-07-15", "200000", "Монтаж", "Сидоров С.С.", "+7 333");
            return table;
        }

        [TestMethod]
        public void ValidSaveAndLoadCsv()
        {
            DataService ds = new DataService();
            DataTable original = CreateSampleTable();
            string path = Path.Combine(Path.GetTempPath(), "Contracts_Test_AMA.csv");

            ds.SaveCsv(original, path);
            Assert.IsTrue(File.Exists(path));

            DataTable loaded = ds.LoadCsv(path);
            Assert.AreEqual(3, loaded.Rows.Count);
            Assert.AreEqual("ДГ-002", loaded.Rows[1]["Шифр договора"]);
            Assert.AreEqual("100000", loaded.Rows[1]["Сумма"]);

            File.Delete(path);
        }

        [TestMethod]
        public void ValidSearch()
        {
            DataService ds = new DataService();
            DataTable table = CreateSampleTable();

            DataTable found = ds.Search(table, "бета");
            Assert.AreEqual(1, found.Rows.Count);
            Assert.AreEqual("ДГ-002", found.Rows[0]["Шифр договора"]);
        }

        [TestMethod]
        public void ValidFilterByType()
        {
            DataService ds = new DataService();
            DataTable table = CreateSampleTable();

            DataTable filtered = ds.FilterByType(table, "Подряд");
            Assert.AreEqual(2, filtered.Rows.Count);

            DataTable all = ds.FilterByType(table, "Все");
            Assert.AreEqual(3, all.Rows.Count);
        }

        [TestMethod]
        public void ValidSortBySum()
        {
            DataService ds = new DataService();
            DataTable table = CreateSampleTable();

            DataTable asc = ds.SortTable(table, "Сумма", true);
            Assert.AreEqual("100000", asc.Rows[0]["Сумма"]);
            Assert.AreEqual("300000", asc.Rows[2]["Сумма"]);

            DataTable desc = ds.SortTable(table, "Сумма", false);
            Assert.AreEqual("300000", desc.Rows[0]["Сумма"]);
            Assert.AreEqual("100000", desc.Rows[2]["Сумма"]);
        }

        [TestMethod]
        public void ValidGetStatistics()
        {
            DataService ds = new DataService();
            DataTable table = CreateSampleTable();

            ContractStats stats = ds.GetStatistics(table);
            Assert.AreEqual(3, stats.Count);
            Assert.AreEqual(600000, stats.Sum);
            Assert.AreEqual(200000, stats.Average);
            Assert.AreEqual(100000, stats.Min);
            Assert.AreEqual(300000, stats.Max);
        }

        [TestMethod]
        public void ValidGetSumByType()
        {
            DataService ds = new DataService();
            DataTable table = CreateSampleTable();

            Dictionary<string, double> grouped = ds.GetSumByType(table);
            Assert.AreEqual(2, grouped.Count);
            Assert.AreEqual(500000, grouped["Подряд"]);
            Assert.AreEqual(100000, grouped["Услуги"]);
        }
    }
}
