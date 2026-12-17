using System;
using System.Text;

namespace SportsCompetitions
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            const int Capacity = 100;
            double[] results = new double[Capacity];
            int count = 0;

            bool running = true;

            while (running)
            {
                ShowMenu();
                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        ShowAbout();
                        Pause();
                        break;

                    case "2":
                        RunTabulation();
                        Pause();
                        break;

                    case "3":
                        RunTwoWayTable();
                        Pause();
                        break;

                    case "4":
                        double newVal = ReadDouble("Введіть результат учасника (бали, 0.1 - 1000): ", 0.1, 1000.0);
                        AddValue(results, ref count, newVal, Capacity);
                        Console.WriteLine($"Поточна кількість записів у сховищі: {count}");
                        Pause();
                        break;

                    case "5":
                        PrintValuesTable(results, count);
                        Pause();
                        break;

                    case "6":
                        if (count == 0)
                        {
                            Console.WriteLine("Масив порожній: нічого видаляти.");
                        }
                        else
                        {
                            PrintValuesTable(results, count);
                            int numberToDelete = ReadInt($"\nВведіть порядковий номер для видалення (1 - {count}): ", 1, count);
                            RemoveAt(results, ref count, numberToDelete - 1);
                            Console.WriteLine($"Залишилося записів у сховищі: {count}");
                        }
                        Pause();
                        break;

                    case "7":
                        if (count == 0)
                        {
                            Console.WriteLine("Масив порожній: неможливо обчислити максимум.");
                        }
                        else
                        {
                            FindMaxResult(results, count, out double maxResult, out int maxNumber);
                            Console.WriteLine("=== Статистика результатів ===");
                            Console.WriteLine($"Найбільший результат: {maxResult:F2} балів");
                            Console.WriteLine($"Порядковий номер у списку: {maxNumber}");
                        }
                        Pause();
                        break;

                    case "8":
                        RunValueVsReferenceDemo();
                        Pause();
                        break;

                    case "0":
                        running = false;
                        Console.WriteLine("Роботу завершено. До побачення!");
                        break;

                    default:
                        Console.WriteLine("Помилка: немає такого пункту меню. Спробуйте ще раз.");
                        Pause();
                        break;
                }
            }
        }

        static void ShowMenu()
        {
            Console.WriteLine("=== Спортивні змагання ===");
            Console.WriteLine("1 - Довідка про застосунок");
            Console.WriteLine("2 - Табулювання функції (очки за дистанцію)");
            Console.WriteLine("3 - Таблиця з двома входами (медальний залік команд)");
            Console.WriteLine("4 - Додати результат учасника до масиву");
            Console.WriteLine("5 - Показати таблицю збережених результатів");
            Console.WriteLine("6 - Видалити результат за номером");
            Console.WriteLine("7 - Показати статистику (найбільший результат)");
            Console.WriteLine("8 - Дослід: передавання int без ref та масиву");
            Console.WriteLine("0 - Вихід");
            Console.Write("Ваш вибір: ");
        }

        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу для повернення в меню...");
            Console.ReadKey(true);
            Console.Clear();
        }

        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (!double.TryParse(input, out double value))
                {
                    Console.WriteLine("Помилка: введено не число. Спробуйте ще раз.");
                    continue;
                }

                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: число має бути в межах від {min} до {max}. Спробуйте ще раз.");
                    continue;
                }

                return value;
            }
        }

        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (!int.TryParse(input, out int value))
                {
                    Console.WriteLine("Помилка: введено не ціле число. Спробуйте ще раз.");
                    continue;
                }

                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: число має бути в межах від {min} до {max}. Спробуйте ще раз.");
                    continue;
                }

                return value;
            }
        }

        static void ShowAbout()
        {
            Console.WriteLine("=== Довідка ===");
            Console.WriteLine("Тема проєкту: 31. Спортивні змагання");
            Console.WriteLine("Сутності: Користувач, Результат учасника, Дисципліна (довідник)");
            Console.WriteLine("Головна сутність: Результат учасника (Полів: 8)");
            Console.WriteLine("\nПерелік полів запису:");
            Console.WriteLine("1. int стартовий номер");
            Console.WriteLine("2. string прізвище");
            Console.WriteLine("3. string команда");
            Console.WriteLine("4. int код — дисципліна (з довідника)");
            Console.WriteLine("5. string час або результат");
            Console.WriteLine("6. string місце");
            Console.WriteLine("7. DateTime дата");
            Console.WriteLine("8. bool чи дискваліфікований");
            Console.WriteLine("\nПідсумкова величина: медальний залік по командах.");
        }

        static double CalculatePoints(double distance)
        {
            return distance * 12.5 + Math.Sqrt(distance) * 10.0;
        }

        static void PrintTabulationTable(double from, double to, double step)
        {
            Console.WriteLine($"\n{"Дистанція (км)",-18} {"Рейтингові очки",18}");
            Console.WriteLine(new string('-', 37));

            for (double distance = from; distance <= to + 1e-9; distance += step)
            {
                double points = CalculatePoints(distance);
                Console.WriteLine($"{distance,18:F2} {points,18:F2}");
            }
        }

        static void RunTabulation()
        {
            Console.WriteLine("=== Табулювання: нарахування рейтингових очок за дистанцію ===");
            Console.WriteLine("Формула: Очки = Дистанція * 12.5 + Sqrt(Дистанція) * 10\n");

            double from = ReadDouble("Введіть початкову дистанцію (0.5 - 50 км): ", 0.5, 50.0);
            double to = ReadDouble($"Введіть кінцеву дистанцію ({from} - 100 км): ", from, 100.0);
            double step = ReadDouble("Введіть крок дистанції (0.1 - 10 км): ", 0.1, 10.0);

            PrintTabulationTable(from, to, step);
        }

        static int CalculateCellScore(int row, int col)
        {
            return (row * 3 + col * 2) % 10 + 1;
        }

        static void PrintTwoWayTable(int rows, int cols)
        {
            int[] colSums = new int[cols];
            int totalSum = 0;

            Console.Write($"\n{"Команда \\ Дисц.",-18}");
            for (int col = 1; col <= cols; col++)
            {
                Console.Write($"{"Дисц. " + col,10}");
            }
            Console.WriteLine($"{"Разом",12}");

            Console.WriteLine(new string('-', 18 + cols * 10 + 12));

            for (int row = 1; row <= rows; row++)
            {
                Console.Write($"{"Команда " + row,-18}");
                int rowSum = 0;

                for (int col = 1; col <= cols; col++)
                {
                    int score = CalculateCellScore(row, col);
                    rowSum += score;
                    colSums[col - 1] += score;
                    Console.Write($"{score,10}");
                }

                totalSum += rowSum;
                Console.WriteLine($"{rowSum,12}");
            }

            Console.WriteLine(new string('-', 18 + cols * 10 + 12));

            Console.Write($"{"Підсумок",-18}");
            for (int col = 0; col < cols; col++)
            {
                Console.Write($"{colSums[col],10}");
            }
            Console.WriteLine($"{totalSum,12}");
        }

        static void RunTwoWayTable()
        {
            Console.WriteLine("=== Таблиця очок: Команди x Дисципліни ===");

            int rows = ReadInt("Введіть кількість команд (1 - 20): ", 1, 20);
            int cols = ReadInt("Введіть кількість дисциплін (1 - 15): ", 1, 15);

            PrintTwoWayTable(rows, cols);
        }

        static void AddValue(double[] values, ref int count, double newValue, int capacity)
        {
            if (count >= capacity)
            {
                Console.WriteLine("Помилка: сховище заповнене (досягнуто ліміт 100 записів).");
                return;
            }

            values[count] = newValue;
            count++;
            Console.WriteLine("Значення успішно додано до масиву.");
        }

        static void RemoveAt(double[] values, ref int count, int index)
        {
            if (index < 0 || index >= count)
            {
                Console.WriteLine("Помилка: некоректний номер елемента для видалення.");
                return;
            }

            for (int i = index; i < count - 1; i++)
            {
                values[i] = values[i + 1];
            }

            values[count - 1] = 0;
            count--;
            Console.WriteLine($"Запис №{index + 1} успішно видалено.");
        }

        static void PrintValuesTable(double[] values, int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Масив результатів порожній. Спочатку додайте значення.");
                return;
            }

            Console.WriteLine("=== Збережені результати учасників ===");
            Console.WriteLine($"{"№",5} {"Результат (бали)",20}");
            Console.WriteLine(new string('-', 26));

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"{i + 1,5} {values[i],20:F2}");
            }
        }

        static void FindMaxResult(double[] values, int count, out double maxValue, out int maxNumber)
        {
            if (count <= 0)
            {
                maxValue = 0;
                maxNumber = 0;
                return;
            }

            maxValue = values[0];
            maxNumber = 1;

            for (int i = 1; i < count; i++)
            {
                if (values[i] > maxValue)
                {
                    maxValue = values[i];
                    maxNumber = i + 1;
                }
            }
        }

        static void TryModifyIntWithoutRef(int score)
        {
            score += 50;
        }

        static void ModifyArrayElement(int[] scores)
        {
            scores[0] += 50;
        }

        static void RunValueVsReferenceDemo()
        {
            Console.WriteLine("=== Дослід: значимий тип (int) проти посилального (int[]) ===");

            int singleScore = 100;
            Console.WriteLine($"1) Значення int до виклику методу: {singleScore}");
            TryModifyIntWithoutRef(singleScore);
            Console.WriteLine($"   Значення int після виклику TryModifyIntWithoutRef: {singleScore} (не змінилося)\n");

            int[] teamScores = { 100, 120, 140 };
            Console.WriteLine($"2) Елемент масиву teamScores[0] до виклику методу: {teamScores[0]}");
            ModifyArrayElement(teamScores);
            Console.WriteLine($"   Елемент масиву teamScores[0] після виклику ModifyArrayElement: {teamScores[0]} (змінився)");
        }
    }
}
