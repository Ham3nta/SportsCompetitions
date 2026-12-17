using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace SportsCompetitions
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            const int UserCapacity = 50;
            int[] userIds = new int[UserCapacity];
            string[] logins = new string[UserCapacity];
            int[] hashes = new int[UserCapacity];
            string[] fullNames = new string[UserCapacity];
            string[] roles = new string[UserCapacity];
            bool[] userActive = new bool[UserCapacity];
            int userCount = 0;
            int nextUserId = 1;
            int currentUserIdx = -1;

            SeedDefaultAdmin(userIds, logins, hashes, fullNames, roles, userActive, ref userCount, ref nextUserId, UserCapacity);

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

            const int DiscCapacity = 20;
            int[] discIds = new int[DiscCapacity];
            string[] discNames = new string[DiscCapacity];
            bool[] discActive = new bool[DiscCapacity];
            int discCount = 0;
            int nextDiscId = 1;

            Console.WriteLine("=== Ініціалізація файлового сховища ===");
            Console.WriteLine($"Файл дисциплін:    {PathTo("disciplines.txt")}");
            Console.WriteLine($"Файл результатів:  {PathTo("records.txt")}");
            Console.WriteLine($"Файл користувачів: {PathTo("users.txt")}");

            LoadRecords(
                ids, startNumbers, lastNames, teams, disciplineCodes,
                resultsText, places, dates, disqualified,
                ref count, ref nextId, Capacity);
            Console.WriteLine();

            bool running = true;

            while (running)
            {
                if (currentUserIdx == -1)
                {
                    ShowAuthMenu();
                    string authChoice = Normalize(Console.ReadLine());
                    Console.WriteLine();

                    switch (authChoice)
                    {
                        case "1":
                            currentUserIdx = LoginUser(logins, hashes, userActive, userCount);
                            if (currentUserIdx != -1)
                            {
                                Console.WriteLine($"Вітаємо, {fullNames[currentUserIdx]} ({roles[currentUserIdx]})!");
                            }
                            Pause();
                            break;

                        case "2":
                            RegisterUser(
                                userIds, logins, hashes, fullNames, roles, userActive,
                                ref userCount, ref nextUserId, UserCapacity);
                            Pause();
                            break;

                        case "3":
                            RunSymbolCodeExperiment();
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

                    continue;
                }

                string currentRole = roles[currentUserIdx];
                ShowMenu(logins[currentUserIdx], currentRole);
                string choice = Normalize(Console.ReadLine());
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        PrintAllResults(
                            ids, startNumbers, lastNames, teams, disciplineCodes,
                            resultsText, places, dates, disqualified, count,
                            discIds, discNames, discCount);
                        Pause();
                        break;

                    case "2":
                        AddParticipantResult(
                            currentRole,
                            ids, startNumbers, lastNames, teams, disciplineCodes,
                            resultsText, places, dates, disqualified,
                            ref count, ref nextId, Capacity,
                            discIds, discNames, discActive, discCount);
                        Pause();
                        break;

                    case "3":
                        SearchResultsMenu(
                            ids, startNumbers, lastNames, teams, disciplineCodes,
                            resultsText, places, dates, disqualified, count,
                            discIds, discNames, discCount);
                        Pause();
                        break;

                    case "4":
                        EditParticipantResult(
                            currentRole,
                            ids, startNumbers, lastNames, teams, disciplineCodes,
                            resultsText, places, dates, disqualified, count,
                            discIds, discNames, discActive, discCount);
                        Pause();
                        break;

                    case "5":
                        DeleteParticipantResult(
                            currentRole,
                            ids, startNumbers, lastNames, teams, disciplineCodes,
                            resultsText, places, dates, disqualified, ref count);
                        Pause();
                        break;

                    case "6":
                        RunPivotTable(
                            disciplineCodes, places, disqualified, dates, count,
                            discIds, discNames, discCount);
                        Pause();
                        break;

                    case "7":
                        if (!RequireAdmin(currentRole))
                        {
                            Pause();
                            break;
                        }
                        SaveRecords(
                            ids, startNumbers, lastNames, teams, disciplineCodes,
                            resultsText, places, dates, disqualified, count);
                        Pause();
                        break;

                    case "8":
                        if (!RequireAdmin(currentRole))
                        {
                            Pause();
                            break;
                        }
                        LoadRecords(
                            ids, startNumbers, lastNames, teams, disciplineCodes,
                            resultsText, places, dates, disqualified,
                            ref count, ref nextId, Capacity);
                        Pause();
                        break;

                    case "9":
                        ManageDisciplinesMenu(
                            currentRole,
                            discIds, discNames, discActive,
                            ref discCount, ref nextDiscId, DiscCapacity);
                        Pause();
                        break;

                    case "10":
                        if (!RequireAdmin(currentRole))
                        {
                            Pause();
                            break;
                        }
                        if (discCount == 0)
                        {
                            SeedSampleDisciplines(
                                discIds, discNames, discActive,
                                ref discCount, ref nextDiscId, DiscCapacity);
                        }
                        SeedSampleResults(
                            ids, startNumbers, lastNames, teams, disciplineCodes,
                            resultsText, places, dates, disqualified,
                            ref count, ref nextId, Capacity);
                        Pause();
                        break;

                    case "11":
                        ShowSummary(ids, startNumbers, places, disqualified, count);
                        Pause();
                        break;

                    case "12":
                        ShowAbout();
                        Pause();
                        break;

                    case "13":
                        RunSymbolCodeExperiment();
                        Pause();
                        break;

                    case "14":
                        ChangePassword(hashes, currentUserIdx);
                        Pause();
                        break;

                    case "15":
                        Console.WriteLine($"Ви вийшли з облікового запису {logins[currentUserIdx]}.");
                        currentUserIdx = -1;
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

        static string PathTo(string name)
        {
            return Path.Combine(AppContext.BaseDirectory, name);
        }

        static string RecordToLine(
            int id, int startNumber, string lastName, string team, int disciplineCode,
            string resultText, string place, DateTime date, bool isDisqualified)
        {
            return id.ToString(CultureInfo.InvariantCulture) + ";"
                + startNumber.ToString(CultureInfo.InvariantCulture) + ";"
                + lastName + ";"
                + team + ";"
                + disciplineCode.ToString(CultureInfo.InvariantCulture) + ";"
                + resultText + ";"
                + place + ";"
                + date.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture) + ";"
                + (isDisqualified ? "1" : "0");
        }

        static bool SaveRecords(
            int[] ids, int[] startNumbers, string[] lastNames, string[] teams, int[] disciplineCodes,
            string[] resultsText, string[] places, DateTime[] dates, bool[] disqualified, int count)
        {
            string path = PathTo("records.txt");
            string[] lines = new string[count];

            for (int i = 0; i < count; i++)
            {
                lines[i] = RecordToLine(
                    ids[i], startNumbers[i], lastNames[i], teams[i], disciplineCodes[i],
                    resultsText[i], places[i], dates[i], disqualified[i]);
            }

            try
            {
                File.WriteAllLines(path, lines, Encoding.UTF8);
                Console.WriteLine($"Збережено записів результатів: {count}.");
                return true;
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося зберегти записи: {e.Message}");
                return false;
            }
        }

        static void LoadRecords(
            int[] ids, int[] startNumbers, string[] lastNames, string[] teams, int[] disciplineCodes,
            string[] resultsText, string[] places, DateTime[] dates, bool[] disqualified,
            ref int count, ref int nextId, int capacity)
        {
            string path = PathTo("records.txt");

            if (!File.Exists(path))
            {
                Console.WriteLine("Файл результатів не знайдено, починаємо з порожнього сховища.");
                return;
            }

            string[] lines;
            try
            {
                lines = File.ReadAllLines(path, Encoding.UTF8);
            }
            catch (IOException e)
            {
                Console.WriteLine($"Помилка читання файлу результатів: {e.Message}");
                return;
            }

            count = 0;
            int maxId = 0;
            int skipped = 0;

            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0)
                {
                    continue;
                }

                if (count == capacity)
                {
                    Console.WriteLine($"Увага: досягнуто ліміт сховища ({capacity} записів), решту рядків пропущено.");
                    break;
                }

                string[] parts = lines[i].Split(';');
                if (parts.Length != 9)
                {
                    skipped++;
                    continue;
                }

                if (!int.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int id) || id <= 0)
                {
                    skipped++;
                    continue;
                }

                if (!int.TryParse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out int startNumber) || startNumber < 1 || startNumber > 9999)
                {
                    skipped++;
                    continue;
                }

                if (!int.TryParse(parts[4], NumberStyles.Integer, CultureInfo.InvariantCulture, out int disciplineCode) || disciplineCode < 1)
                {
                    skipped++;
                    continue;
                }

                if (!DateTime.TryParseExact(parts[7], "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
                {
                    skipped++;
                    continue;
                }

                bool isDsq;
                if (parts[8] == "1" || parts[8].ToLower() == "true")
                {
                    isDsq = true;
                }
                else if (parts[8] == "0" || parts[8].ToLower() == "false")
                {
                    isDsq = false;
                }
                else
                {
                    skipped++;
                    continue;
                }

                string lastName = Normalize(parts[2]);
                string team = Normalize(parts[3]);
                string resultText = Normalize(parts[5]);
                string place = Normalize(parts[6]);

                if (lastName.Length == 0 || team.Length == 0 || resultText.Length == 0 || place.Length == 0)
                {
                    skipped++;
                    continue;
                }

                ids[count] = id;
                startNumbers[count] = startNumber;
                lastNames[count] = lastName;
                teams[count] = team;
                disciplineCodes[count] = disciplineCode;
                resultsText[count] = resultText;
                places[count] = place;
                dates[count] = date;
                disqualified[count] = isDsq;

                count++;
                if (id > maxId)
                {
                    maxId = id;
                }
            }

            nextId = maxId + 1;
            Console.WriteLine($"Завантажено записів результатів: {count} (пропущено битих рядків: {skipped}).");
        }

        static bool IsAdmin(string role)
        {
            return role == "адміністратор";
        }

        static bool RequireAdmin(string role)
        {
            if (!IsAdmin(role))
            {
                Console.WriteLine("Відмова в доступі: ця дія дозволена лише адміністратору.");
                return false;
            }
            return true;
        }

        static void ShowAuthMenu()
        {
            Console.WriteLine("=== Спортивні змагання (Авторизація) ===");
            Console.WriteLine("1 - Увійти в систему");
            Console.WriteLine("2 - Зареєструватися");
            Console.WriteLine("3 - Дослід із кодами символів (ASCII, Unicode, UTF-8)");
            Console.WriteLine("0 - Вихід");
            Console.Write("Ваш вибір: ");
        }

        static void ShowMenu(string currentLogin, string currentRole)
        {
            Console.WriteLine("=== Спортивні змагання ===");
            Console.WriteLine($"Користувач: {currentLogin} | Роль: {currentRole}");
            Console.WriteLine("1  - Показати всі записи");
            if (IsAdmin(currentRole))
            {
                Console.WriteLine("2  - Додати запис (результат учасника)");
            }
            Console.WriteLine("3  - Знайти за умовою (багатопольний пошук або діапазон)");
            if (IsAdmin(currentRole))
            {
                Console.WriteLine("4  - Змінити запис за номером");
                Console.WriteLine("5  - Видалити запис за номером");
            }
            Console.WriteLine("6  - Зведена таблиця (дисципліни x місяці)");
            if (IsAdmin(currentRole))
            {
                Console.WriteLine("7  - Зберегти дані у файл");
                Console.WriteLine("8  - Завантажити дані з файлу");
                Console.WriteLine("9  - Довідник дисциплін (додати / переглянути / вимкнути)");
                Console.WriteLine("10 - Заповнити сховище тестовими даними");
            }
            Console.WriteLine("11 - Підсумки (статистика за один прохід)");
            Console.WriteLine("12 - Довідка про застосунок");
            Console.WriteLine("13 - Дослід із кодами символів (ASCII, Unicode, UTF-8)");
            Console.WriteLine("14 - Змінити пароль");
            Console.WriteLine("15 - Вийти з облікового запису");
            Console.WriteLine("0  - Вихід із програми");
            Console.Write("Ваш вибір: ");
        }

        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу для продовження...");
            Console.ReadKey(true);
            Console.Clear();
        }

        static int PasswordHash(string password)
        {
            int hash = 7;
            for (int i = 0; i < password.Length; i++)
            {
                hash = hash * 31 + (int)password[i];
            }
            return hash;
        }

        static string ReadPassword(string prompt)
        {
            Console.Write(prompt);
            string password = "";

            while (true)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);

                if (key.Key == ConsoleKey.Enter)
                {
                    Console.WriteLine();
                    return password;
                }

                if (key.Key == ConsoleKey.Backspace)
                {
                    if (password.Length > 0)
                    {
                        password = password.Substring(0, password.Length - 1);
                        Console.Write("\b \b");
                    }
                    continue;
                }

                if (!char.IsControl(key.KeyChar))
                {
                    password += key.KeyChar;
                    Console.Write("*");
                }
            }
        }

        static void SeedDefaultAdmin(
            int[] userIds, string[] logins, int[] hashes, string[] fullNames,
            string[] roles, bool[] userActive, ref int userCount, ref int nextUserId, int capacity)
        {
            if (userCount == 0 && capacity > 0)
            {
                userIds[0] = nextUserId++;
                logins[0] = "admin";
                hashes[0] = PasswordHash("admin123");
                fullNames[0] = "Головний суддя змагань";
                roles[0] = "адміністратор";
                userActive[0] = true;
                userCount = 1;
            }
        }

        static string ReadLogin(string prompt, int minLen, int maxLen)
        {
            while (true)
            {
                Console.Write(prompt);
                string login = Normalize(Console.ReadLine());

                if (login.Length < minLen || login.Length > maxLen)
                {
                    Console.WriteLine($"Помилка: логін має містити від {minLen} до {maxLen} символів.");
                    continue;
                }

                if (login.Contains(" "))
                {
                    Console.WriteLine("Помилка: логін не може містити пробіли.");
                    continue;
                }

                return login;
            }
        }

        static bool RegisterUser(
            int[] userIds, string[] logins, int[] hashes, string[] fullNames,
            string[] roles, bool[] userActive, ref int userCount, ref int nextUserId, int capacity)
        {
            if (userCount == capacity)
            {
                Console.WriteLine("Помилка: сховище користувачів заповнене.");
                return false;
            }

            Console.WriteLine("=== Реєстрація нового користувача ===");
            string login = ReadLogin("Логін (3 - 20 символів, без пробілів): ", 3, 20);

            for (int i = 0; i < userCount; i++)
            {
                if (logins[i].ToLower() == login.ToLower())
                {
                    Console.WriteLine("Помилка: такий логін уже зайнятий.");
                    return false;
                }
            }

            string password = ReadPassword("Пароль (щонайменше 4 символи): ");
            if (password.Length < 4)
            {
                Console.WriteLine("Помилка: пароль закороткий (потрібно мінімум 4 символи).");
                return false;
            }

            string fullName = ReadPersonName("Прізвище та ім'я користувача: ", 40);

            userIds[userCount] = nextUserId++;
            logins[userCount] = login;
            hashes[userCount] = PasswordHash(password);
            fullNames[userCount] = fullName;
            roles[userCount] = "користувач";
            userActive[userCount] = true;
            userCount++;

            Console.WriteLine($"Користувача «{login}» успішно зареєстровано з роллю «користувач».");
            return true;
        }

        static int LoginUser(string[] logins, int[] hashes, bool[] userActive, int userCount)
        {
            Console.WriteLine("=== Вхід у систему ===");
            string login = ReadLogin("Логін: ", 1, 20);
            string password = ReadPassword("Пароль: ");
            int inputHash = PasswordHash(password);

            for (int i = 0; i < userCount; i++)
            {
                if (logins[i].ToLower() == login.ToLower() && hashes[i] == inputHash && userActive[i])
                {
                    return i;
                }
            }

            Console.WriteLine("Помилка: неправильний логін або пароль.");
            return -1;
        }

        static void ChangePassword(int[] hashes, int currentUserIdx)
        {
            Console.WriteLine("=== Зміна пароля ===");
            string currentPassword = ReadPassword("Введіть поточний пароль: ");

            if (PasswordHash(currentPassword) != hashes[currentUserIdx])
            {
                Console.WriteLine("Помилка: поточний пароль введено неправильно.");
                return;
            }

            string newPassword = ReadPassword("Введіть новий пароль (мінімум 4 символи): ");
            if (newPassword.Length < 4)
            {
                Console.WriteLine("Помилка: новий пароль закороткий (потрібно щонайменше 4 символи).");
                return;
            }

            string confirmPassword = ReadPassword("Повторіть новий пароль: ");
            if (newPassword != confirmPassword)
            {
                Console.WriteLine("Помилка: введені паролі не збігаються. Зміну скасовано.");
                return;
            }

            hashes[currentUserIdx] = PasswordHash(newPassword);
            Console.WriteLine("Пароль успішно змінено.");
        }

        static void RunSymbolCodeExperiment()
        {
            Console.WriteLine("=== Дослід із кодами символів (Unicode та UTF-8) ===");
            Console.Write("Введіть рядок для аналізу (або натисніть Enter для прикладу): ");
            string text = Console.ReadLine();

            if (string.IsNullOrEmpty(text))
            {
                text = "Run №1 — Біг 🏅";
            }

            Console.WriteLine($"\nАналіз рядка: «{text}»");
            Console.WriteLine($"{"Елемент",-10} {"Код Unicode",14} {"Байт у UTF-8",15}");
            Console.WriteLine(new string('-', 42));

            TextElementEnumerator enumerator = StringInfo.GetTextElementEnumerator(text);
            while (enumerator.MoveNext())
            {
                string element = enumerator.GetTextElement();
                int codePoint = char.ConvertToUtf32(element, 0);
                int utf8Bytes = Encoding.UTF8.GetByteCount(element);
                Console.WriteLine($"{element,-10} {codePoint,14} {utf8Bytes,15}");
            }

            Console.WriteLine(new string('-', 42));
            Console.WriteLine($"Довжина у символах (Length / UTF-16): {text.Length}");
            Console.WriteLine($"Загальний обсяг у байтах (UTF-8): {Encoding.UTF8.GetByteCount(text)}");
        }

        static string Normalize(string input)
        {
            if (input == null)
            {
                return "";
            }

            string result = input.Trim();
            while (result.Contains("  "))
            {
                result = result.Replace("  ", " ");
            }

            return result;
        }

        static string Fit(string value, int width)
        {
            if (value == null)
            {
                value = "";
            }

            if (value.Length <= width)
            {
                return value.PadRight(width);
            }

            return value.Substring(0, width - 1) + "…";
        }

        static bool LooksLikePersonName(string value)
        {
            if (value.Length < 2)
            {
                return false;
            }

            int letterCount = 0;
            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i];
                if (char.IsLetter(c))
                {
                    letterCount++;
                }
                else if (c != ' ' && c != '-' && c != '\'')
                {
                    return false;
                }
            }

            return letterCount >= 2;
        }

        static bool LooksLikeTitle(string value)
        {
            if (value.Length < 2)
            {
                return false;
            }

            int letterCount = 0;
            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i];
                if (char.IsLetter(c))
                {
                    letterCount++;
                }
                else if (!char.IsDigit(c) && c != ' ' && c != '-' && c != '\'' && c != '«' && c != '»' && c != '"')
                {
                    return false;
                }
            }

            return letterCount >= 2;
        }

        static string ReadPersonName(string prompt, int maxLength)
        {
            while (true)
            {
                Console.Write(prompt);
                string value = Normalize(Console.ReadLine());

                if (value.Length < 2)
                {
                    Console.WriteLine("Помилка: прізвище має містити щонайменше 2 символи.");
                    continue;
                }

                if (value.Length > maxLength)
                {
                    Console.WriteLine($"Помилка: максимальна довжина — {maxLength} символів.");
                    continue;
                }

                if (!LooksLikePersonName(value))
                {
                    Console.WriteLine("Помилка: прізвище може містити лише літери, пробіли, дефіси й апострофи (щонайменше 2 літери).");
                    continue;
                }

                return value;
            }
        }

        static string ReadTitleText(string prompt, int maxLength)
        {
            while (true)
            {
                Console.Write(prompt);
                string value = Normalize(Console.ReadLine());

                if (value.Length < 2)
                {
                    Console.WriteLine("Помилка: назва має містити щонайменше 2 символи.");
                    continue;
                }

                if (value.Length > maxLength)
                {
                    Console.WriteLine($"Помилка: максимальна довжина — {maxLength} символів.");
                    continue;
                }

                if (!LooksLikeTitle(value))
                {
                    Console.WriteLine("Помилка: назва має містити щонайменше 2 літери та не містити службових символів.");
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
                string input = Normalize(Console.ReadLine());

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

        static string ReadNonEmptyText(string prompt, int maxLength)
        {
            while (true)
            {
                Console.Write(prompt);
                string value = Normalize(Console.ReadLine());

                if (value.Length == 0)
                {
                    Console.WriteLine("Помилка: рядок не може бути порожнім. Спробуйте ще раз.");
                    continue;
                }

                if (value.Length > maxLength)
                {
                    Console.WriteLine($"Помилка: максимальна довжина — {maxLength} символів. Спробуйте ще раз.");
                    continue;
                }

                if (value.Contains(";"))
                {
                    Console.WriteLine("Помилка: символ «;» заборонений у текстових полях.");
                    continue;
                }

                return value;
            }
        }

        static DateTime ReadDate(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Normalize(Console.ReadLine());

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
                string normalized = Normalize(Console.ReadLine()).ToLower();

                if (normalized == "так" || normalized == "т" || normalized == "yes" || normalized == "y")
                {
                    return true;
                }
                if (normalized == "ні" || normalized == "н" || normalized == "no" || normalized == "n")
                {
                    return false;
                }

                Console.WriteLine("Помилка: введіть «так» або «ні».");
            }
        }

        static int FindDisciplineIndex(int[] discIds, int discCount, int code)
        {
            for (int i = 0; i < discCount; i++)
            {
                if (discIds[i] == code)
                {
                    return i;
                }
            }
            return -1;
        }

        static string GetDisciplineName(int[] discIds, string[] discNames, int discCount, int code)
        {
            for (int i = 0; i < discCount; i++)
            {
                if (discIds[i] == code)
                {
                    return discNames[i];
                }
            }
            return "(невідома)";
        }

        static int CountActiveDisciplines(bool[] discActive, int discCount)
        {
            int active = 0;
            for (int i = 0; i < discCount; i++)
            {
                if (discActive[i])
                {
                    active++;
                }
            }
            return active;
        }

        static int SelectActiveDisciplineCode(int[] discIds, string[] discNames, bool[] discActive, int discCount)
        {
            Console.WriteLine("Доступні активні дисципліни:");
            for (int i = 0; i < discCount; i++)
            {
                if (discActive[i])
                {
                    Console.WriteLine($"  {discIds[i]} - {discNames[i]}");
                }
            }

            while (true)
            {
                int code = ReadInt("Оберіть код дисципліни зі списку вище: ", 1, int.MaxValue);
                int idx = FindDisciplineIndex(discIds, discCount, code);

                if (idx == -1)
                {
                    Console.WriteLine("Помилка: дисципліни з таким кодом не існує.");
                    continue;
                }

                if (!discActive[idx])
                {
                    Console.WriteLine($"Помилка: дисципліна «{discNames[idx]}» вимкнена і недоступна для вибору.");
                    continue;
                }

                return code;
            }
        }

        static int[,] BuildPivotGrid(
            int[] disciplineCodes, string[] places, bool[] disqualified, DateTime[] dates,
            int count, int[] discIds, int discCount, bool sumMedalsMode)
        {
            int[,] grid = new int[discCount, 12];

            for (int k = 0; k < count; k++)
            {
                int row = FindDisciplineIndex(discIds, discCount, disciplineCodes[k]);
                int col = dates[k].Month - 1;

                if (row >= 0 && col >= 0 && col < 12)
                {
                    if (!sumMedalsMode)
                    {
                        grid[row, col]++;
                    }
                    else if (!disqualified[k])
                    {
                        string p = places[k].Trim();
                        if (p == "1" || p == "2" || p == "3")
                        {
                            grid[row, col]++;
                        }
                    }
                }
            }

            return grid;
        }

        static void PrintPivotTable(int[,] grid, string[] discNames, string modeTitle)
        {
            int rows = grid.GetLength(0);
            int cols = grid.GetLength(1);
            string[] months = { "Січ", "Лют", "Бер", "Кві", "Тра", "Чер", "Лип", "Сер", "Вер", "Жов", "Лис", "Гру" };

            int[] colTotals = new int[cols];
            int sumOfRowTotals = 0;

            Console.WriteLine($"=== Зведена таблиця ({modeTitle}) ===\n");

            Console.Write($"{"Дисципліна",-20}");
            for (int j = 0; j < cols; j++)
            {
                Console.Write($"{months[j],5}");
            }
            Console.WriteLine($"{"Разом",8}");
            Console.WriteLine(new string('-', 20 + cols * 5 + 8));

            for (int i = 0; i < rows; i++)
            {
                int rowTotal = 0;
                Console.Write($"{Fit(discNames[i], 20)}");

                for (int j = 0; j < cols; j++)
                {
                    int val = grid[i, j];
                    rowTotal += val;
                    colTotals[j] += val;
                    Console.Write($"{val,5}");
                }

                sumOfRowTotals += rowTotal;
                Console.WriteLine($"{rowTotal,8}");
            }

            Console.WriteLine(new string('-', 20 + cols * 5 + 8));

            int sumOfColTotals = 0;
            Console.Write($"{"Разом по місяцях",-20}");
            for (int j = 0; j < cols; j++)
            {
                sumOfColTotals += colTotals[j];
                Console.Write($"{colTotals[j],5}");
            }
            Console.WriteLine($"{sumOfRowTotals,8}");

            Console.WriteLine($"\nПеревірка підсумків: сума по рядках = {sumOfRowTotals}, сума по стовпцях = {sumOfColTotals} (значення збігаються).");
        }

        static void RunPivotTable(
            int[] disciplineCodes, string[] places, bool[] disqualified, DateTime[] dates,
            int count, int[] discIds, string[] discNames, int discCount)
        {
            if (discCount == 0)
            {
                Console.WriteLine("Довідник дисциплін порожній. Неможливо побудувати зведену таблицю.");
                return;
            }

            if (count == 0)
            {
                Console.WriteLine("Сховище записів порожнє. Немає даних для зведеної таблиці.");
                return;
            }

            Console.WriteLine("=== Режим зведеної таблиці (Дисципліни x Місяці) ===");
            Console.WriteLine("1 - Кількість записів (учасників)");
            Console.WriteLine("2 - Сума медалей (дійсні призові місця 1–3)");
            Console.Write("Оберіть режим відображення: ");
            string mode = Normalize(Console.ReadLine());
            Console.WriteLine();

            if (mode == "1")
            {
                int[,] grid = BuildPivotGrid(disciplineCodes, places, disqualified, dates, count, discIds, discCount, false);
                PrintPivotTable(grid, discNames, "кількість записів");
            }
            else if (mode == "2")
            {
                int[,] grid = BuildPivotGrid(disciplineCodes, places, disqualified, dates, count, discIds, discCount, true);
                PrintPivotTable(grid, discNames, "сума медалей за призові місця 1–3");
            }
            else
            {
                Console.WriteLine("Помилка: невідомий режим зведеної таблиці.");
            }
        }

        static void PrintAllDisciplines(int[] discIds, string[] discNames, bool[] discActive, int discCount)
        {
            if (discCount == 0)
            {
                Console.WriteLine("Довідник дисциплін порожній.");
                return;
            }

            Console.WriteLine("=== Довідник дисциплін ===");
            Console.WriteLine($"{"Код",5} {"Назва дисципліни",-24} {"Стан",12}");
            Console.WriteLine(new string('-', 43));

            for (int i = 0; i < discCount; i++)
            {
                string status = discActive[i] ? "активна" : "вимкнена";
                Console.WriteLine($"{discIds[i],5} {Fit(discNames[i], 24)} {status,12}");
            }
        }

        static void AddDiscipline(
            int[] discIds, string[] discNames, bool[] discActive,
            ref int discCount, ref int nextDiscId, int discCapacity)
        {
            if (discCount == discCapacity)
            {
                Console.WriteLine("Помилка: довідник дисциплін заповнений.");
                return;
            }

            string name = ReadTitleText("Введіть назву нової дисципліни: ", 60);

            for (int i = 0; i < discCount; i++)
            {
                if (discNames[i].ToLower() == name.ToLower())
                {
                    Console.WriteLine($"Помилка: дисципліна «{discNames[i]}» уже існує в довіднику (код {discIds[i]}).");
                    return;
                }
            }

            discIds[discCount] = nextDiscId;
            discNames[discCount] = name;
            discActive[discCount] = true;

            discCount++;
            nextDiscId++;

            Console.WriteLine($"Дисципліну «{name}» додано під кодом {discIds[discCount - 1]}.");
        }

        static void DeactivateDiscipline(int[] discIds, string[] discNames, bool[] discActive, int discCount)
        {
            if (discCount == 0)
            {
                Console.WriteLine("Довідник порожній. Немає позицій для вимкнення.");
                return;
            }

            PrintAllDisciplines(discIds, discNames, discActive, discCount);
            int code = ReadInt("\nВведіть код дисципліни для вимкнення: ", 1, int.MaxValue);
            int index = FindDisciplineIndex(discIds, discCount, code);

            if (index == -1)
            {
                Console.WriteLine($"Дисципліни з кодом {code} не знайдено.");
                return;
            }

            if (!discActive[index])
            {
                Console.WriteLine($"Дисципліна «{discNames[index]}» уже вимкнена.");
                return;
            }

            discActive[index] = false;
            Console.WriteLine($"Дисципліну «{discNames[index]}» (код {code}) вимкнено. Старі записи збережуть її назву.");
        }

        static void SeedSampleDisciplines(
            int[] discIds, string[] discNames, bool[] discActive,
            ref int discCount, ref int nextDiscId, int discCapacity)
        {
            string[] defaults =
            {
                "Біг 100 м",
                "Стрибки у довжину",
                "Біг 400 м",
                "Метання списа",
                "Естафета 4х100 м з перешкодами (фінал)"
            };
            int added = 0;

            for (int i = 0; i < defaults.Length; i++)
            {
                if (discCount == discCapacity)
                {
                    break;
                }

                bool exists = false;
                for (int j = 0; j < discCount; j++)
                {
                    if (discNames[j].ToLower() == defaults[i].ToLower())
                    {
                        exists = true;
                        break;
                    }
                }

                if (!exists)
                {
                    discIds[discCount] = nextDiscId;
                    discNames[discCount] = defaults[i];
                    discActive[discCount] = true;
                    discCount++;
                    nextDiscId++;
                    added++;
                }
            }

            Console.WriteLine($"Додано стандартних дисциплін: {added}. Усього у довіднику: {discCount}.");
        }

        static void ManageDisciplinesMenu(
            string currentRole,
            int[] discIds, string[] discNames, bool[] discActive,
            ref int discCount, ref int nextDiscId, int discCapacity)
        {
            if (!RequireAdmin(currentRole))
            {
                return;
            }

            Console.WriteLine("=== Керування довідником дисциплін ===");
            Console.WriteLine("1 - Показати всі дисципліни");
            Console.WriteLine("2 - Додати нову дисципліну");
            Console.WriteLine("3 - Вимкнути дисципліну (замість видалення)");
            Console.WriteLine("4 - Заповнити довідник 5 базовими дисциплінами");
            Console.Write("Ваш вибір: ");
            string subChoice = Normalize(Console.ReadLine());
            Console.WriteLine();

            switch (subChoice)
            {
                case "1":
                    PrintAllDisciplines(discIds, discNames, discActive, discCount);
                    break;
                case "2":
                    AddDiscipline(discIds, discNames, discActive, ref discCount, ref nextDiscId, discCapacity);
                    break;
                case "3":
                    DeactivateDiscipline(discIds, discNames, discActive, discCount);
                    break;
                case "4":
                    SeedSampleDisciplines(discIds, discNames, discActive, ref discCount, ref nextDiscId, discCapacity);
                    break;
                default:
                    Console.WriteLine("Помилка: невідома дія довідника.");
                    break;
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
                $"{"№",4} {"Старт",6} {"Прізвище",-15} {"Команда",-15} {"Дисципліна",-20} {"Результат",-12} {"Місце",-6} {"Дата",-11} {"Дискв.",6}");
            Console.WriteLine(new string('-', 104));
        }

        static void PrintTableRow(
            int id, int startNumber, string lastName, string team, string disciplineName,
            string resultText, string place, DateTime date, bool isDisqualified)
        {
            string dsqMark = isDisqualified ? "так" : "ні";
            Console.WriteLine(
                $"{id,4} {startNumber,6} {Fit(lastName, 15)} {Fit(team, 15)} {Fit(disciplineName, 20)} {Fit(resultText, 12)} {Fit(place, 6)} {date:dd.MM.yyyy} {dsqMark,6}");
        }

        static bool MatchesText(string source, string query, bool startsWithOnly)
        {
            if (startsWithOnly)
            {
                return source.StartsWith(query, StringComparison.OrdinalIgnoreCase);
            }
            return source.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        static void SearchResultsMenu(
            int[] ids, int[] startNumbers, string[] lastNames, string[] teams, int[] disciplineCodes,
            string[] resultsText, string[] places, DateTime[] dates, bool[] disqualified, int count,
            int[] discIds, string[] discNames, int discCount)
        {
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє. Нічого шукати.");
                return;
            }

            Console.WriteLine("=== Пошук записів ===");
            Console.WriteLine("1 - За текстовим запитом (у всіх текстових полях запису)");
            Console.WriteLine("2 - За числовим діапазоном стартового номера");
            Console.Write("Оберіть режим пошуку: ");
            string mode = Normalize(Console.ReadLine());
            Console.WriteLine();

            if (mode == "1")
            {
                Console.WriteLine("Режим зіставлення:");
                Console.WriteLine("1 - Будь-де в рядку (IndexOf без регістру)");
                Console.WriteLine("2 - Тільки з початку значення (StartsWith без регістру)");
                Console.Write("Ваш вибір: ");
                string matchMode = Normalize(Console.ReadLine());

                if (matchMode != "1" && matchMode != "2")
                {
                    Console.WriteLine("Помилка: невідомий режим зіставлення.");
                    return;
                }

                bool startsWithOnly = matchMode == "2";

                Console.Write("Введіть пошуковий запит: ");
                string query = Normalize(Console.ReadLine());
                if (query.Length == 0)
                {
                    Console.WriteLine("Помилка: пошуковий запит порожній. Нічого шукати.");
                    return;
                }

                int foundCount = 0;
                for (int i = 0; i < count; i++)
                {
                    string dName = GetDisciplineName(discIds, discNames, discCount, disciplineCodes[i]);
                    string matchedFields = "";

                    if (MatchesText(lastNames[i], query, startsWithOnly))
                    {
                        matchedFields += "Прізвище";
                    }
                    if (MatchesText(teams[i], query, startsWithOnly))
                    {
                        matchedFields += (matchedFields.Length > 0 ? ", " : "") + "Команда";
                    }
                    if (MatchesText(dName, query, startsWithOnly))
                    {
                        matchedFields += (matchedFields.Length > 0 ? ", " : "") + "Дисципліна";
                    }
                    if (MatchesText(resultsText[i], query, startsWithOnly))
                    {
                        matchedFields += (matchedFields.Length > 0 ? ", " : "") + "Результат";
                    }
                    if (MatchesText(places[i], query, startsWithOnly))
                    {
                        matchedFields += (matchedFields.Length > 0 ? ", " : "") + "Місце";
                    }

                    if (matchedFields.Length > 0)
                    {
                        if (foundCount == 0)
                        {
                            string modeDesc = startsWithOnly ? "з початку значення" : "будь-де в рядку";
                            Console.WriteLine($"\nРезультати пошуку за запитом «{query}» ({modeDesc}):");
                            Console.WriteLine(
                                $"{"№",4} {"Старт",6} {"Прізвище",-15} {"Команда",-15} {"Дисципліна",-20} {"Результат",-12} {"Місце",-6} {"Дата",-11} {"Дискв.",6} | {"Збіг у полі"}");
                            Console.WriteLine(new string('-', 125));
                        }

                        string dsqMark = disqualified[i] ? "так" : "ні";
                        Console.WriteLine(
                            $"{ids[i],4} {startNumbers[i],6} {Fit(lastNames[i], 15)} {Fit(teams[i], 15)} {Fit(dName, 20)} {Fit(resultsText[i], 12)} {Fit(places[i], 6)} {dates[i]:dd.MM.yyyy} {dsqMark,6} | {matchedFields}");
                        foundCount++;
                    }
                }

                if (foundCount == 0)
                {
                    Console.WriteLine($"За запитом «{query}» нічого не знайдено.");
                }
                else
                {
                    Console.WriteLine(new string('-', 125));
                    Console.WriteLine($"Знайдено записів: {foundCount}.");
                }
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
                int foundCount = 0;
                for (int i = 0; i < count; i++)
                {
                    if (startNumbers[i] >= from && startNumbers[i] <= to)
                    {
                        if (foundCount == 0)
                        {
                            PrintTableHeader();
                        }
                        string dName = GetDisciplineName(discIds, discNames, discCount, disciplineCodes[i]);
                        PrintTableRow(
                            ids[i], startNumbers[i], lastNames[i], teams[i], dName,
                            resultsText[i], places[i], dates[i], disqualified[i]);
                        foundCount++;
                    }
                }
                Console.WriteLine(foundCount == 0 ? "Нічого не знайдено." : $"Знайдено записів: {foundCount}.");
            }
            else
            {
                Console.WriteLine("Помилка: невідомий режим пошуку.");
            }
        }

        static void EditParticipantResult(
            string currentRole,
            int[] ids, int[] startNumbers, string[] lastNames, string[] teams, int[] disciplineCodes,
            string[] resultsText, string[] places, DateTime[] dates, bool[] disqualified, int count,
            int[] discIds, string[] discNames, bool[] discActive, int discCount)
        {
            if (!RequireAdmin(currentRole))
            {
                return;
            }

            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє.");
                return;
            }

            int id = ReadInt("Введіть номер запису для редагування: ", 1, int.MaxValue);
            int index = FindIndexById(ids, count, id);
            if (index == -1)
            {
                Console.WriteLine($"Запису №{id} не існує.");
                return;
            }

            while (true)
            {
                Console.Write($"Прізвище [{lastNames[index]}]: ");
                string newName = Normalize(Console.ReadLine());
                if (newName.Length == 0)
                {
                    break;
                }
                if (newName.Length <= 50 && LooksLikePersonName(newName))
                {
                    lastNames[index] = newName;
                    break;
                }
                Console.WriteLine("Помилка: некоректне прізвище (тільки літери, пробіли, дефіси й апострофи, мін. 2 літери).");
            }

            while (true)
            {
                Console.Write($"Команда [{teams[index]}]: ");
                string newTeam = Normalize(Console.ReadLine());
                if (newTeam.Length == 0)
                {
                    break;
                }
                if (newTeam.Length <= 50 && LooksLikeTitle(newTeam))
                {
                    teams[index] = newTeam;
                    break;
                }
                Console.WriteLine("Помилка: некоректна назва команди (щонайменше 2 літери, без службових символів).");
            }

            string currentDiscName = GetDisciplineName(discIds, discNames, discCount, disciplineCodes[index]);
            Console.Write($"Змінити дисципліну [{currentDiscName}]? (так/ні або Enter — лишити): ");
            string changeDisc = Normalize(Console.ReadLine()).ToLower();
            if (changeDisc == "так")
            {
                if (CountActiveDisciplines(discActive, discCount) > 0)
                {
                    disciplineCodes[index] = SelectActiveDisciplineCode(discIds, discNames, discActive, discCount);
                }
                else
                {
                    Console.WriteLine("Немає активних дисциплін у довіднику.");
                }
            }

            Console.Write($"Результат [{resultsText[index]}]: ");
            string newRes = Normalize(Console.ReadLine());
            if (newRes.Length > 0 && newRes.Length <= 18 && !newRes.Contains(";"))
            {
                resultsText[index] = newRes;
            }

            Console.Write($"Місце [{places[index]}]: ");
            string newPlace = Normalize(Console.ReadLine());
            if (newPlace.Length > 0 && newPlace.Length <= 8 && !newPlace.Contains(";"))
            {
                places[index] = newPlace;
            }

            Console.WriteLine($"Запис №{ids[index]} оновлено.");
        }

        static void DeleteParticipantResult(
            string currentRole,
            int[] ids, int[] startNumbers, string[] lastNames, string[] teams, int[] disciplineCodes,
            string[] resultsText, string[] places, DateTime[] dates, bool[] disqualified, ref int count)
        {
            if (!RequireAdmin(currentRole))
            {
                return;
            }

            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє.");
                return;
            }

            int id = ReadInt("Введіть номер запису для видалення: ", 1, int.MaxValue);
            int index = FindIndexById(ids, count, id);
            if (index == -1)
            {
                Console.WriteLine($"Запису №{id} не існує.");
                return;
            }

            Console.Write($"Видалити запис №{id} ({lastNames[index]})? (так/ні): ");
            if (Normalize(Console.ReadLine()).ToLower() != "так")
            {
                Console.WriteLine("Скасовано.");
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
            Console.WriteLine($"Запис №{id} видалено. Залишилося: {count}.");
        }

        static void CalculateSummaryInOnePass(
            int[] ids, int[] startNumbers, string[] places, bool[] disqualified, int count,
            out int totalCount, out int totalMedals, out int maxStart, out int maxId,
            out int minStart, out int minId, out double avgStart)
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
                sumStart += startNumbers[i];
                if (startNumbers[i] > maxStart)
                {
                    maxStart = startNumbers[i];
                    maxId = ids[i];
                }
                if (startNumbers[i] < minStart)
                {
                    minStart = startNumbers[i];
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

        static void ShowSummary(int[] ids, int[] startNumbers, string[] places, bool[] disqualified, int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє.");
                return;
            }

            CalculateSummaryInOnePass(
                ids, startNumbers, places, disqualified, count,
                out int totalCount, out int totalMedals, out int maxStart, out int maxId,
                out int minStart, out int minId, out double avgStart);

            Console.WriteLine("=== Підсумки ===");
            Console.WriteLine($"Записів: {totalCount}");
            Console.WriteLine($"Медальний залік (дійсних місць 1–3): {totalMedals}");
            Console.WriteLine($"Макс. стартовий номер: {maxStart} (№{maxId})");
            Console.WriteLine($"Мін. стартовий номер: {minStart} (№{minId})");
            Console.WriteLine($"Середній стартовий номер: {avgStart:F2}");
        }

        static void AddParticipantResult(
            string currentRole,
            int[] ids, int[] startNumbers, string[] lastNames, string[] teams, int[] disciplineCodes,
            string[] resultsText, string[] places, DateTime[] dates, bool[] disqualified,
            ref int count, ref int nextId, int capacity,
            int[] discIds, string[] discNames, bool[] discActive, int discCount)
        {
            if (!RequireAdmin(currentRole))
            {
                return;
            }

            if (count == capacity)
            {
                Console.WriteLine("Сховище заповнене.");
                return;
            }

            if (CountActiveDisciplines(discActive, discCount) == 0)
            {
                Console.WriteLine("Помилка: у довіднику немає жодної активної дисципліни. Спочатку додайте дисципліну (пункт 9).");
                return;
            }

            Console.WriteLine("=== Додавання нового результату учасника ===");
            int startNumber = ReadInt("Стартовий номер (1 - 9999): ", 1, 9999);
            string lastName = ReadPersonName("Прізвище учасника: ", 50);
            string team = ReadTitleText("Команда: ", 50);
            int disciplineCode = SelectActiveDisciplineCode(discIds, discNames, discActive, discCount);
            string resultValue = ReadNonEmptyText("Час або результат: ", 18);
            string place = ReadNonEmptyText("Місце: ", 8);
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
            Console.WriteLine($"Додано запис №{ids[count - 1]}.");
        }

        static void SeedSampleResults(
            int[] ids, int[] startNumbers, string[] lastNames, string[] teams, int[] disciplineCodes,
            string[] resultsText, string[] places, DateTime[] dates, bool[] disqualified,
            ref int count, ref int nextId, int capacity)
        {
            int[] sampleStarts = { 101, 108, 215, 224, 309, 317 };
            string[] sampleNames =
            {
                "Коваленко",
                "Пилип'юк",
                "Петренко-Ковальський",
                "Ткаченко",
                "Шевченко",
                "Кравчук"
            };
            string[] sampleTeams =
            {
                "Олімп",
                "Спартак-Київ",
                "Олімпійський резерв України",
                "Динамо",
                "Спартак-Київ",
                "Динамо"
            };
            int[] sampleCodes = { 1, 1, 2, 2, 3, 5 };
            string[] sampleResults = { "00:10.82", "00:11.05", "8.12 м", "7.94 м", "00:48.30", "00:42.15" };
            string[] samplePlaces = { "1", "2", "1", "3", "2", "—" };
            DateTime[] sampleDates =
            {
                new DateTime(2026, 5, 10),
                new DateTime(2026, 6, 10),
                new DateTime(2026, 5, 11),
                new DateTime(2026, 7, 11),
                new DateTime(2026, 6, 12),
                new DateTime(2026, 7, 12)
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

            Console.WriteLine($"Додано {added} тестових записів.");
        }

        static void PrintAllResults(
            int[] ids, int[] startNumbers, string[] lastNames, string[] teams, int[] disciplineCodes,
            string[] resultsText, string[] places, DateTime[] dates, bool[] disqualified, int count,
            int[] discIds, string[] discNames, int discCount)
        {
            if (count == 0)
            {
                Console.WriteLine("Записів поки немає.");
                return;
            }

            PrintTableHeader();
            for (int i = 0; i < count; i++)
            {
                string dName = GetDisciplineName(discIds, discNames, discCount, disciplineCodes[i]);
                PrintTableRow(
                    ids[i], startNumbers[i], lastNames[i], teams[i], dName,
                    resultsText[i], places[i], dates[i], disqualified[i]);
            }
            Console.WriteLine(new string('-', 104));
            Console.WriteLine($"Записів у сховищі: {count}.");
        }

        static void ShowAbout()
        {
            Console.WriteLine("=== Довідка ===");
            Console.WriteLine("Тема проєкту: 31. Спортивні змагання");
            Console.WriteLine("Сутності: Користувач, Результат учасника, Дисципліна (довідник)");
            Console.WriteLine("Головна сутність: Результат учасника (Полів: 8)");
        }
    }
}
