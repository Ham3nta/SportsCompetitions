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

            bool running = true;

            while (running)
            {
                Console.WriteLine("=== Спортивні змагання ===");
                Console.WriteLine("1 - Довідка про застосунок");
                Console.WriteLine("2 - Табулювання функції (очки за дистанцію)");
                Console.WriteLine("3 - Таблиця з двома входами (медальний залік команд)");
                Console.WriteLine("0 - Вихід");
                Console.Write("Ваш вибір: ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        ShowAbout();
                        Pause();
                        break;

                    case "2":
                        ShowTabulationTable();
                        Pause();
                        break;

                    case "3":
                        ShowTwoWayTable();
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

        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу для повернення в меню...");
            Console.ReadKey(true);
            Console.Clear();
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

        static void ShowTabulationTable()
        {
            Console.WriteLine("=== Табулювання: нарахування рейтингових очок за дистанцію ===");
            Console.WriteLine("Формула: Очки = Дистанція * 12.5 + Sqrt(Дистанція) * 10\n");

            double from = 1.0;
            double to = 5.5;
            double step = 0.5;

            Console.WriteLine($"{"Дистанція (км)",-18} {"Рейтингові очки",18}");
            Console.WriteLine(new string('-', 37));

            for (double distance = from; distance <= to + 1e-9; distance += step)
            {
                double points = distance * 12.5 + Math.Sqrt(distance) * 10.0;
                Console.WriteLine($"{distance,18:F2} {points,18:F2}");
            }
        }

        static void ShowTwoWayTable()
        {
            Console.WriteLine("=== Таблиця очок: Команди x Дисципліни ===");

            Console.Write("Введіть кількість команд (рядків): ");
            if (!int.TryParse(Console.ReadLine(), out int rows) || rows <= 0)
            {
                Console.WriteLine("Помилка: кількість рядків має бути додатним цілим числом.");
                return;
            }

            Console.Write("Введіть кількість дисциплін (стовпців): ");
            if (!int.TryParse(Console.ReadLine(), out int cols) || cols <= 0)
            {
                Console.WriteLine("Помилка: кількість стовпців має бути додатним цілим числом.");
                return;
            }

            Console.WriteLine();

            int[] colSums = new int[cols];
            int totalSum = 0;

            Console.Write($"{"Команда \\ Дисц.",-18}");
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
                    int score = (row * 3 + col * 2) % 10 + 1;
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
    }
}
