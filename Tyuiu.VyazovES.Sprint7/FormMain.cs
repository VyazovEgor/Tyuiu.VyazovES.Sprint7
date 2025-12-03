using System.Data;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Tyuiu.VyazovES.Sprint7.Lib;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace Tyuiu.VyazovES.Sprint7
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        public string openFilePath;
        int rows, cols;
        DataService ds = new DataService();

        private void FormMain_Load(object sender, EventArgs e)
        {

        }

        private void открытьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                // Настройка фильтра для выбора только CSV файлов
                openFileDialogUp.Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";
                openFileDialogUp.FilterIndex = 1; // По умолчанию выбираем CSV файлы
                openFileDialogUp.RestoreDirectory = true;

                // Дополнительно можно установить заголовок окна
                openFileDialogUp.Title = "Выберите CSV файл";

                if (openFileDialogUp.ShowDialog() == DialogResult.OK)
                {
                    openFilePath = openFileDialogUp.FileName;

                    // Дополнительная проверка расширения (на всякий случай)
                    if (!Path.GetExtension(openFilePath).Equals(".csv", StringComparison.OrdinalIgnoreCase))
                    {
                        MessageBox.Show("Выбран файл с неправильным расширением. Пожалуйста, выберите CSV файл.",
                                      "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        openFilePath = string.Empty;
                    }
                }

                string[] lines = File.ReadAllLines(openFilePath, Encoding.UTF8);

                // Убираем пустые строки
                lines = lines.Where(line => !string.IsNullOrWhiteSpace(line)).ToArray();

                // Определяем количество строк и столбцов
                rows = lines.Length;

                // Используем разделитель - точку с запятой
                string[] firstLineValues = lines[0].Split(';');
                cols = firstLineValues.Length;
                string[,] data = new string[rows, cols];
                DataTable dataTable = new DataTable();
                data = ds.LoadFile(openFilePath);
                DisplayDataInGridView(data, dataGridViewData);


            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка: {ex.Message}", "Ошибка",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }





        }


        public void DisplayDataInGridView(string[,] data, DataGridView dataGridView)
        {
            groupBoxData.Text = "Вывод данных: ";
            dataGridView.Rows.Clear();
            dataGridView.Columns.Clear();

            if (data.GetLength(0) == 0 || data.GetLength(1) == 0)
            {
                MessageBox.Show("Нет данных для отображения", "Информация",
                               MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Создаем столбцы, используя первую строку как заголовки
            int rows = data.GetLength(0);
            int cols = data.GetLength(1);

            for (int j = 0; j < cols; j++)
            {
                // Берем заголовок из первой строки данных
                string columnName = (rows > 0 && !string.IsNullOrEmpty(data[0, j]))
                    ? data[0, j]
                    : $"Столбец {j + 1}";

                dataGridView.Columns.Add($"Column{j}", columnName);
            }

            // Настраиваем шрифт заголовков столбцов (жирный)
            dataGridView.ColumnHeadersDefaultCellStyle.Font =
                new Font(dataGridView.Font, FontStyle.Bold);

            // Добавляем строки данных (начиная со второй строки, так как первая - заголовки)
            for (int i = 1; i < rows; i++)
            {
                string[] rowData = new string[cols];
                for (int j = 0; j < cols; j++)
                {
                    rowData[j] = data[i, j];
                }
                dataGridView.Rows.Add(rowData);
            }

            // Настраиваем внешний вид
            dataGridView.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);

            // Дополнительные настройки для улучшения вида
            dataGridView.AlternatingRowsDefaultCellStyle.BackColor = Color.LightGray;
            dataGridView.RowHeadersVisible = false;
            dataGridView.AllowUserToAddRows = false;

            groupBoxData.Text = groupBoxData.Text + " " + Path.GetFileName(openFilePath);
        }




        public void SearchAndDisplayInGridView(string[,] data, DataGridView dataGridView, string searchText)
        {
            if (data.GetLength(0) == 0 || data.GetLength(1) == 0)
            {
                MessageBox.Show("Нет данных для поиска", "Информация",
                               MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (string.IsNullOrWhiteSpace(searchText))
            {
                MessageBox.Show("Введите текст для поиска", "Предупреждение",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            dataGridView.Rows.Clear();
            dataGridView.Columns.Clear();

            int rows = data.GetLength(0);
            int cols = data.GetLength(1);

            // Создаем столбцы, используя первую строку как заголовки
            for (int j = 0; j < cols; j++)
            {
                dataGridView.Columns.Add($"Column{j}", data[0, j]);
            }

            // Настраиваем жирный шрифт для заголовков
            dataGridView.ColumnHeadersDefaultCellStyle.Font =
                new Font(dataGridView.Font, FontStyle.Bold);

            // Счетчик найденных строк
            int foundCount = 0;

            // Проходим по всем строкам данных (начиная со второй, так как первая - заголовки)
            for (int i = 1; i < rows; i++)
            {
                bool rowContainsText = false;

                // Проверяем каждую ячейку в строке
                for (int j = 0; j < cols; j++)
                {
                    string cellValue = data[i, j] ?? string.Empty;

                    // Ищем вхождение без учета регистра
                    if (cellValue.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        rowContainsText = true;
                        break;
                    }
                }

                // Если строка содержит искомый текст, добавляем ее
                if (rowContainsText)
                {
                    string[] rowData = new string[cols];
                    for (int j = 0; j < cols; j++)
                    {
                        rowData[j] = data[i, j];
                    }
                    dataGridView.Rows.Add(rowData);
                    foundCount++;
                }
            }

            // Автоподбор ширины столбцов
            dataGridView.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);

            // Подсвечиваем найденный текст в ячейках
            HighlightSearchText(dataGridView, searchText);

            // Показываем результат поиска
            MessageBox.Show($"Найдено строк: {foundCount}", "Результат поиска",
                           MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Функция для подсветки найденного текста в ячейках
        private void HighlightSearchText(DataGridView dataGridView, string searchText)
        {
            foreach (DataGridViewRow row in dataGridView.Rows)
            {
                foreach (DataGridViewCell cell in row.Cells)
                {
                    if (cell.Value != null)
                    {
                        string cellValue = cell.Value.ToString();
                        int index = cellValue.IndexOf(searchText, StringComparison.OrdinalIgnoreCase);

                        if (index >= 0)
                        {
                            // Подсвечиваем ячейку желтым цветом
                            cell.Style.BackColor = Color.Yellow;
                            cell.Style.SelectionBackColor = Color.Orange;
                        }
                        else
                        {
                            // Возвращаем стандартный цвет
                            cell.Style.BackColor = dataGridView.DefaultCellStyle.BackColor;
                            cell.Style.SelectionBackColor = dataGridView.DefaultCellStyle.SelectionBackColor;
                        }
                    }
                }
            }
        }

        private void buttonSearch_Click(object sender, EventArgs e)
        {
            string[] lines = File.ReadAllLines(openFilePath, Encoding.UTF8);

            // Убираем пустые строки
            lines = lines.Where(line => !string.IsNullOrWhiteSpace(line)).ToArray();

            // Определяем количество строк и столбцов
            rows = lines.Length;

            // Используем разделитель - точку с запятой
            string[] firstLineValues = lines[0].Split(';');
            cols = firstLineValues.Length;
            string[,] data = new string[rows, cols];
            DataTable dataTable = new DataTable();
            data = ds.LoadFile(openFilePath);

            string searchText = textBoxSearch.Text;

            SearchAndDisplayInGridView(data, dataGridViewData, searchText);
        }

        private void buttonMaxMinDogovor_Click(object sender, EventArgs e)
        {
            textBoxMaxMinDogovor.Clear();
            try
            {
                if (Path.GetFileName(openFilePath) == "Договоры.csv")
                {
                    string[] lines = File.ReadAllLines(openFilePath, Encoding.UTF8);

                    // Убираем пустые строки
                    lines = lines.Where(line => !string.IsNullOrWhiteSpace(line)).ToArray();

                    // Определяем количество строк и столбцов
                    rows = lines.Length;

                    // Используем разделитель - точку с запятой
                    string[] firstLineValues = lines[0].Split(';');
                    cols = firstLineValues.Length;
                    string[,] data = new string[rows, cols];
                    DataTable dataTable = new DataTable();
                    data = ds.LoadFile(openFilePath);

                    int columnFind = 4;
                    double result;

                    if (comboBoxMinMaxDogovor.SelectedIndex == 0)
                    {
                        result = ds.FindMaxInColumn(data, columnFind);
                        textBoxMaxMinDogovor.Text = result.ToString() + " руб.";
                    }
                    else if (comboBoxMinMaxDogovor.SelectedIndex == 1)
                    {
                        result = ds.FindMinInColumn(data, columnFind);
                        textBoxMaxMinDogovor.Text = result.ToString() + " руб.";
                    }
                }

                else
                {
                    MessageBox.Show("Файл Договры.csv не загружен!", "Ошибка",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка: {ex.Message}", "Ошибка",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonMaxMinSalary_Click(object sender, EventArgs e)
        {
            textBoxMaxMinSalary.Clear();
            try
            {
                if (Path.GetFileName(openFilePath) == "Сотрудники.csv")
                {
                    string[] lines = File.ReadAllLines(openFilePath, Encoding.UTF8);

                    // Убираем пустые строки
                    lines = lines.Where(line => !string.IsNullOrWhiteSpace(line)).ToArray();

                    // Определяем количество строк и столбцов
                    rows = lines.Length;

                    // Используем разделитель - точку с запятой
                    string[] firstLineValues = lines[0].Split(';');
                    cols = firstLineValues.Length;
                    string[,] data = new string[rows, cols];
                    DataTable dataTable = new DataTable();
                    data = ds.LoadFile(openFilePath);

                    int columnFind = 5;
                    double result;

                    if (comboBoxMinMaxSalary.SelectedIndex == 0)
                    {
                        result = ds.FindMaxInColumn(data, columnFind);
                        textBoxMaxMinSalary.Text = result.ToString() + " руб.";
                    }
                    else if (comboBoxMinMaxSalary.SelectedIndex == 1)
                    {
                        result = ds.FindMinInColumn(data, columnFind);
                        textBoxMaxMinSalary.Text = result.ToString() + " руб.";
                    }
                }

                else
                {
                    MessageBox.Show("Файл Сотрудники.csv не загружен!", "Ошибка",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка: {ex.Message}", "Ошибка",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void суммаДоговоровToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (Path.GetFileName(openFilePath) == "Договоры.csv")
                {

                    // Загружаем данные
                    string[,] data = ds.LoadFile(openFilePath);

                    if (data == null || data.GetLength(0) < 2)
                    {
                        MessageBox.Show("Недостаточно данных", "Ошибка",
                                       MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // Очищаем график
                    chartResult.Series.Clear();
                    chartResult.Titles.Clear();
                    chartResult.ChartAreas.Clear();
                    chartResult.Legends.Clear();

                    // Создаем область графика
                    ChartArea chartArea = new ChartArea();
                    chartArea.Name = "MainArea";

                    // Важные настройки для правильного расположения столбцов
                    chartArea.AxisX.Interval = 1;
                    chartArea.AxisX.IsMarginVisible = true;
                    chartArea.AxisX.LabelStyle.Angle = -45;
                    chartArea.AxisX.Title = "Договоры";
                    chartArea.AxisY.Title = "Сумма договора (руб.)";

                    // Отключаем автоматический выбор интервала
                    chartArea.AxisX.IsStartedFromZero = true;

                    chartResult.ChartAreas.Add(chartArea);

                    // Создаем серию
                    Series series = new Series("Суммы договоров");
                    series.ChartType = SeriesChartType.Column;
                    series.XValueType = ChartValueType.Int32; // Используем числа для позиционирования
                    series.YValueType = ChartValueType.Double;
                    series.IsValueShownAsLabel = false;
                    series.LabelFormat = "N0";
                    series["PointWidth"] = "0.6"; // Ширина столбцов

                    chartResult.Series.Add(series);

                    // Создаем списки для данных
                    List<int> xPositions = new List<int>();      // Позиции на оси X (1, 2, 3, ...)
                    List<double> amounts = new List<double>();   // Суммы (значения по Y)
                    List<string> labels = new List<string>();    // Подписи для оси X
                    List<string> tooltips = new List<string>();  // Подсказки

                    // Собираем данные из массива
                    int rowCount = data.GetLength(0);

                    for (int i = 1; i < rowCount; i++) // Начинаем с 1, пропускаем заголовки
                    {
                        string contractName = data[i, 0] ?? $"Договор {i}";
                        string amountString = data[i, 4] ?? "0";
                        string cleanedAmount = ds.CleanNumberString(amountString);

                        if (double.TryParse(cleanedAmount, out double amount))
                        {
                            // Позиция на оси X: 1, 2, 3, ...
                            xPositions.Add(i);

                            // Сумма договора
                            amounts.Add(amount);

                            // Подпись для оси X (укороченное название)
                            string shortName = contractName;
                            if (contractName.Length > 10)
                            {
                                shortName = contractName.Substring(0, 8) + "...";
                            }
                            labels.Add(shortName);

                            // Подсказка
                            tooltips.Add($"{contractName}\nСумма: {amount:N0} руб.");
                        }
                    }

                    // Привязываем данные
                    series.Points.DataBindXY(xPositions.ToArray(), amounts.ToArray());

                    // Настраиваем подписи на оси X
                    for (int i = 0; i < series.Points.Count; i++)
                    {
                        // Устанавливаем подпись для оси X
                        series.Points[i].AxisLabel = labels[i];

                        // Устанавливаем подсказку
                        series.Points[i].ToolTip = tooltips[i];

                        // Устанавливаем цвет столбца
                        series.Points[i].Color = ds.GetColorForColumn(i);
                    }

                    // Настраиваем ось X для отображения подписей
                    chartResult.ChartAreas[0].AxisX.CustomLabels.Clear();
                    for (int i = 0; i < labels.Count; i++)
                    {
                        // Создаем пользовательские подписи для каждой позиции
                        CustomLabel label = new CustomLabel();
                        label.FromPosition = i + 0.5;  // Центр столбца
                        label.ToPosition = i + 1.5;
                        label.Text = labels[i];
                        label.ForeColor = Color.Black;
                        chartResult.ChartAreas[0].AxisX.CustomLabels.Add(label);
                    }

                    // Добавляем заголовок
                    chartResult.Titles.Add($"Гистограмма сумм договоров ({series.Points.Count} шт.)");
                    chartResult.Titles[0].Font = new Font("Arial", 12, FontStyle.Bold);

                    // Настраиваем оси
                    chartResult.ChartAreas[0].AxisY.LabelStyle.Format = "N0";
                    chartResult.ChartAreas[0].AxisX.MajorGrid.Enabled = false;
                    chartResult.ChartAreas[0].AxisY.MajorGrid.LineColor = Color.LightGray;

                    // Устанавливаем интервал для оси X
                    chartResult.ChartAreas[0].AxisX.Interval = 1;
                    chartResult.ChartAreas[0].AxisX.LabelStyle.Enabled = false; // Отключаем стандартные подписи

                    // Добавляем легенду
                    AddLegend();

                    // Обновляем график
                    chartResult.Refresh();

                    MessageBox.Show($"Построено {series.Points.Count} столбцов", "Успех",
                                   MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Файл Договоры.csv не загружен!", "Ошибка",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка: {ex.Message}", "Ошибка",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        // Функция для добавления легенды
        public void AddLegend()
        {
            Legend legend = new Legend();
            legend.Name = "MainLegend";
            legend.Docking = Docking.Bottom;
            legend.Alignment = StringAlignment.Center;
            legend.LegendStyle = LegendStyle.Table;
            legend.TableStyle = LegendTableStyle.Tall;
            legend.Font = new Font("Arial", 9);
            legend.BorderColor = Color.LightGray;

            chartResult.Legends.Add(legend);
        }

        private void окладыСотрудниковToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (Path.GetFileName(openFilePath) == "Сотрудники.csv")
                {
                    // Загружаем данные
                    string[,] data = ds.LoadFile(openFilePath);

                    // Проверяем, что есть достаточно данных
                    if (data == null || data.GetLength(0) < 2 || data.GetLength(1) < 6)
                    {
                        MessageBox.Show("Недостаточно данных для построения графика\n" +
                                      "Файл должен содержать минимум 6 столбцов (ФИО, оклад и др.)",
                                      "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // Очищаем предыдущие данные графика
                    chartResult.Series.Clear();
                    chartResult.Titles.Clear();
                    chartResult.ChartAreas.Clear();
                    chartResult.Legends.Clear();

                    // Создаем область для графика
                    ChartArea chartArea = new ChartArea();
                    chartArea.Name = "SalaryChartArea";

                    // Настраиваем оси
                    chartArea.AxisX.Title = "Сотрудники";
                    chartArea.AxisY.Title = "Оклад (руб.)";
                    chartArea.AxisX.LabelStyle.Angle = -45;
                    chartArea.AxisX.Interval = 1;
                    chartArea.AxisX.IsMarginVisible = true;
                    chartArea.AxisX.IsStartedFromZero = true;
                    chartArea.AxisX.LabelStyle.TruncatedLabels = true;

                    chartResult.ChartAreas.Add(chartArea);

                    // Создаем серию для гистограммы окладов
                    Series series = new Series("Оклады сотрудников");
                    series.ChartType = SeriesChartType.Column;
                    series.XValueType = ChartValueType.Int32; // Позиции по оси X
                    series.YValueType = ChartValueType.Double; // Оклады по оси Y
                    series.Color = Color.MediumSeaGreen;
                    series.IsValueShownAsLabel = true;
                    series.LabelFormat = "N0";
                    series["PointWidth"] = "0.6";
                    series.BorderWidth = 2;
                    series.BorderColor = Color.DarkGreen;

                    chartResult.Series.Add(series);

                    int rows = data.GetLength(0);
                    int addedPoints = 0;

                    // Создаем списки для данных
                    List<int> xPositions = new List<int>();
                    List<double> salaries = new List<double>();
                    List<string> employeeNames = new List<string>();
                    List<string> fullNames = new List<string>();

                    // Собираем данные из массива (начиная с 1, пропускаем заголовок)
                    for (int i = 1; i < rows; i++)
                    {
                        // Получаем ФИО сотрудника (колонка 0, индекс 0)
                        string employeeFullName = data[i, 0] ?? $"Сотрудник {i}";

                        string salaryString = data[i, 5] ?? "0";

                        // Очищаем строку с окладом
                        string cleanedSalary = ds.CleanNumberString(salaryString);

                        if (double.TryParse(cleanedSalary, out double salary))
                        {
                            // Позиция на оси X
                            xPositions.Add(addedPoints + 1);

                            // Оклад
                            salaries.Add(salary);

                            // Полное ФИО для подсказки
                            fullNames.Add(employeeFullName);

                            // Сокращенное ФИО для оси X
                            string shortName = ds.GetShortName(employeeFullName);
                            employeeNames.Add(shortName);

                            addedPoints++;
                        }
                    }

                    // Привязываем данные с помощью DataBind
                    series.Points.DataBindXY(xPositions.ToArray(), salaries.ToArray());

                    // Настраиваем подписи и внешний вид точек
                    for (int i = 0; i < series.Points.Count; i++)
                    {
                        // Устанавливаем подпись на оси X
                        series.Points[i].AxisLabel = employeeNames[i];

                        // Устанавливаем подсказку
                        series.Points[i].ToolTip = $"{fullNames[i]}\nОклад: {salaries[i]:N0} руб.";

                        // Устанавливаем цвет столбца в зависимости от оклада
                        series.Points[i].Color = ds.GetSalaryColor(salaries[i]);

                        // Добавляем тень для объема
                        series.Points[i].BackSecondaryColor = Color.FromArgb(100, Color.Black);
                        series.Points[i].BackGradientStyle = GradientStyle.TopBottom;
                    }

                    // Создаем пользовательские подписи для оси X
                    chartResult.ChartAreas[0].AxisX.CustomLabels.Clear();
                    for (int i = 0; i < employeeNames.Count; i++)
                    {
                        CustomLabel label = new CustomLabel();
                        label.FromPosition = i + 0.5;
                        label.ToPosition = i + 1.5;
                        label.Text = employeeNames[i];
                        label.ForeColor = Color.DarkSlateGray;
                        chartResult.ChartAreas[0].AxisX.CustomLabels.Add(label);
                    }

                    // Добавляем заголовок графика
                    chartResult.Titles.Clear();
                    chartResult.Titles.Add($"Оклады сотрудников (всего: {series.Points.Count})");
                    chartResult.Titles[0].Font = new Font("Arial", 12, FontStyle.Bold);
                    chartResult.Titles[0].ForeColor = Color.DarkGreen;

                    // Настраиваем внешний вид осей
                    chartResult.ChartAreas[0].AxisY.LabelStyle.Format = "N0";
                    chartResult.ChartAreas[0].AxisY.TitleForeColor = Color.DarkGreen;
                    chartResult.ChartAreas[0].AxisX.TitleForeColor = Color.DarkSlateGray;

                    // Настраиваем сетку
                    chartResult.ChartAreas[0].AxisX.MajorGrid.Enabled = false;
                    chartResult.ChartAreas[0].AxisY.MajorGrid.LineColor = Color.LightGray;
                    chartResult.ChartAreas[0].AxisY.MajorGrid.Enabled = true;

                    // Отключаем стандартные подписи оси X
                    chartResult.ChartAreas[0].AxisX.LabelStyle.Enabled = false;

                    // Добавляем легенду
                    AddSalaryLegend();

                    // Вычисляем статистику
                    //ds.CalculateSalaryStatistics(salaries);

                    // Обновляем отображение
                    chartResult.Refresh();

                    MessageBox.Show($"Построена гистограмма окладов для {series.Points.Count} сотрудников",
                                   "Успешно", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Файл Сотрудники.csv не загружен!", "Ошибка",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка: {ex.Message}", "Ошибка",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void AddSalaryLegend()
        {
            Legend legend = new Legend();
            legend.Name = "SalaryLegend";
            legend.Docking = Docking.Right;
            legend.LegendStyle = LegendStyle.Column;
            legend.Font = new Font("Arial", 9);
            legend.Title = "Диапазон окладов";
            legend.TitleFont = new Font("Arial", 10, FontStyle.Bold);
            legend.TitleForeColor = Color.DarkGreen;
            legend.BorderColor = Color.LightGray;

            // Добавляем элементы легенды
            legend.CustomItems.Add(Color.DarkGreen, "Высокий (?130к)");
            legend.CustomItems.Add(Color.MediumSeaGreen, "Средний (110к-130к)");
            legend.CustomItems.Add(Color.SeaGreen, "Средний- (90к-110к)");
            legend.CustomItems.Add(Color.DarkOrange, "Низкий (80к-90к)");
            legend.CustomItems.Add(Color.IndianRed, "Очень низкий (<80к)");

            chartResult.Legends.Add(legend);
        }

        private void оПрограммеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Программу приготовил Вязов Е.С., студент группы НТм-24-1", "О программе",
                               MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void сохранитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (Path.GetFileName(openFilePath) == "Сотрудники.csv")
                {
                    saveFileDialogUp.FileName = "Сотрудники.csv";
                }
                else if(Path.GetFileName(openFilePath) == "Договоры.csv")
                {
                    saveFileDialogUp.FileName = "Договоры.csv";
                }

                saveFileDialogUp.InitialDirectory = Directory.GetCurrentDirectory();
                saveFileDialogUp.ShowDialog();

                string path = saveFileDialogUp.FileName;

                FileInfo fileInfo = new FileInfo(path);
                bool fileExists = fileInfo.Exists;

                if (fileExists)
                {
                    File.Delete(path);
                }

                rows = dataGridViewData.RowCount;
                int columns = dataGridViewData.ColumnCount;

                string str = "";

                string headers = "";
                for (int j = 0; j < columns; j++)
                {
                    headers += dataGridViewData.Columns[j].HeaderText;
                    if (j != columns - 1)
                        headers += ";";
                }
                File.AppendAllText(path, headers + Environment.NewLine);

                // Затем сохраняем данные
                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < columns; j++)
                    {
                        if (j != columns - 1)
                        {
                            str = str + dataGridViewData.Rows[i].Cells[j].Value + ";";
                        }
                        else
                        {
                            str = str + dataGridViewData.Rows[i].Cells[j].Value;
                        }
                    }
                    File.AppendAllText(path, str + Environment.NewLine);
                    str = "";
                }



            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK);
            }
        }
    }

}
