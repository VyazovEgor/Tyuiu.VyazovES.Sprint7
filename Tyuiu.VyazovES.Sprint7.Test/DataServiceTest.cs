using Tyuiu.VyazovES.Sprint7.Lib;
namespace Tyuiu.VyazovES.Sprint7.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        DataService ds = new DataService();

        [TestMethod]
        public void FindMaxInColumn_ValidDataWithNumbers_ReturnsMaximumValue()
        {
            // Arrange
            string[,] data = new string[,]
            {
            { "Название", "Сумма" },
            { "Договор 1", "100000" },
            { "Договор 2", "250000" },
            { "Договор 3", "150000" }
            };
            int columnIndex = 1; // Колонка с суммами

            // Act
            double result = ds.FindMaxInColumn(data, columnIndex);

            // Assert
            Assert.AreEqual(250000, result);
        }

        [TestMethod]
        public void FindMaxInColumn_EmptyDataArray_ReturnsZero()
        {
            // Arrange
            string[,] data = new string[0, 0];
            int columnIndex = 1;

            // Act
            double result = ds.FindMaxInColumn(data, columnIndex);

            // Assert
            Assert.AreEqual(0, result);
        }

        [TestMethod]
        public void FindMinInColumn_ValidDataWithNumbers_ReturnsMinimumValue()
        {
            // Arrange
            string[,] data = new string[,]
            {
            { "ФИО", "Оклад" },
            { "Иванов И.И.", "85000" },
            { "Петров П.П.", "95000" },
            { "Сидоров С.С.", "75000" }
            };
            int columnIndex = 1; // Колонка с окладами

            // Act
            double result = ds.FindMinInColumn(data, columnIndex);

            // Assert
            Assert.AreEqual(75000, result);
        }

        [TestMethod]
        public void FindMinInColumn_NullData_ReturnsZero()
        {
            // Arrange
            string[,] data = null;
            int columnIndex = 1;

            // Act
            double result = ds.FindMinInColumn(data, columnIndex);

            // Assert
            Assert.AreEqual(0, result);
        }
    }
}
