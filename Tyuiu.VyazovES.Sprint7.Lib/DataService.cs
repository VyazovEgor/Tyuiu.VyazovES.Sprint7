using System.Data;
using System.Drawing;
using System.Text;

namespace Tyuiu.VyazovES.Sprint7.Lib
{
    public class DataService
    {

        public string[,] LoadFile(string path)
        {
            try
            {
                // Пробуем разные кодировки по порядку
                Encoding[] encodingsToTry = new Encoding[]
                {
                    Encoding.UTF8      // UTF-8
                };

                string[] lines = null;

                // Пробуем прочитать файл в разных кодировках
                foreach (Encoding encoding in encodingsToTry)
                {
                    try
                    {
                        lines = File.ReadAllLines(path, encoding);

                        // Проверяем, есть ли русские буквы в первых строках

                    }
                    catch
                    {
                        continue;
                    }
                }

                if (lines == null || lines.Length == 0)
                {
                    lines = File.ReadAllLines(path, Encoding.Default);
                }

                // Убираем пустые строки
                lines = lines.Where(line => !string.IsNullOrWhiteSpace(line)).ToArray();

                if (lines.Length == 0)
                {
                    return new string[0, 0];
                }

                // Определяем количество строк и столбцов
                int rows = lines.Length;

                // Используем разные разделители для CSV
                char[] separators = new char[] { ';', ',', '\t', '|' };

                // Определяем разделитель по первой строке
                char separator = ';';
                int maxColumns = 0;

                foreach (char sep in separators)
                {
                    int columns = lines[0].Split(sep).Length;
                    if (columns > 1 && columns > maxColumns)
                    {
                        maxColumns = columns;
                        separator = sep;
                    }
                }

                string[] firstLineValues = lines[0].Split(separator);
                int cols = firstLineValues.Length;

                // Создаем массив строк
                string[,] data = new string[rows, cols];

                // Заполняем массив
                for (int i = 0; i < rows; i++)
                {
                    string[] values = lines[i].Split(separator);

                    for (int j = 0; j < cols; j++)
                    {
                        if (j < values.Length)
                        {
                            data[i, j] = values[j].Trim().Trim('"');
                        }
                        else
                        {
                            data[i, j] = string.Empty;
                        }
                    }
                }

                return data;
            }
            catch (Exception)
            {
                return new string[0, 0];
            }
        }


        public double FindMaxInColumn(string[,] data, int columnIndex)
        {
            if (data == null || data.GetLength(0) == 0 || data.GetLength(1) <= columnIndex)
                return 0;

            double max = double.MinValue;

            // Начинаем с 1, пропускаем заголовок
            for (int i = 1; i < data.GetLength(0); i++)
            {
                if (columnIndex < data.GetLength(1))
                {
                    string cellValue = data[i, columnIndex] ?? string.Empty;

                    // Убираем пробелы и другие символы, мешающие парсингу
                    string cleanedValue = CleanNumberString(cellValue);

                    if (double.TryParse(cleanedValue, out double value))
                    {
                        if (value > max)
                        {
                            max = value;
                        }
                    }
                }
            }

            return max == double.MinValue ? 0 : max;
        }


        public double FindMinInColumn(string[,] data, int columnIndex)
        {
            if (data == null || data.GetLength(0) == 0 || data.GetLength(1) <= columnIndex)
                return 0;

            double min = double.MaxValue;

            // Начинаем с 1, пропускаем заголовок
            for (int i = 1; i < data.GetLength(0); i++)
            {
                if (columnIndex < data.GetLength(1))
                {
                    string cellValue = data[i, columnIndex] ?? string.Empty;

                    // Убираем пробелы и другие символы, мешающие парсингу
                    string cleanedValue = CleanNumberString(cellValue);

                    if (double.TryParse(cleanedValue, out double value))
                    {
                        if (value < min)
                        {
                            min = value;
                        }
                    }
                }
            }

            return min == double.MaxValue ? 0 : min;
        }


        // Вспомогательная функция для очистки числовой строки
        public string CleanNumberString(string numberString)
        {
            if (string.IsNullOrEmpty(numberString))
                return "0";

            // Убираем пробелы, символы валют, скобки и т.д.
            string cleaned = numberString.Trim();

            // Убираем пробелы в качестве разделителей тысяч
            cleaned = cleaned.Replace(" ", "");
            cleaned = cleaned.Replace(" ", ""); // неразрывный пробел
            cleaned = cleaned.Replace(",", "."); // заменяем запятую на точку для double.Parse

            // Убираем символы валют и другие нецифровые символы (кроме точки и минуса)
            StringBuilder result = new StringBuilder();
            bool hasDecimalPoint = false;

            foreach (char c in cleaned)
            {
                if (char.IsDigit(c))
                {
                    result.Append(c);
                }
                else if (c == '.' || c == ',')
                {
                    if (!hasDecimalPoint)
                    {
                        result.Append('.');
                        hasDecimalPoint = true;
                    }
                }
                else if (c == '-' && result.Length == 0)
                {
                    result.Append(c);
                }
            }

            return result.Length > 0 ? result.ToString() : "0";
        }


        public Color GetColorForColumn(int index)
        {
            // Градиент от синего к красному в зависимости от позиции
            Color[] colors = {
        Color.FromArgb(65, 105, 225),   // RoyalBlue
        Color.FromArgb(30, 144, 255),   // DodgerBlue
        Color.FromArgb(70, 130, 180),   // SteelBlue
        Color.FromArgb(100, 149, 237),  // CornflowerBlue
        Color.FromArgb(0, 191, 255),    // DeepSkyBlue
        Color.FromArgb(135, 206, 250),  // LightSkyBlue
        Color.FromArgb(173, 216, 230),  // LightBlue
        Color.FromArgb(176, 224, 230),  // PowderBlue
    };

            return colors[index % colors.Length];
        }


        // Функция для сокращения ФИО
        public string GetShortName(string fullName)
        {
            if (string.IsNullOrEmpty(fullName))
                return "Неизв.";

            // Разделяем ФИО на части
            string[] nameParts = fullName.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            if (nameParts.Length >= 3)
            {
                // Формат: Иванов И.И.
                return $"{nameParts[0]} {nameParts[1][0]}.{nameParts[2][0]}.";
            }
            else if (nameParts.Length == 2)
            {
                // Формат: Иванов И.
                return $"{nameParts[0]} {nameParts[1][0]}.";
            }
            else if (nameParts.Length == 1)
            {
                // Если только фамилия
                return nameParts[0].Length > 10 ? nameParts[0].Substring(0, 8) + "..." : nameParts[0];
            }

            return fullName.Length > 10 ? fullName.Substring(0, 8) + "..." : fullName;
        }

        // Функция для получения цвета в зависимости от оклада
        public Color GetSalaryColor(double salary)
        {
            // Градиент от красного к зеленому в зависимости от оклада
            if (salary >= 130000)
                return Color.DarkGreen;      // Высокие оклады
            else if (salary >= 110000)
                return Color.MediumSeaGreen; // Средние оклады
            else if (salary >= 90000)
                return Color.SeaGreen;       // Ниже среднего
            else if (salary >= 80000)
                return Color.DarkOrange;     // Низкие оклады
            else
                return Color.IndianRed;      // Очень низкие оклады
        }

    }
}
