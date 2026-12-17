using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace SportsCompetitions
{
    internal class Program
    {
        const string CsvSeparator = ";";

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            const int UserCapacity = 50, Capacity = 100, DiscCapacity = 20;

            int[] userIds = new int[UserCapacity], hashes = new int[UserCapacity];
            string[] logins = new string[UserCapacity], fullNames = new string[UserCapacity], roles = new string[UserCapacity];
            bool[] userActive = new bool[UserCapacity];
            int userCount = 0, nextUserId = 1, currentUserIdx = -1;

            int[] ids = new int[Capacity], startNumbers = new int[Capacity], disciplineCodes = new int[Capacity];
            string[] lastNames = new string[Capacity], teams = new string[Capacity], resultsText = new string[Capacity], places = new string[Capacity];
            DateTime[] dates = new DateTime[Capacity];
            bool[] disqualified = new bool[Capacity];
            int count = 0, nextId = 1;

            int[] discIds = new int[DiscCapacity];
            string[] discNames = new string[DiscCapacity];
            bool[] discActive = new bool[DiscCapacity];
            int discCount = 0, nextDiscId = 1;

            bool hasUnsavedChanges = false;

            Console.WriteLine("=== Ініціалізація файлового сховища ===");
            Console.WriteLine($"Шлях до файлів: {AppContext.BaseDirectory}");
            LoadAllData(
                discIds, discNames, discActive, ref discCount, ref nextDiscId, DiscCapacity,
                ids, startNumbers, lastNames, teams, disciplineCodes, resultsText, places, dates, disqualified, ref count, ref nextId, Capacity,
                userIds, logins, hashes, fullNames, roles, userActive, ref userCount, ref nextUserId, UserCapacity);
            Console.WriteLine();

            bool running = true;
            while (running)
            {
                if (currentUserIdx == -1)
                {
                    Console.WriteLine("=== Спортивні змагання (Авторизація) ===");
                    Console.WriteLine("1 - Увійти | 2 - Зареєструватися | 3 - Дослід із кодами | 0 - Вихід");
                    string authChoice = Normalize(Console.ReadLine());
                    Console.WriteLine();

                    if (authChoice == "1")
                    {
                        currentUserIdx = LoginUser(logins, hashes, userActive, userCount);
                        if (currentUserIdx != -1)
                            Console.WriteLine($"Вітаємо, {fullNames[currentUserIdx]} ({roles[currentUserIdx]})!");
                    }
                    else if (authChoice == "2")
                    {
                        if (RegisterUser(userIds, logins, hashes, fullNames, roles, userActive, ref userCount, ref nextUserId, UserCapacity))
                            hasUnsavedChanges = true;
                    }
                    else if (authChoice == "3")
                        RunSymbolCodeExperiment();
                    else if (authChoice == "0")
                    {
                        ConfirmExitAndSave(
                            ref hasUnsavedChanges,
                            discIds, discNames, discActive, discCount,
                            ids, startNumbers, lastNames, teams, disciplineCodes, resultsText, places, dates, disqualified, count,
                            userIds, logins, hashes, fullNames, roles, userActive, userCount);
                        running = false;
                        Console.WriteLine("Роботу завершено.");
                        break;
                    }
                    else
                        Console.WriteLine("Помилка: немає такого пункту меню.");

                    Pause();
                    continue;
                }

                string role = roles[currentUserIdx];
                ShowMenu(logins[currentUserIdx], role, hasUnsavedChanges);
                string choice = Normalize(Console.ReadLine());
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        PrintAllResults(ids, startNumbers, lastNames, teams, disciplineCodes, resultsText, places, dates, disqualified, count, discIds, discNames, discCount);
                        break;
                    case "2":
                        if (AddParticipantResult(role, ids, startNumbers, lastNames, teams, disciplineCodes, resultsText, places, dates, disqualified, ref count, ref nextId, Capacity, discIds, discNames, discActive, discCount))
                            hasUnsavedChanges = true;
                        break;
                    case "3":
                        SearchResultsMenu(ids, startNumbers, lastNames, teams, disciplineCodes, resultsText, places, dates, disqualified, count, discIds, discNames, discCount);
                        break;
                    case "4":
                        if (EditParticipantResult(role, ids, startNumbers, lastNames, teams, disciplineCodes, resultsText, places, dates, disqualified, count, discIds, discNames, discActive, discCount))
                            hasUnsavedChanges = true;
                        break;
                    case "5":
                        if (DeleteParticipantResult(role, ids, startNumbers, lastNames, teams, disciplineCodes, resultsText, places, dates, disqualified, ref count))
                            hasUnsavedChanges = true;
                        break;
                    case "6":
                        RunPivotTable(disciplineCodes, places, disqualified, dates, count, discIds, discNames, discCount);
                        break;
                    case "7":
                        if (RequireAdmin(role))
                        {
                            if (SaveAllData(discIds, discNames, discActive, discCount, ids, startNumbers, lastNames, teams, disciplineCodes, resultsText, places, dates, disqualified, count, userIds, logins, hashes, fullNames, roles, userActive, userCount))
                                hasUnsavedChanges = false;
                        }
                        break;
                    case "8":
                        if (RequireAdmin(role))
                        {
                            string curLogin = logins[currentUserIdx];
                            LoadAllData(discIds, discNames, discActive, ref discCount, ref nextDiscId, DiscCapacity, ids, startNumbers, lastNames, teams, disciplineCodes, resultsText, places, dates, disqualified, ref count, ref nextId, Capacity, userIds, logins, hashes, fullNames, roles, userActive, ref userCount, ref nextUserId, UserCapacity);
                            currentUserIdx = FindLoginIndex(logins, userCount, curLogin);
                            hasUnsavedChanges = false;
                        }
                        break;
                    case "9":
                        CsvMenu(role, ids, startNumbers, lastNames, teams, disciplineCodes, resultsText, places, dates, disqualified, ref count, ref nextId, Capacity, discIds, discNames, discCount, ref hasUnsavedChanges);
                        break;
                    case "10":
                        if (ManageDisciplinesMenu(role, discIds, discNames, discActive, ref discCount, ref nextDiscId, DiscCapacity))
                            hasUnsavedChanges = true;
                        break;
                    case "11":
                        if (RequireAdmin(role))
                        {
                            if (discCount == 0)
                                SeedSampleDisciplines(discIds, discNames, discActive, ref discCount, ref nextDiscId, DiscCapacity);
                            SeedSampleResults(ids, startNumbers, lastNames, teams, disciplineCodes, resultsText, places, dates, disqualified, ref count, ref nextId, Capacity);
                            hasUnsavedChanges = true;
                        }
                        break;
                    case "12":
                        ShowSummary(ids, startNumbers, places, disqualified, count);
                        break;
                    case "13":
                        ShowAbout();
                        break;
                    case "14":
                        RunSymbolCodeExperiment();
                        break;
                    case "15":
                        if (ChangePassword(hashes, currentUserIdx))
                            hasUnsavedChanges = true;
                        break;
                    case "16":
                        Console.WriteLine($"Ви вийшли з облікового запису {logins[currentUserIdx]}.");
                        currentUserIdx = -1;
                        break;
                    case "0":
                        ConfirmExitAndSave(
                            ref hasUnsavedChanges,
                            discIds, discNames, discActive, discCount,
                            ids, startNumbers, lastNames, teams, disciplineCodes, resultsText, places, dates, disqualified, count,
                            userIds, logins, hashes, fullNames, roles, userActive, userCount);
                        running = false;
                        Console.WriteLine("Роботу завершено.");
                        continue;
                    default:
                        Console.WriteLine("Помилка: немає такого пункту меню.");
                        break;
                }
                Pause();
            }
        }

        static string Escape(string value)
        {
            if (value == null) return "";
            bool needQuotes = value.Contains(CsvSeparator) || value.Contains("\"") || value.Contains("\n") || value.Contains("\r");
            if (!needQuotes) return value;
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        static string[] SplitCsvLine(string line)
        {
            string[] temp = new string[16];
            int fieldCount = 0;
            StringBuilder sb = new StringBuilder();
            bool inQuotes = false;
            char sep = CsvSeparator[0];

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];
                if (inQuotes)
                {
                    if (c == '"')
                    {
                        if (i + 1 < line.Length && line[i + 1] == '"') { sb.Append('"'); i++; }
                        else inQuotes = false;
                    }
                    else sb.Append(c);
                }
                else
                {
                    if (c == '"') inQuotes = true;
                    else if (c == sep)
                    {
                        if (fieldCount < temp.Length) temp[fieldCount++] = sb.ToString();
                        sb.Clear();
                    }
                    else sb.Append(c);
                }
            }
            if (fieldCount < temp.Length) temp[fieldCount++] = sb.ToString();

            string[] result = new string[fieldCount];
            for (int i = 0; i < fieldCount; i++) result[i] = temp[i];
            return result;
        }

        static void ExportCsv(
            int[] ids, int[] startNumbers, string[] lastNames, string[] teams, int[] disciplineCodes,
            string[] resultsText, string[] places, DateTime[] dates, bool[] disqualified, int count,
            int[] discIds, string[] discNames, int discCount)
        {
            string path = PathTo("records.csv");
            string[] lines = new string[count + 1];

            lines[0] = string.Join(
                CsvSeparator,
                "Номер", "Стартовий_номер", "Прізвище", "Команда", "Код_дисципліни",
                "Дисципліна", "Результат", "Місце", "Дата", "Дискваліфікований");

            for (int i = 0; i < count; i++)
            {
                string dName = GetDisciplineName(discIds, discNames, discCount, disciplineCodes[i]);
                lines[i + 1] = string.Join(
                    CsvSeparator,
                    ids[i].ToString(CultureInfo.InvariantCulture),
                    startNumbers[i].ToString(CultureInfo.InvariantCulture),
                    Escape(lastNames[i]),
                    Escape(teams[i]),
                    disciplineCodes[i].ToString(CultureInfo.InvariantCulture),
                    Escape(dName),
                    Escape(resultsText[i]),
                    Escape(places[i]),
                    dates[i].ToString("dd.MM.yyyy", CultureInfo.InvariantCulture),
                    disqualified[i] ? "1" : "0");
            }

            try
            {
                File.WriteAllLines(path, lines, Encoding.UTF8);
                Console.WriteLine($"Вивантажено записів у CSV: {count}.");
                Console.WriteLine($"Файл: {path}");
            }
            catch (DirectoryNotFoundException)
            {
                Console.WriteLine("Помилка: теку для збереження файлу не знайдено.");
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Помилка: немає прав на запис у файл records.csv.");
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося записати CSV: {e.Message}");
                Console.WriteLine("Можливо, файл records.csv зараз відкритий в Excel.");
            }
        }

        static bool ImportCsv(
            int[] ids, int[] startNumbers, string[] lastNames, string[] teams, int[] disciplineCodes,
            string[] resultsText, string[] places, DateTime[] dates, bool[] disqualified,
            ref int count, ref int nextId, int capacity)
        {
            Console.WriteLine("Режим імпорту:");
            Console.Write("1 - Додати прочитане до наявних записів | 2 - Замінити ними все сховище: ");
            string importMode = Normalize(Console.ReadLine());
            if (importMode != "1" && importMode != "2")
            {
                Console.WriteLine("Помилка: невідомий режим імпорту.");
                return false;
            }

            string path = PathTo("records.csv");
            string[] lines;

            try
            {
                lines = File.ReadAllLines(path, Encoding.UTF8);
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("Помилка: файл records.csv не знайдено.");
                return false;
            }
            catch (DirectoryNotFoundException)
            {
                Console.WriteLine("Помилка: теку з файлом не знайдено.");
                return false;
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Помилка: немає прав на читання файлу records.csv.");
                return false;
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося прочитати файл: {e.Message}");
                Console.WriteLine("Можливо, файл records.csv відкритий в іншій програмі.");
                return false;
            }

            bool replaced = false;
            if (importMode == "2")
            {
                replaced = count > 0;
                count = 0;
                nextId = 1;
            }

            int startRow = 0;
            bool headerSkipped = false;
            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0) continue;
                string[] firstParts = SplitCsvLine(lines[i]);
                if (firstParts.Length > 0 && !int.TryParse(firstParts[0].Trim(), out _))
                {
                    startRow = i + 1;
                    headerSkipped = true;
                }
                else
                {
                    startRow = i;
                }
                break;
            }

            int totalRead = 0, accepted = 0, rejected = 0, overflowSkipped = 0;
            string[] rejectReasons = new string[200];

            for (int i = startRow; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0) continue;
                totalRead++;
                int lineNum = i + 1;

                if (count == capacity)
                {
                    overflowSkipped++;
                    continue;
                }

                string[] p = SplitCsvLine(lines[i]);
                if (p.Length != 10)
                {
                    if (rejected < rejectReasons.Length)
                        rejectReasons[rejected] = $"рядок {lineNum}: полів {p.Length} замість 10";
                    rejected++;
                    continue;
                }

                if (!int.TryParse(p[0].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int id) || id <= 0)
                {
                    if (rejected < rejectReasons.Length)
                        rejectReasons[rejected] = $"рядок {lineNum}: номер «{p[0].Trim()}» не є додатним цілим числом";
                    rejected++;
                    continue;
                }

                if (!int.TryParse(p[1].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int st) || st < 1 || st > 9999)
                {
                    if (rejected < rejectReasons.Length)
                        rejectReasons[rejected] = $"рядок {lineNum}: стартовий номер «{p[1].Trim()}» поза межами 1–9999";
                    rejected++;
                    continue;
                }

                if (!int.TryParse(p[4].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int dc) || dc < 1)
                {
                    if (rejected < rejectReasons.Length)
                        rejectReasons[rejected] = $"рядок {lineNum}: код дисципліни «{p[4].Trim()}» не є числом";
                    rejected++;
                    continue;
                }

                if (!DateTime.TryParseExact(p[8].Trim(), "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dt))
                {
                    if (rejected < rejectReasons.Length)
                        rejectReasons[rejected] = $"рядок {lineNum}: дата «{p[8].Trim()}» некоректна (очікується дд.мм.рррр)";
                    rejected++;
                    continue;
                }

                if (!TryParseFlag(p[9], out bool dsq))
                {
                    if (rejected < rejectReasons.Length)
                        rejectReasons[rejected] = $"рядок {lineNum}: ознака дискваліфікації «{p[9].Trim()}» не розпізнана";
                    rejected++;
                    continue;
                }

                string ln = Normalize(p[2]), tm = Normalize(p[3]), rs = Normalize(p[6]), pl = Normalize(p[7]);
                if (ln.Length == 0 || tm.Length == 0 || rs.Length == 0 || pl.Length == 0)
                {
                    if (rejected < rejectReasons.Length)
                        rejectReasons[rejected] = $"рядок {lineNum}: одне з обов'язкових текстових полів порожнє";
                    rejected++;
                    continue;
                }

                ids[count] = nextId++;
                startNumbers[count] = st;
                lastNames[count] = ln;
                teams[count] = tm;
                disciplineCodes[count] = dc;
                resultsText[count] = rs;
                places[count] = pl;
                dates[count] = dt;
                disqualified[count] = dsq;
                count++;
                accepted++;
            }

            Console.WriteLine("\n=== Звіт про імпорт CSV ===");
            if (headerSkipped) Console.WriteLine("Заголовок файлу розпізнано та пропущено.");
            Console.WriteLine($"Прочитано рядків даних: {totalRead}");
            Console.WriteLine($"Прийнято: {accepted}");
            Console.WriteLine($"Відкинуто через помилки: {rejected}");
            for (int i = 0; i < rejected && i < rejectReasons.Length; i++)
                Console.WriteLine($"  {rejectReasons[i]}");
            if (overflowSkipped > 0)
                Console.WriteLine($"Поза межами сховища (переповнення масиву на {capacity} елементів): {overflowSkipped}");

            return accepted > 0 || replaced;
        }

        static void CsvMenu(
            string role,
            int[] ids, int[] startNumbers, string[] lastNames, string[] teams, int[] disciplineCodes,
            string[] resultsText, string[] places, DateTime[] dates, bool[] disqualified,
            ref int count, ref int nextId, int capacity,
            int[] discIds, string[] discNames, int discCount, ref bool hasUnsavedChanges)
        {
            if (!RequireAdmin(role)) return;
            Console.WriteLine("=== Обмін даними у форматі CSV ===");
            Console.Write("1 - Експортувати у records.csv | 2 - Імпортувати з records.csv: ");
            string sub = Normalize(Console.ReadLine());
            Console.WriteLine();

            if (sub == "1")
                ExportCsv(ids, startNumbers, lastNames, teams, disciplineCodes, resultsText, places, dates, disqualified, count, discIds, discNames, discCount);
            else if (sub == "2")
            {
                if (ImportCsv(ids, startNumbers, lastNames, teams, disciplineCodes, resultsText, places, dates, disqualified, ref count, ref nextId, capacity))
                    hasUnsavedChanges = true;
            }
            else
                Console.WriteLine("Помилка: невідомий режим CSV.");
        }

        static void ConfirmExitAndSave(
            ref bool hasUnsavedChanges,
            int[] discIds, string[] discNames, bool[] discActive, int discCount,
            int[] ids, int[] startNumbers, string[] lastNames, string[] teams, int[] disciplineCodes, string[] resultsText, string[] places, DateTime[] dates, bool[] disqualified, int count,
            int[] userIds, string[] logins, int[] hashes, string[] fullNames, string[] roles, bool[] userActive, int userCount)
        {
            if (!hasUnsavedChanges) return;
            if (ReadYesNo("Є незбережені зміни. Зберегти перед виходом? (так/ні): "))
            {
                if (SaveAllData(discIds, discNames, discActive, discCount, ids, startNumbers, lastNames, teams, disciplineCodes, resultsText, places, dates, disqualified, count, userIds, logins, hashes, fullNames, roles, userActive, userCount))
                    hasUnsavedChanges = false;
            }
        }

        static string PathTo(string name) => Path.Combine(AppContext.BaseDirectory, name);
        static bool IsAdmin(string role) => role == "адміністратор";
        static bool RequireAdmin(string role)
        {
            if (IsAdmin(role)) return true;
            Console.WriteLine("Відмова в доступі: дія дозволена лише адміністратору.");
            return false;
        }

        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey(true);
            Console.Clear();
        }

        static void ShowMenu(string login, string role, bool unsaved)
        {
            string mark = unsaved ? " [є незбережені зміни]" : "";
            Console.WriteLine($"=== Спортивні змагання | {login} ({role}){mark} ===");
            Console.WriteLine("1 - Показати всі записи");
            if (IsAdmin(role)) Console.WriteLine("2 - Додати запис");
            Console.WriteLine("3 - Пошук записів");
            if (IsAdmin(role)) Console.WriteLine("4 - Змінити запис\n5 - Видалити запис");
            Console.WriteLine("6 - Зведена таблиця (дисципліни x місяці)");
            if (IsAdmin(role))
                Console.WriteLine("7 - Зберегти всі дані у файли\n8 - Завантажити всі дані з файлів\n9 - Експорт та імпорт CSV\n10 - Довідник дисциплін\n11 - Тестові дані");
            Console.WriteLine("12 - Підсумки | 13 - Довідка | 14 - Дослід із кодами | 15 - Змінити пароль | 16 - Вийти з акаунта | 0 - Вихід");
            Console.Write("Ваш вибір: ");
        }

        static string Normalize(string input)
        {
            if (input == null) return "";
            string res = input.Trim();
            while (res.Contains("  ")) res = res.Replace("  ", " ");
            return res;
        }

        static string Fit(string value, int width)
        {
            value ??= "";
            return value.Length <= width ? value.PadRight(width) : value.Substring(0, width - 1) + "…";
        }

        static bool IsValidContent(string value, int mode)
        {
            if (mode == 0) return true;
            if (mode == 3) return !value.Contains(" ");
            int letters = 0;
            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i];
                if (char.IsLetter(c)) letters++;
                else if (mode == 1 && c != ' ' && c != '-' && c != '\'') return false;
                else if (mode == 2 && !char.IsDigit(c) && c != ' ' && c != '-' && c != '\'' && c != '«' && c != '»' && c != '"' && c != ';') return false;
            }
            return letters >= 2;
        }

        static string ReadValidatedText(string prompt, int minLen, int maxLen, int mode)
        {
            while (true)
            {
                Console.Write(prompt);
                string val = Normalize(Console.ReadLine());
                bool badSep = mode != 2 && val.Contains(";");
                if (val.Length < minLen || val.Length > maxLen || badSep || !IsValidContent(val, mode))
                {
                    Console.WriteLine($"Помилка введення (довжина {minLen}–{maxLen}, перевірте допустимі символи).");
                    continue;
                }
                return val;
            }
        }

        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Normalize(Console.ReadLine()), out int val) && val >= min && val <= max) return val;
                Console.WriteLine($"Помилка: введіть ціле число від {min} до {max}.");
            }
        }

        static DateTime ReadDate(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (DateTime.TryParseExact(Normalize(Console.ReadLine()), "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dt))
                    return dt;
                Console.WriteLine("Помилка: формат дати дд.мм.рррр.");
            }
        }

        static bool ReadYesNo(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string s = Normalize(Console.ReadLine()).ToLower();
                if (s == "так" || s == "т" || s == "yes" || s == "y") return true;
                if (s == "ні" || s == "н" || s == "no" || s == "n") return false;
                Console.WriteLine("Помилка: введіть «так» або «ні».");
            }
        }

        static bool TryParseFlag(string text, out bool result)
        {
            string s = text.Trim().ToLower();
            if (s == "1" || s == "true") { result = true; return true; }
            if (s == "0" || s == "false") { result = false; return true; }
            result = false;
            return false;
        }

        static bool SaveDisciplines(int[] discIds, string[] discNames, bool[] discActive, int discCount)
        {
            string[] lines = new string[discCount];
            for (int i = 0; i < discCount; i++)
                lines[i] = $"{discIds[i]}|{discNames[i]}|{(discActive[i] ? "1" : "0")}";
            try
            {
                File.WriteAllLines(PathTo("disciplines.txt"), lines, Encoding.UTF8);
                Console.WriteLine($"Збережено дисциплін: {discCount}.");
                return true;
            }
            catch (IOException e) { Console.WriteLine($"Помилка запису дисциплін: {e.Message}"); return false; }
        }

        static void LoadDisciplines(int[] discIds, string[] discNames, bool[] discActive, ref int discCount, ref int nextDiscId, int cap)
        {
            string path = PathTo("disciplines.txt");
            if (!File.Exists(path)) { Console.WriteLine("Файл disciplines.txt не знайдено."); return; }
            string[] lines;
            try { lines = File.ReadAllLines(path, Encoding.UTF8); }
            catch (IOException e) { Console.WriteLine($"Помилка читання disciplines.txt: {e.Message}"); return; }

            discCount = 0;
            int maxId = 0, skipped = 0;
            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0) continue;
                if (discCount == cap) break;
                string[] p = lines[i].Split('|');
                if (p.Length != 3 || !int.TryParse(p[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int id) || id <= 0 || !TryParseFlag(p[2], out bool act))
                { skipped++; continue; }
                string name = Normalize(p[1]);
                if (name.Length == 0) { skipped++; continue; }
                discIds[discCount] = id; discNames[discCount] = name; discActive[discCount] = act;
                discCount++;
                if (id > maxId) maxId = id;
            }
            nextDiscId = maxId + 1;
            Console.WriteLine($"Завантажено дисциплін: {discCount} (пропущено: {skipped}).");
        }

        static bool SaveRecords(int[] ids, int[] startNumbers, string[] lastNames, string[] teams, int[] disciplineCodes, string[] resultsText, string[] places, DateTime[] dates, bool[] disqualified, int count)
        {
            string[] lines = new string[count];
            for (int i = 0; i < count; i++)
                lines[i] = $"{ids[i]};{startNumbers[i]};{lastNames[i]};{teams[i]};{disciplineCodes[i]};{resultsText[i]};{places[i]};{dates[i].ToString("dd.MM.yyyy", CultureInfo.InvariantCulture)};{(disqualified[i] ? "1" : "0")}";
            try
            {
                File.WriteAllLines(PathTo("records.txt"), lines, Encoding.UTF8);
                Console.WriteLine($"Збережено записів результатів: {count}.");
                return true;
            }
            catch (IOException e) { Console.WriteLine($"Помилка запису результатів: {e.Message}"); return false; }
        }

        static void LoadRecords(int[] ids, int[] startNumbers, string[] lastNames, string[] teams, int[] disciplineCodes, string[] resultsText, string[] places, DateTime[] dates, bool[] disqualified, ref int count, ref int nextId, int cap)
        {
            string path = PathTo("records.txt");
            if (!File.Exists(path)) { Console.WriteLine("Файл records.txt не знайдено."); return; }
            string[] lines;
            try { lines = File.ReadAllLines(path, Encoding.UTF8); }
            catch (IOException e) { Console.WriteLine($"Помилка читання records.txt: {e.Message}"); return; }

            count = 0;
            int maxId = 0, skipped = 0;
            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0) continue;
                if (count == cap) break;
                string[] p = lines[i].Split(';');
                if (p.Length != 9
                    || !int.TryParse(p[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int id) || id <= 0
                    || !int.TryParse(p[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out int st) || st < 1 || st > 9999
                    || !int.TryParse(p[4], NumberStyles.Integer, CultureInfo.InvariantCulture, out int dc) || dc < 1
                    || !DateTime.TryParseExact(p[7], "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dt)
                    || !TryParseFlag(p[8], out bool dsq))
                { skipped++; continue; }

                string ln = Normalize(p[2]), tm = Normalize(p[3]), rs = Normalize(p[5]), pl = Normalize(p[6]);
                if (ln.Length == 0 || tm.Length == 0 || rs.Length == 0 || pl.Length == 0) { skipped++; continue; }

                ids[count] = id; startNumbers[count] = st; lastNames[count] = ln; teams[count] = tm;
                disciplineCodes[count] = dc; resultsText[count] = rs; places[count] = pl; dates[count] = dt; disqualified[count] = dsq;
                count++;
                if (id > maxId) maxId = id;
            }
            nextId = maxId + 1;
            Console.WriteLine($"Завантажено записів результатів: {count} (пропущено: {skipped}).");
        }

        static bool SaveUsers(int[] userIds, string[] logins, int[] hashes, string[] fullNames, string[] roles, bool[] userActive, int userCount)
        {
            string[] lines = new string[userCount];
            for (int i = 0; i < userCount; i++)
                lines[i] = $"{userIds[i]};{logins[i]};{hashes[i]};{fullNames[i]};{roles[i]};{(userActive[i] ? "1" : "0")}";
            try
            {
                File.WriteAllLines(PathTo("users.txt"), lines, Encoding.UTF8);
                Console.WriteLine($"Збережено користувачів: {userCount}.");
                return true;
            }
            catch (IOException e) { Console.WriteLine($"Помилка запису користувачів: {e.Message}"); return false; }
        }

        static void LoadUsers(int[] userIds, string[] logins, int[] hashes, string[] fullNames, string[] roles, bool[] userActive, ref int userCount, ref int nextUserId, int cap)
        {
            string path = PathTo("users.txt");
            if (!File.Exists(path))
            {
                userCount = 0; nextUserId = 1;
                SeedDefaultAdmin(userIds, logins, hashes, fullNames, roles, userActive, ref userCount, ref nextUserId, cap);
                Console.WriteLine("Файл users.txt не знайдено, створено admin / admin123.");
                return;
            }
            string[] lines;
            try { lines = File.ReadAllLines(path, Encoding.UTF8); }
            catch (IOException e) { Console.WriteLine($"Помилка читання users.txt: {e.Message}"); return; }

            userCount = 0;
            int maxId = 0, skipped = 0;
            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0) continue;
                if (userCount == cap) break;
                string[] p = lines[i].Split(';');
                if (p.Length != 6
                    || !int.TryParse(p[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int id) || id <= 0
                    || !int.TryParse(p[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out int h)
                    || !TryParseFlag(p[5], out bool act))
                { skipped++; continue; }

                string lg = Normalize(p[1]), fn = Normalize(p[3]), rl = Normalize(p[4]);
                if (lg.Length == 0 || fn.Length == 0 || rl.Length == 0) { skipped++; continue; }

                userIds[userCount] = id; logins[userCount] = lg; hashes[userCount] = h;
                fullNames[userCount] = fn; roles[userCount] = rl; userActive[userCount] = act;
                userCount++;
                if (id > maxId) maxId = id;
            }
            nextUserId = maxId + 1;
            if (userCount == 0)
                SeedDefaultAdmin(userIds, logins, hashes, fullNames, roles, userActive, ref userCount, ref nextUserId, cap);
            Console.WriteLine($"Завантажено користувачів: {userCount} (пропущено: {skipped}).");
        }

        static bool SaveAllData(
            int[] discIds, string[] discNames, bool[] discActive, int discCount,
            int[] ids, int[] startNumbers, string[] lastNames, string[] teams, int[] disciplineCodes, string[] resultsText, string[] places, DateTime[] dates, bool[] disqualified, int count,
            int[] userIds, string[] logins, int[] hashes, string[] fullNames, string[] roles, bool[] userActive, int userCount)
        {
            bool a = SaveDisciplines(discIds, discNames, discActive, discCount);
            bool b = SaveRecords(ids, startNumbers, lastNames, teams, disciplineCodes, resultsText, places, dates, disqualified, count);
            bool c = SaveUsers(userIds, logins, hashes, fullNames, roles, userActive, userCount);
            return a && b && c;
        }

        static void LoadAllData(
            int[] discIds, string[] discNames, bool[] discActive, ref int discCount, ref int nextDiscId, int discCap,
            int[] ids, int[] startNumbers, string[] lastNames, string[] teams, int[] disciplineCodes, string[] resultsText, string[] places, DateTime[] dates, bool[] disqualified, ref int count, ref int nextId, int cap,
            int[] userIds, string[] logins, int[] hashes, string[] fullNames, string[] roles, bool[] userActive, ref int userCount, ref int nextUserId, int userCap)
        {
            LoadDisciplines(discIds, discNames, discActive, ref discCount, ref nextDiscId, discCap);
            LoadRecords(ids, startNumbers, lastNames, teams, disciplineCodes, resultsText, places, dates, disqualified, ref count, ref nextId, cap);
            LoadUsers(userIds, logins, hashes, fullNames, roles, userActive, ref userCount, ref nextUserId, userCap);
        }

        static int PasswordHash(string password)
        {
            int hash = 7;
            for (int i = 0; i < password.Length; i++) hash = hash * 31 + (int)password[i];
            return hash;
        }

        static string ReadPassword(string prompt)
        {
            Console.Write(prompt);
            string pass = "";
            while (true)
            {
                ConsoleKeyInfo k = Console.ReadKey(true);
                if (k.Key == ConsoleKey.Enter) { Console.WriteLine(); return pass; }
                if (k.Key == ConsoleKey.Backspace && pass.Length > 0)
                {
                    pass = pass.Substring(0, pass.Length - 1);
                    Console.Write("\b \b");
                }
                else if (!char.IsControl(k.KeyChar))
                {
                    pass += k.KeyChar;
                    Console.Write("*");
                }
            }
        }

        static void SeedDefaultAdmin(int[] userIds, string[] logins, int[] hashes, string[] fullNames, string[] roles, bool[] userActive, ref int userCount, ref int nextUserId, int cap)
        {
            if (userCount == 0 && cap > 0)
            {
                userIds[0] = nextUserId++; logins[0] = "admin"; hashes[0] = PasswordHash("admin123");
                fullNames[0] = "Головний суддя"; roles[0] = "адміністратор"; userActive[0] = true;
                userCount = 1;
            }
        }

        static int FindLoginIndex(string[] logins, int userCount, string login)
        {
            for (int i = 0; i < userCount; i++)
                if (logins[i].ToLower() == login.ToLower()) return i;
            return -1;
        }

        static bool RegisterUser(int[] userIds, string[] logins, int[] hashes, string[] fullNames, string[] roles, bool[] userActive, ref int userCount, ref int nextUserId, int cap)
        {
            if (userCount == cap) { Console.WriteLine("Сховище користувачів заповнене."); return false; }
            string login = ReadValidatedText("Логін (3–20 символів): ", 3, 20, 3);
            if (FindLoginIndex(logins, userCount, login) != -1) { Console.WriteLine("Такий логін уже зайнятий."); return false; }
            string pass = ReadPassword("Пароль (мін. 4 символи): ");
            if (pass.Length < 4) { Console.WriteLine("Пароль закороткий."); return false; }
            string fullName = ReadValidatedText("Прізвище та ім'я: ", 2, 40, 1);

            userIds[userCount] = nextUserId++; logins[userCount] = login; hashes[userCount] = PasswordHash(pass);
            fullNames[userCount] = fullName; roles[userCount] = "користувач"; userActive[userCount] = true;
            userCount++;
            Console.WriteLine($"Користувача «{login}» створено.");
            return true;
        }

        static int LoginUser(string[] logins, int[] hashes, bool[] userActive, int userCount)
        {
            string login = ReadValidatedText("Логін: ", 1, 20, 3);
            int hash = PasswordHash(ReadPassword("Пароль: "));
            int idx = FindLoginIndex(logins, userCount, login);
            if (idx != -1 && hashes[idx] == hash && userActive[idx]) return idx;
            Console.WriteLine("Неправильний логін або пароль.");
            return -1;
        }

        static bool ChangePassword(int[] hashes, int idx)
        {
            if (PasswordHash(ReadPassword("Поточний пароль: ")) != hashes[idx]) { Console.WriteLine("Неправильний поточний пароль."); return false; }
            string p1 = ReadPassword("Новий пароль (мін. 4 символи): ");
            if (p1.Length < 4) { Console.WriteLine("Пароль закороткий."); return false; }
            if (p1 != ReadPassword("Повторіть новий пароль: ")) { Console.WriteLine("Паролі не збігаються."); return false; }
            hashes[idx] = PasswordHash(p1);
            Console.WriteLine("Пароль змінено.");
            return true;
        }

        static void RunSymbolCodeExperiment()
        {
            Console.Write("Рядок для аналізу (Enter — приклад): ");
            string text = Console.ReadLine();
            if (string.IsNullOrEmpty(text)) text = "Run №1 — Біг 🏅";
            Console.WriteLine($"\n{"Елемент",-10} {"Unicode",10} {"Байт UTF-8",12}\n" + new string('-', 34));
            TextElementEnumerator e = StringInfo.GetTextElementEnumerator(text);
            while (e.MoveNext())
            {
                string el = e.GetTextElement();
                Console.WriteLine($"{el,-10} {char.ConvertToUtf32(el, 0),10} {Encoding.UTF8.GetByteCount(el),12}");
            }
            Console.WriteLine($"Символів (Length): {text.Length}, байтів (UTF-8): {Encoding.UTF8.GetByteCount(text)}");
        }

        static int FindIndexById(int[] ids, int count, int id)
        {
            for (int i = 0; i < count; i++) if (ids[i] == id) return i;
            return -1;
        }

        static string GetDisciplineName(int[] discIds, string[] discNames, int discCount, int code)
        {
            int idx = FindIndexById(discIds, discCount, code);
            return idx == -1 ? "(невідома)" : discNames[idx];
        }

        static int SelectActiveDiscipline(int[] discIds, string[] discNames, bool[] discActive, int discCount)
        {
            for (int i = 0; i < discCount; i++)
                if (discActive[i]) Console.WriteLine($"  {discIds[i]} - {discNames[i]}");
            while (true)
            {
                int code = ReadInt("Код дисципліни: ", 1, int.MaxValue);
                int idx = FindIndexById(discIds, discCount, code);
                if (idx != -1 && discActive[idx]) return code;
                Console.WriteLine("Помилка: дисципліна не існує або вимкнена.");
            }
        }

        static bool ManageDisciplinesMenu(string role, int[] discIds, string[] discNames, bool[] discActive, ref int discCount, ref int nextDiscId, int cap)
        {
            if (!RequireAdmin(role)) return false;
            Console.Write("1 - Список | 2 - Додати | 3 - Вимкнути | 4 - Базові 5: ");
            string ch = Normalize(Console.ReadLine());
            if (ch == "1")
                for (int i = 0; i < discCount; i++) Console.WriteLine($"{discIds[i],3} | {Fit(discNames[i], 28)} | {(discActive[i] ? "активна" : "вимкнена")}");
            else if (ch == "2" && discCount < cap)
            {
                string name = ReadValidatedText("Назва дисципліни: ", 2, 60, 2);
                for (int i = 0; i < discCount; i++) if (discNames[i].ToLower() == name.ToLower()) { Console.WriteLine("Така дисципліна вже є."); return false; }
                discIds[discCount] = nextDiscId++; discNames[discCount] = name; discActive[discCount++] = true;
                Console.WriteLine("Додано.");
                return true;
            }
            else if (ch == "3")
            {
                int idx = FindIndexById(discIds, discCount, ReadInt("Код для вимкнення: ", 1, int.MaxValue));
                if (idx != -1 && discActive[idx]) { discActive[idx] = false; Console.WriteLine("Вимкнено."); return true; }
                Console.WriteLine("Не знайдено або вже вимкнено.");
            }
            else if (ch == "4")
            {
                int before = discCount;
                SeedSampleDisciplines(discIds, discNames, discActive, ref discCount, ref nextDiscId, cap);
                return discCount > before;
            }
            return false;
        }

        static void SeedSampleDisciplines(int[] discIds, string[] discNames, bool[] discActive, ref int discCount, ref int nextDiscId, int cap)
        {
            string[] defs = { "Біг 100 м; фінал", "Стрибки у довжину", "Біг 400 м", "Метання списа", "Естафета 4х100 м з перешкодами" };
            for (int i = 0; i < defs.Length && discCount < cap; i++)
            {
                bool ex = false;
                for (int j = 0; j < discCount; j++) if (discNames[j].ToLower() == defs[i].ToLower()) ex = true;
                if (!ex) { discIds[discCount] = nextDiscId++; discNames[discCount] = defs[i]; discActive[discCount++] = true; }
            }
            Console.WriteLine($"У довіднику дисциплін: {discCount}.");
        }

        static void PrintTableHeader()
        {
            Console.WriteLine($"{"№",4} {"Старт",6} {"Прізвище",-15} {"Команда",-15} {"Дисципліна",-20} {"Результат",-12} {"Місце",-6} {"Дата",-11} {"Дискв.",6}");
            Console.WriteLine(new string('-', 104));
        }

        static void PrintTableRow(int id, int st, string ln, string tm, string dn, string res, string pl, DateTime dt, bool dsq)
        {
            Console.WriteLine($"{id,4} {st,6} {Fit(ln, 15)} {Fit(tm, 15)} {Fit(dn, 20)} {Fit(res, 12)} {Fit(pl, 6)} {dt:dd.MM.yyyy} {(dsq ? "так" : "ні"),6}");
        }

        static void PrintAllResults(int[] ids, int[] st, string[] ln, string[] tm, int[] dc, string[] rs, string[] pl, DateTime[] dt, bool[] dsq, int count, int[] discIds, string[] discNames, int discCount)
        {
            if (count == 0) { Console.WriteLine("Записів немає."); return; }
            PrintTableHeader();
            for (int i = 0; i < count; i++)
                PrintTableRow(ids[i], st[i], ln[i], tm[i], GetDisciplineName(discIds, discNames, discCount, dc[i]), rs[i], pl[i], dt[i], dsq[i]);
            Console.WriteLine($"Усього записів: {count}.");
        }

        static bool AddParticipantResult(string role, int[] ids, int[] st, string[] ln, string[] tm, int[] dc, string[] rs, string[] pl, DateTime[] dt, bool[] dsq, ref int count, ref int nextId, int cap, int[] discIds, string[] discNames, bool[] discActive, int discCount)
        {
            if (!RequireAdmin(role) || count == cap) return false;
            bool hasAct = false;
            for (int i = 0; i < discCount; i++) if (discActive[i]) hasAct = true;
            if (!hasAct) { Console.WriteLine("Немає активних дисциплін."); return false; }

            ids[count] = nextId++;
            st[count] = ReadInt("Стартовий номер (1–9999): ", 1, 9999);
            ln[count] = ReadValidatedText("Прізвище: ", 2, 50, 1);
            tm[count] = ReadValidatedText("Команда: ", 2, 50, 2);
            dc[count] = SelectActiveDiscipline(discIds, discNames, discActive, discCount);
            rs[count] = ReadValidatedText("Результат: ", 1, 18, 0);
            pl[count] = ReadValidatedText("Місце: ", 1, 8, 0);
            dt[count] = ReadDate("Дата (дд.мм.рррр): ");
            dsq[count] = ReadYesNo("Дискваліфікований (так/ні): ");
            count++;
            Console.WriteLine($"Додано запис №{ids[count - 1]}.");
            return true;
        }

        static void SearchResultsMenu(int[] ids, int[] st, string[] ln, string[] tm, int[] dc, string[] rs, string[] pl, DateTime[] dt, bool[] dsq, int count, int[] discIds, string[] discNames, int discCount)
        {
            if (count == 0) { Console.WriteLine("Сховище порожнє."); return; }
            Console.Write("1 - Текст (будь-де) | 2 - Текст (з початку) | 3 - Діапазон старту: ");
            string m = Normalize(Console.ReadLine());
            int found = 0;
            if (m == "1" || m == "2")
            {
                bool sw = m == "2";
                Console.Write("Запит: ");
                string q = Normalize(Console.ReadLine());
                if (q.Length == 0) { Console.WriteLine("Порожній запит."); return; }
                for (int i = 0; i < count; i++)
                {
                    string dn = GetDisciplineName(discIds, discNames, discCount, dc[i]);
                    bool ok = sw
                        ? ln[i].StartsWith(q, StringComparison.OrdinalIgnoreCase) || tm[i].StartsWith(q, StringComparison.OrdinalIgnoreCase) || dn.StartsWith(q, StringComparison.OrdinalIgnoreCase)
                        : ln[i].IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0 || tm[i].IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0 || dn.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0;
                    if (ok)
                    {
                        if (found++ == 0) PrintTableHeader();
                        PrintTableRow(ids[i], st[i], ln[i], tm[i], dn, rs[i], pl[i], dt[i], dsq[i]);
                    }
                }
            }
            else if (m == "3")
            {
                int a = ReadInt("Від: ", 1, 9999), b = ReadInt("До: ", a, 9999);
                for (int i = 0; i < count; i++)
                    if (st[i] >= a && st[i] <= b)
                    {
                        if (found++ == 0) PrintTableHeader();
                        PrintTableRow(ids[i], st[i], ln[i], tm[i], GetDisciplineName(discIds, discNames, discCount, dc[i]), rs[i], pl[i], dt[i], dsq[i]);
                    }
            }
            Console.WriteLine($"Знайдено: {found}.");
        }

        static bool EditParticipantResult(string role, int[] ids, int[] st, string[] ln, string[] tm, int[] dc, string[] rs, string[] pl, DateTime[] dt, bool[] dsq, int count, int[] discIds, string[] discNames, bool[] discActive, int discCount)
        {
            if (!RequireAdmin(role) || count == 0) return false;
            int idx = FindIndexById(ids, count, ReadInt("Номер запису: ", 1, int.MaxValue));
            if (idx == -1) { Console.WriteLine("Не знайдено."); return false; }

            bool changed = false;
            Console.Write($"Прізвище [{ln[idx]}]: ");
            string s = Normalize(Console.ReadLine());
            if (s.Length >= 2 && s.Length <= 50 && IsValidContent(s, 1)) { ln[idx] = s; changed = true; }

            Console.Write($"Команда [{tm[idx]}]: ");
            s = Normalize(Console.ReadLine());
            if (s.Length >= 2 && s.Length <= 50 && IsValidContent(s, 2)) { tm[idx] = s; changed = true; }

            Console.Write($"Результат [{rs[idx]}]: ");
            s = Normalize(Console.ReadLine());
            if (s.Length > 0 && s.Length <= 18 && !s.Contains(";")) { rs[idx] = s; changed = true; }

            Console.Write($"Місце [{pl[idx]}]: ");
            s = Normalize(Console.ReadLine());
            if (s.Length > 0 && s.Length <= 8 && !s.Contains(";")) { pl[idx] = s; changed = true; }

            Console.WriteLine(changed ? "Оновлено." : "Без змін.");
            return changed;
        }

        static bool DeleteParticipantResult(string role, int[] ids, int[] st, string[] ln, string[] tm, int[] dc, string[] rs, string[] pl, DateTime[] dt, bool[] dsq, ref int count)
        {
            if (!RequireAdmin(role) || count == 0) return false;
            int idx = FindIndexById(ids, count, ReadInt("Номер запису для видалення: ", 1, int.MaxValue));
            if (idx == -1) { Console.WriteLine("Не знайдено."); return false; }
            for (int i = idx; i < count - 1; i++)
            {
                ids[i] = ids[i + 1]; st[i] = st[i + 1]; ln[i] = ln[i + 1]; tm[i] = tm[i + 1];
                dc[i] = dc[i + 1]; rs[i] = rs[i + 1]; pl[i] = pl[i + 1]; dt[i] = dt[i + 1]; dsq[i] = dsq[i + 1];
            }
            count--;
            Console.WriteLine($"Видалено. Залишилося: {count}.");
            return true;
        }

        static void RunPivotTable(int[] dc, string[] pl, bool[] dsq, DateTime[] dt, int count, int[] discIds, string[] discNames, int discCount)
        {
            if (discCount == 0 || count == 0) { Console.WriteLine("Недостатньо даних."); return; }
            Console.Write("1 - Кількість записів | 2 - Сума медалей (1–3): ");
            bool medals = Normalize(Console.ReadLine()) == "2";
            int[,] grid = new int[discCount, 12];
            for (int k = 0; k < count; k++)
            {
                int r = FindIndexById(discIds, discCount, dc[k]), c = dt[k].Month - 1;
                if (r >= 0 && (!medals || (!dsq[k] && (pl[k] == "1" || pl[k] == "2" || pl[k] == "3")))) grid[r, c]++;
            }

            string[] m = { "Січ", "Лют", "Бер", "Кві", "Тра", "Чер", "Лип", "Сер", "Вер", "Жов", "Лис", "Гру" };
            int[] colSum = new int[12];
            int totalR = 0, totalC = 0;
            Console.Write($"{"Дисципліна",-20}");
            for (int j = 0; j < 12; j++) Console.Write($"{m[j],5}");
            Console.WriteLine($"{"Разом",7}");

            for (int i = 0; i < discCount; i++)
            {
                int rowSum = 0;
                Console.Write(Fit(discNames[i], 20));
                for (int j = 0; j < 12; j++) { rowSum += grid[i, j]; colSum[j] += grid[i, j]; Console.Write($"{grid[i, j],5}"); }
                totalR += rowSum;
                Console.WriteLine($"{rowSum,7}");
            }
            Console.Write($"{"Разом по місяцях",-20}");
            for (int j = 0; j < 12; j++) { totalC += colSum[j]; Console.Write($"{colSum[j],5}"); }
            Console.WriteLine($"{totalR,7}\nПеревірка: сума рядків = {totalR}, сума стовпців = {totalC}.");
        }

        static void ShowSummary(int[] ids, int[] st, string[] pl, bool[] dsq, int count)
        {
            if (count == 0) { Console.WriteLine("Сховище порожнє."); return; }
            int maxS = st[0], maxId = ids[0], minS = st[0], minId = ids[0], medals = 0;
            long sum = 0;
            for (int i = 0; i < count; i++)
            {
                sum += st[i];
                if (st[i] > maxS) { maxS = st[i]; maxId = ids[i]; }
                if (st[i] < minS) { minS = st[i]; minId = ids[i]; }
                if (!dsq[i] && (pl[i] == "1" || pl[i] == "2" || pl[i] == "3")) medals++;
            }
            Console.WriteLine($"Записів: {count} | Медалей (1–3): {medals} | Макс. старт: {maxS} (№{maxId}) | Мін. старт: {minS} (№{minId}) | Середній: {(double)sum / count:F2}");
        }

        static void SeedSampleResults(int[] ids, int[] st, string[] ln, string[] tm, int[] dc, string[] rs, string[] pl, DateTime[] dt, bool[] dsq, ref int count, ref int nextId, int cap)
        {
            int[] sSt = { 101, 108, 215, 224, 309, 317 };
            string[] sLn = { "Коваленко", "Пилип'юк", "Петренко-Ковальський", "Ткаченко", "Шевченко", "Кравчук" };
            string[] sTm = { "Олімп", "Спартак-Київ", "Олімпійський резерв України", "Динамо", "Спартак-Київ", "Динамо" };
            int[] sDc = { 1, 1, 2, 2, 3, 5 };
            string[] sRs = { "00:10.82", "00:11.05", "8.12 м", "7.94 м", "00:48.30", "00:42.15" };
            string[] sPl = { "1", "2", "1", "3", "2", "—" };
            DateTime[] sDt = { new DateTime(2026, 5, 10), new DateTime(2026, 6, 10), new DateTime(2026, 5, 11), new DateTime(2026, 7, 11), new DateTime(2026, 6, 12), new DateTime(2026, 7, 12) };
            bool[] sDsq = { false, false, false, false, false, true };

            for (int i = 0; i < sSt.Length && count < cap; i++)
            {
                ids[count] = nextId++; st[count] = sSt[i]; ln[count] = sLn[i]; tm[count] = sTm[i];
                dc[count] = sDc[i]; rs[count] = sRs[i]; pl[count] = sPl[i]; dt[count] = sDt[i]; dsq[count] = sDsq[i];
                count++;
            }
            Console.WriteLine($"Усього записів: {count}.");
        }

        static void ShowAbout()
        {
            Console.WriteLine("Тема 31. Спортивні змагання | Сутності: Користувач, Результат учасника (8 полів), Дисципліна.");
        }
    }
}
