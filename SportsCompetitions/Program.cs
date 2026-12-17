using System;
using System.Globalization;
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

            int[] ids = new int[Capacity];
            int[] startNumbers = new int[Capacity];
            string[] lastNames = new string[Capacity];
            string[] teams = new string[Capacity];
            int[] disciplineCodes = new int[Capacity];
            string[] resultsText = new string[Capacity];
            string[] places = new string[Capacity];
            DateTime[] dates = new DateTime[Capacity];
            bool[] disqualified = new bool[Capacity];

            int count = 0;
            int nextId = 1;

            bool running = true;

            while (running)
            {
                ShowMenu();
                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        PrintAllResults(
                            ids, startNumbers, lastNames, teams, disciplineCodes,
                            resultsText, places, dates, disqualified, count);
                        Pause();
                        break;

                    case "2":
                        AddParticipantResult(
                            ids, startNumbers, lastNames, teams, disciplineCodes,
                            resultsText, places, dates, disqualified,
                            ref count, ref nextId, Capacity);
                        Pause();
                        break;

                    case "3":
                        SearchResultsMenu(
                            ids, startNumbers, lastNames, teams, disciplineCodes,
                            resultsText, places, dates, disqualified, count);
                        Pause();
                        break;

                    case "4":
                        EditParticipantResult(
                            ids, startNumbers, lastNames, teams, disciplineCodes,
                            resultsText, places, dates, disqualified, count);
                        Pause();
                        break;

                    case "5":
                        DeleteParticipantResult(
                            ids, startNumbers, lastNames, teams, disciplineCodes,
                            resultsText, places, dates, disqualified, ref count);
                        Pause();
                        break;

                    case "6":
                        ShowSummary(ids, startNumbers, places, disqualified, count);
                        Pause();
                        break;

                    case "7":
                        SeedSampleResults(
                            ids, startNumbers, lastNames, teams, disciplineCodes,
                            resultsText, places, dates, disqualified,
                            ref count, ref nextId, Capacity);
                        Pause();
                        break;

                    case "8":
                        ShowAbout();
                        Pause();
                        break;

                    case "9":
                        RunTabulation();
                        Pause();
                        break;

                    case "10":
                        RunTwoWayTable();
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
            Console.WriteLine("1  - Показати всі записи");
            Console.WriteLine("2  - Додати запис (результат учасника)");
            Console.WriteLine("3  - Знайти за умовою (текст або діапазон)");
            Console.WriteLine("4  - Змінити запис за номером");
            Console.WriteLine("5  - Видалити запис за номером");
            Console.WriteLine("6  - Підсумки (статистика за один прохід)");
            Console.WriteLine("7  - Заповнити сховище тестовими даними (6 записів)");
            Console.WriteLine("8  - Довідка про застосунок");
            Console.WriteLine("9  - Табулювання функції (очки за дистанцію)");
            Console.WriteLine("10 - Таблиця з двома входами (медальний залік команд)");
            Console.WriteLine("0  - Вихід");
            Console.Write("Ваш вибір: ");
        }

        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу для повернення в меню...");
            Console.ReadKey(true);
            Console.Clear();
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

        static string ReadNonEmptyText(string prompt, int maxLength)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Помилка: рядок не може бути порожнім. Спробуйте ще раз.");
                    continue;
                }

                string trimmed = input.Trim();
                if (trimmed.Length > maxLength)
                {
                    Console.WriteLine($"Помилка: максимальна довжина — {maxLength} символів. Спробуйте ще раз.");
                    continue;
                }

                return trimmed;
            }
        }

        static DateTime ReadDate(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (DateTime.TryParseExact(input, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
                {
                    return date;
                }

                Console.WriteLine("Помилка: введіть коректну дату у форматі дд.мм.рррр (наприклад, 15.05.2026).");
            }
        }

        static bool ReadYesNo(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(input))
                {
                    string normalized = input.Trim().ToLower();
                    if (normalized == "так" || normalized == "т" || normalized == "yes" || normalized == "y")
                    {
                        return true;
                    }
                    if (normalized == "ні" || normalized == "н" || normalized == "no" || normalized == "n")
                    {
                        return false;
                    }
                }

                Console.WriteLine("Помилка: введіть «так» або «ні».");
            }
        }

        static int FindIndexById(int[] ids, int count, int id)
        {
            for (int i = 0; i < count; i++)
            {
                if (ids[i] == id)
                {
                    return i;
                }
            }
            return -1;
        }

        static void PrintTableHeader()
        {
            Console.WriteLine(
                $"{"№",4} {"Старт",6} {"Прізвище",-16} {"Команда",-16} {"Дисц.",6} {"Результат",-14} {"Місце",-7} {"Дата",-12} {"Дискв.",7}");
            Console.WriteLine(new string('-', 95));
        }

        static void PrintTableRow(
            int id, int startNumber, string lastName, string team, int disciplineCode,
            string resultText, string place, DateTime date, bool isDisqualified)
        {
            string dsqMark = isDisqualified ? "так" : "ні";
            Console.WriteLine(
                $"{id,4} {startNumber,6} {lastName,-16} {team,-16} {disciplineCode,6} {resultText,-14} {place,-7} {date:dd.MM.yyyy} {dsqMark,7}");
        }

        static void SearchResultsMenu(
            int[] ids,
            int[] startNumbers,
            string[] lastNames,
            string[] teams,
            int[] disciplineCodes,
            string[] resultsText,
            string[] places,
            DateTime[] dates,
            bool[] disqualified,
            int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє. Нічого шукати.");
                return;
            }

            Console.WriteLine("=== Пошук записів ===");
            Console.WriteLine("1 - За частиною тексту (прізвище або команда)");
            Console.WriteLine("2 - За числовим діапазоном стартового номера");
            Console.Write("Оберіть режим пошуку: ");
            string mode = Console.ReadLine();
            Console.WriteLine();

            if (mode == "1")
            {
                string query = ReadNonEmptyText("Введіть частину прізвища або команди: ", 25);
                SearchByText(
                    ids, startNumbers, lastNames, teams, disciplineCodes,
                    resultsText, places, dates, disqualified, count, query);
            }
            else if (mode == "2")
            {
                int from = ReadInt("Нижня межа стартового номера (1 - 9999): ", 1, 9999);
                int to = ReadInt("Верхня межа стартового номера (1 - 9999): ", 1, 9999);

                if (from > to)
                {
                    Console.WriteLine("Помилка: нижня межа не може бути більшою за верхню.");
                    return;
                }

                SearchByStartNumberRange(
                    ids, startNumbers, lastNames, teams, disciplineCodes,
                    resultsText, places, dates, disqualified, count, from, to);
            }
            else
            {
                Console.WriteLine("Помилка: невідомий режим пошуку.");
            }
        }

        static void SearchByText(
            int[] ids,
            int[] startNumbers,
            string[] lastNames,
            string[] teams,
            int[] disciplineCodes,
            string[] resultsText,
            string[] places,
            DateTime[] dates,
            bool[] disqualified,
            int count,
            string query)
        {
            int foundCount = 0;

            for (int i = 0; i < count; i++)
            {
                if (lastNames[i].Contains(query) || teams[i].Contains(query))
                {
                    if (foundCount == 0)
                    {
                        Console.WriteLine($"Результати пошуку за запитом «{query}»:");
                        PrintTableHeader();
                    }

                    PrintTableRow(
                        ids[i], startNumbers[i], lastNames[i], teams[i], disciplineCodes[i],
                        resultsText[i], places[i], dates[i], disqualified[i]);
                    foundCount++;
                }
            }

            if (foundCount == 0)
            {
                Console.WriteLine($"За запитом «{query}» жодного запису не знайдено.");
            }
            else
            {
                Console.WriteLine(new string('-', 95));
                Console.WriteLine($"Знайдено записів: {foundCount}.");
            }
        }

        static void SearchByStartNumberRange(
            int[] ids,
            int[] startNumbers,
            string[] lastNames,
            string[] teams,
            int[] disciplineCodes,
            string[] resultsText,
            string[] places,
            DateTime[] dates,
            bool[] disqualified,
            int count,
            int from,
            int to)
        {
            int foundCount = 0;

            for (int i = 0; i < count; i++)
            {
                if (startNumbers[i] >= from && startNumbers[i] <= to)
                {
                    if (foundCount == 0)
                    {
                        Console.WriteLine($"Учасники зі стартовими номерами від {from} до {to}:");
                        PrintTableHeader();
                    }

                    PrintTableRow(
                        ids[i], startNumbers[i], lastNames[i], teams[i], disciplineCodes[i],
                        resultsText[i], places[i], dates[i], disqualified[i]);
                    foundCount++;
                }
            }

            if (foundCount == 0)
            {
                Console.WriteLine($"У діапазоні стартових номерів [{from}; {to}] записів не знайдено.");
            }
            else
            {
                Console.WriteLine(new string('-', 95));
                Console.WriteLine($"Знайдено записів: {foundCount}.");
            }
        }

        static void EditParticipantResult(
            int[] ids,
            int[] startNumbers,
            string[] lastNames,
            string[] teams,
            int[] disciplineCodes,
            string[] resultsText,
            string[] places,
            DateTime[] dates,
            bool[] disqualified,
            int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє. Немає записів для редагування.");
                return;
            }

            int id = ReadInt("Введіть номер запису для редагування: ", 1, int.MaxValue);
            int index = FindIndexById(ids, count, id);

            if (index == -1)
            {
                Console.WriteLine($"Запису з номером №{id} не існує.");
                return;
            }

            Console.WriteLine($"\n=== Редагування запису №{ids[index]} (порожній Enter залишає поле без змін) ===");

            while (true)
            {
                Console.Write($"Стартовий номер [{startNumbers[index]}]: ");
                string input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input))
                {
                    break;
                }
                if (int.TryParse(input.Trim(), out int newStart) && newStart >= 1 && newStart <= 9999)
                {
                    startNumbers[index] = newStart;
                    break;
                }
                Console.WriteLine("Помилка: введіть ціле число від 1 до 9999 або натисніть Enter.");
            }

            while (true)
            {
                Console.Write($"Прізвище [{lastNames[index]}]: ");
                string input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input))
                {
                    break;
                }
                string trimmed = input.Trim();
                if (trimmed.Length <= 25)
                {
                    lastNames[index] = trimmed;
                    break;
                }
                Console.WriteLine("Помилка: максимальна довжина прізвища — 25 символів.");
            }

            while (true)
            {
                Console.Write($"Команда [{teams[index]}]: ");
                string input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input))
                {
                    break;
                }
                string trimmed = input.Trim();
                if (trimmed.Length <= 25)
                {
                    teams[index] = trimmed;
                    break;
                }
                Console.WriteLine("Помилка: максимальна довжина назви команди — 25 символів.");
            }

            while (true)
            {
                Console.Write($"Код дисципліни [{disciplineCodes[index]}]: ");
                string input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input))
                {
                    break;
                }
                if (int.TryParse(input.Trim(), out int newCode) && newCode >= 1 && newCode <= 20)
                {
                    disciplineCodes[index] = newCode;
                    break;
                }
                Console.WriteLine("Помилка: введіть ціле число від 1 до 20 або натисніть Enter.");
            }

            while (true)
            {
                Console.Write($"Час або результат [{resultsText[index]}]: ");
                string input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input))
                {
                    break;
                }
                string trimmed = input.Trim();
                if (trimmed.Length <= 18)
                {
                    resultsText[index] = trimmed;
                    break;
                }
                Console.WriteLine("Помилка: максимальна довжина результату — 18 символів.");
            }

            while (true)
            {
                Console.Write($"Місце [{places[index]}]: ");
                string input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input))
                {
                    break;
                }
                string trimmed = input.Trim();
                if (trimmed.Length <= 8)
                {
                    places[index] = trimmed;
                    break;
                }
                Console.WriteLine("Помилка: максимальна довжина поля місця — 8 символів.");
            }

            while (true)
            {
                Console.Write($"Дата змагання [{dates[index]:dd.MM.yyyy}]: ");
                string input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input))
                {
                    break;
                }
                if (DateTime.TryParseExact(input.Trim(), "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime newDate))
                {
                    dates[index] = newDate;
                    break;
                }
                Console.WriteLine("Помилка: введіть дату у форматі дд.мм.рррр або натисніть Enter.");
            }

            while (true)
            {
                string currentDsq = disqualified[index] ? "так" : "ні";
                Console.Write($"Чи дискваліфікований [{currentDsq}] (так/ні): ");
                string input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input))
                {
                    break;
                }
                string normalized = input.Trim().ToLower();
                if (normalized == "так" || normalized == "т" || normalized == "yes" || normalized == "y")
                {
                    disqualified[index] = true;
                    break;
                }
                if (normalized == "ні" || normalized == "н" || normalized == "no" || normalized == "n")
                {
                    disqualified[index] = false;
                    break;
                }
                Console.WriteLine("Помилка: введіть «так», «ні» або натисніть Enter.");
            }

            Console.WriteLine($"\nЗапис №{ids[index]} успішно оновлено.");
        }

        static void DeleteParticipantResult(
            int[] ids,
            int[] startNumbers,
            string[] lastNames,
            string[] teams,
            int[] disciplineCodes,
            string[] resultsText,
            string[] places,
            DateTime[] dates,
            bool[] disqualified,
            ref int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє. Нічого видаляти.");
                return;
            }

            int id = ReadInt("Введіть номер запису для видалення: ", 1, int.MaxValue);
            int index = FindIndexById(ids, count, id);

            if (index == -1)
            {
                Console.WriteLine($"Запису з номером №{id} не існує.");
                return;
            }

            Console.Write($"Видалити запис №{id} (учасник: {lastNames[index]}, команда: {teams[index]})? (так/ні): ");
            string confirm = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(confirm) || confirm.Trim().ToLower() != "так")
            {
                Console.WriteLine("Видалення скасовано.");
                return;
            }

            for (int i = index; i < count - 1; i++)
            {
                ids[i] = ids[i + 1];
                startNumbers[i] = startNumbers[i + 1];
                lastNames[i] = lastNames[i + 1];
                teams[i] = teams[i + 1];
                disciplineCodes[i] = disciplineCodes[i + 1];
                resultsText[i] = resultsText[i + 1];
                places[i] = places[i + 1];
                dates[i] = dates[i + 1];
                disqualified[i] = disqualified[i + 1];
            }

            count--;
            Console.WriteLine($"Запис №{id} видалено. Залишилося записів у сховищі: {count}.");
        }

        static void CalculateSummaryInOnePass(
            int[] ids,
            int[] startNumbers,
            string[] places,
            bool[] disqualified,
            int count,
            out int totalCount,
            out int totalMedals,
            out int maxStart,
            out int maxId,
            out int minStart,
            out int minId,
            out double avgStart)
        {
            totalCount = count;
            totalMedals = 0;

            if (count <= 0)
            {
                maxStart = 0;
                maxId = 0;
                minStart = 0;
                minId = 0;
                avgStart = 0;
                return;
            }

            maxStart = startNumbers[0];
            maxId = ids[0];
            minStart = startNumbers[0];
            minId = ids[0];
            long sumStart = 0;

            for (int i = 0; i < count; i++)
            {
                int currentStart = startNumbers[i];
                sumStart += currentStart;

                if (currentStart > maxStart)
                {
                    maxStart = currentStart;
                    maxId = ids[i];
                }

                if (currentStart < minStart)
                {
                    minStart = currentStart;
                    minId = ids[i];
                }

                if (!disqualified[i])
                {
                    string p = places[i].Trim();
                    if (p == "1" || p == "2" || p == "3")
                    {
                        totalMedals++;
                    }
                }
            }

            avgStart = (double)sumStart / count;
        }

        static void ShowSummary(
            int[] ids,
            int[] startNumbers,
            string[] places,
            bool[] disqualified,
            int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє. Немає даних для підрахунку підсумків.");
                return;
            }

            CalculateSummaryInOnePass(
                ids, startNumbers, places, disqualified, count,
                out int totalCount,
                out int totalMedals,
                out int maxStart,
                out int maxId,
                out int minStart,
                out int minId,
                out double avgStart);

            Console.WriteLine("=== Підсумки за змаганнями (за один прохід) ===");
            Console.WriteLine($"Загальна кількість записів: {totalCount}");
            Console.WriteLine($"Підсумкова величина (медальний залік — дійсних місць 1–3): {totalMedals}");
            Console.WriteLine($"Найбільший стартовий номер: {maxStart} (запис №{maxId})");
            Console.WriteLine($"Найменший стартовий номер: {minStart} (запис №{minId})");
            Console.WriteLine($"Середній стартовий номер: {avgStart:F2}");
        }

        static void AddParticipantResult(
            int[] ids,
            int[] startNumbers,
            string[] lastNames,
            string[] teams,
            int[] disciplineCodes,
            string[] resultsText,
            string[] places,
            DateTime[] dates,
            bool[] disqualified,
            ref int count,
            ref int nextId,
            int capacity)
        {
            if (count == capacity)
            {
                Console.WriteLine("Помилка: сховище заповнене (досягнуто ліміт 100 записів).");
                return;
            }

            Console.WriteLine("=== Додавання нового результату учасника ===");

            int startNumber = ReadInt("Стартовий номер (1 - 9999): ", 1, 9999);
            string lastName = ReadNonEmptyText("Прізвище учасника: ", 25);
            string team = ReadNonEmptyText("Команда: ", 25);
            int disciplineCode = ReadInt("Код дисципліни з довідника (1 - 20): ", 1, 20);
            string resultValue = ReadNonEmptyText("Час або результат (наприклад, 00:11.45 або 7.85 м): ", 18);
            string place = ReadNonEmptyText("Місце (наприклад, 1, 2, 3, 4 або —): ", 8);
            DateTime date = ReadDate("Дата змагання (дд.мм.рррр): ");
            bool isDisqualified = ReadYesNo("Чи дискваліфікований (так/ні): ");

            ids[count] = nextId;
            startNumbers[count] = startNumber;
            lastNames[count] = lastName;
            teams[count] = team;
            disciplineCodes[count] = disciplineCode;
            resultsText[count] = resultValue;
            places[count] = place;
            dates[count] = date;
            disqualified[count] = isDisqualified;

            count++;
            nextId++;

            Console.WriteLine($"\nДодано запис №{ids[count - 1]}. Усього записів у сховищі: {count}.");
        }

        static void SeedSampleResults(
            int[] ids,
            int[] startNumbers,
            string[] lastNames,
            string[] teams,
            int[] disciplineCodes,
            string[] resultsText,
            string[] places,
            DateTime[] dates,
            bool[] disqualified,
            ref int count,
            ref int nextId,
            int capacity)
        {
            int[] sampleStarts = { 101, 108, 215, 224, 309, 317 };
            string[] sampleNames = { "Коваленко", "Мельник", "Бондаренко", "Ткаченко", "Шевченко", "Кравчук" };
            string[] sampleTeams = { "Олімп", "Спартак", "Олімп", "Динамо", "Спартак", "Динамо" };
            int[] sampleCodes = { 1, 1, 2, 2, 3, 3 };
            string[] sampleResults = { "00:10.82", "00:11.05", "8.12 м", "7.94 м", "00:48.30", "00:51.12" };
            string[] samplePlaces = { "1", "2", "1", "3", "2", "—" };
            DateTime[] sampleDates =
            {
                new DateTime(2026, 5, 10),
                new DateTime(2026, 5, 10),
                new DateTime(2026, 5, 11),
                new DateTime(2026, 5, 11),
                new DateTime(2026, 5, 12),
                new DateTime(2026, 5, 12)
            };
            bool[] sampleDsq = { false, false, false, false, false, true };

            int added = 0;
            for (int i = 0; i < sampleStarts.Length; i++)
            {
                if (count == capacity)
                {
                    break;
                }

                ids[count] = nextId;
                startNumbers[count] = sampleStarts[i];
                lastNames[count] = sampleNames[i];
                teams[count] = sampleTeams[i];
                disciplineCodes[count] = sampleCodes[i];
                resultsText[count] = sampleResults[i];
                places[count] = samplePlaces[i];
                dates[count] = sampleDates[i];
                disqualified[count] = sampleDsq[i];

                count++;
                nextId++;
                added++;
            }

            if (added == 0)
            {
                Console.WriteLine("Сховище вже повністю заповнене.");
            }
            else
            {
                Console.WriteLine($"Додано {added} тестових записів. Усього записів у сховищі: {count}.");
            }
        }

        static int CalculateTotalMedals(string[] places, bool[] disqualified, int count)
        {
            if (count <= 0)
            {
                return 0;
            }

            int totalMedals = 0;
            for (int i = 0; i < count; i++)
            {
                if (!disqualified[i])
                {
                    string p = places[i].Trim();
                    if (p == "1" || p == "2" || p == "3")
                    {
                        totalMedals++;
                    }
                }
            }

            return totalMedals;
        }

        static void PrintAllResults(
            int[] ids,
            int[] startNumbers,
            string[] lastNames,
            string[] teams,
            int[] disciplineCodes,
            string[] resultsText,
            string[] places,
            DateTime[] dates,
            bool[] disqualified,
            int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Записів поки немає. Спочатку додайте запис або заповніть тестовими даними.");
                return;
            }

            Console.WriteLine("=== Усі результати учасників змагань ===");
            PrintTableHeader();

            for (int i = 0; i < count; i++)
            {
                PrintTableRow(
                    ids[i], startNumbers[i], lastNames[i], teams[i], disciplineCodes[i],
                    resultsText[i], places[i], dates[i], disqualified[i]);
            }

            int totalMedals = CalculateTotalMedals(places, disqualified, count);

            Console.WriteLine(new string('-', 95));
            Console.WriteLine($"Записів у сховищі: {count}.");
            Console.WriteLine($"Підсумкова величина (медальний залік — дійсних призових місць 1–3): {totalMedals}.");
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
    }
}
