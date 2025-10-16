using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
namespace tumakov
{

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("===Упражнение 1,4===");
            string fileName = Console.ReadLine();
            if (File.Exists($"{Directory.GetCurrentDirectory()}\\..\\..\\{fileName}.txt"))
            {
                // Чтение содержимого файла и преобразование в массив символов
                string fileContent = File.ReadAllText($"{Directory.GetCurrentDirectory()}\\..\\..\\{fileName}.txt");
                List<char> charList = new List<char>(fileContent.ToCharArray());

                // Вызов метода для подсчета гласных и согласных
                CountLetters(charList, out int vowels, out int consonants);

                // Вывод результатов
                Console.WriteLine($"Гласные буквы: {vowels}");
                Console.WriteLine($"Согласные буквы: {consonants}");
            }
            else
            {
                Console.WriteLine("Такого файла не существует в данной директории!");
            }



            Console.WriteLine("===Упражнение 2===");
            int[,] matrix1 = InputMatrix();

            int[,] matrix2 = InputMatrix();

            if (matrix1.GetLength(1) != matrix2.GetLength(0))
            {
                Console.WriteLine("Ошибка, матрицы должны быть одинаковы по размеру!");
            }
            else
            {
                int[,] resMatrix = MultiplyMatrix(matrix1, matrix2);
                for (int i = 0; i < resMatrix.GetLength(0); i++)
                {
                    for (int j = 0; j < resMatrix.GetLength(1); j++)
                    {
                        Console.Write(resMatrix[i, j] + " ");
                    }
                    Console.WriteLine();
                }
            }

            Dictionary<string, double[]> temperatureDict = new Dictionary<string, double[]>();

            string[] monthNames = {"Январь", "Февраль", "Март", "Апрель", "Май", "Июнь",
                              "Июль", "Август", "Сентябрь", "Октябрь", "Ноябрь", "Декабрь"};

            Random random = new Random();

            foreach (string month in monthNames)
            {
                double[] monthTemperatures = new double[30];

                for (int day = 0; day < 30; day++)
                {
                    monthTemperatures[day] = Math.Round(random.NextDouble() * 60 - 30, 1);
                }

                temperatureDict[month] = monthTemperatures;
            }

            Dictionary<string, double> averageTemperatures = CalculateAverageTemperatures(temperatureDict);

            Console.WriteLine("Средние температуры по месяцам:");
            foreach (var month in averageTemperatures)
            {
                Console.WriteLine($"{month.Key}: {month.Value:F2}°C");
            }

            Console.WriteLine("\nОтсортированные средние температуры по возрастанию:");
            var sortedTemperatures = averageTemperatures.OrderBy(x => x.Value);

            foreach (var month in sortedTemperatures)
            {
                Console.WriteLine($"{month.Key}: {month.Value:F2}°C");
            }

            Console.WriteLine("\nТолько значения температур (отсортированные по возрастанию):");
            double[] sortedValues = averageTemperatures.Values.OrderBy(x => x).ToArray();
            foreach (double temp in sortedValues)
            {
                Console.WriteLine($"{temp:F2}°C");
            }
        }

        static void CountLetters(List<char> chars, out int vowelCount, out int consonantCount)
        {
            vowelCount = 0;
            consonantCount = 0;
            int z = 0;

            // Массивы гласных букв (русский и английский алфавиты)
            List<char> Vowels = new List<char> { 'а', 'е', 'ё', 'и', 'о', 'у', 'ы', 'э', 'ю', 'я', 'a', 'e', 'i', 'o', 'u', 'y' };

            foreach (char c in chars)
            {
                if (char.IsLetter(c))
                {
                    char lowerChar = char.ToLower(c);

                    foreach (char Char in Vowels)
                    {
                        if (lowerChar == Char)
                        {
                            vowelCount++;
                        }
                    }
                    z ++;
                    
                }
            }
            consonantCount = z;
        }

        static int[,] InputMatrix()
        {
            Console.Write("Введите количество строк: ");
            bool rowsCheck = int.TryParse(Console.ReadLine(), out int rows);

            Console.Write("Введите количество столбцов: ");
            bool colsCheck = int.TryParse(Console.ReadLine(), out int cols);

            int[,] matrix = new int[rows, cols];

            Console.WriteLine("Введите элементы матрицы построчно:");
            for (int i = 0; i < rows; i++)
            {
                Console.Write($"Строка {i + 1}: ");
                string[] elements = Console.ReadLine().Split(' ');

                for (int j = 0; j < cols; j++)
                {
                    matrix[i, j] = int.Parse(elements[j]);
                }
            }

            return matrix;
        }

        static int[,] MultiplyMatrix(int[,] matrix1, int[,] matrix2)
        {
        int rows = matrix1.GetLength(0);
        int cols = matrix1.GetLength(1);

        
        int[,] result = new int[rows, cols];
        
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                int sum = 0;
                for (int k = 0; k < cols; k++)
                {
                    sum += matrix1[i, k] * matrix2[k, j];
                }
                result[i, j] = sum;
            }
        }

        return result;

        }

        static Dictionary<string, double> CalculateAverageTemperatures(Dictionary<string, double[]> temperatureDict)
        {
            Dictionary<string, double> averages = new Dictionary<string, double>();

            foreach (var month in temperatureDict)
            {
                double sum = 0;
                double[] temperatures = month.Value;

                for (int day = 0; day < temperatures.Length; day++)
                {
                    sum += temperatures[day];
                }

                double average = sum / temperatures.Length;
                averages[month.Key] = Math.Round(average, 2);
            }

            return averages;
        }

    }
}