using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace AutoSalon
{
    internal class Program
    {
        const int Capacity = 100;
        const int CatCapacity = 20;
        const int UserCapacity = 30;

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            // Паралельні масиви головної сутності «Автомобіль» (тема №16)
            int[] ids = new int[Capacity];
            string[] vins = new string[Capacity];
            string[] brands = new string[Capacity];
            int[] modelIds = new int[Capacity];
            int[] years = new int[Capacity];
            int[] mileages = new int[Capacity];
            string[] colors = new string[Capacity];
            double[] prices = new double[Capacity];
            bool[] isSold = new bool[Capacity];
            int count = 0;
            int nextId = 1;

            // Паралельні масиви довідника «Модель»
            int[] catIds = new int[CatCapacity];
            string[] catNames = new string[CatCapacity];
            bool[] catActive = new bool[CatCapacity];
            int catCount = 0;
            int nextCatId = 1;

            // Паралельні масиви сутності «Користувач»
            int[] userIds = new int[UserCapacity];
            string[] logins = new string[UserCapacity];
            int[] passwordHashes = new int[UserCapacity];
            string[] fullNames = new string[UserCapacity];
            string[] roles = new string[UserCapacity];
            bool[] userActive = new bool[UserCapacity];
            int userCount = 0;
            int nextUserId = 1;

            bool hasUnsavedChanges = false;
            int currentUserIndex = -1;

            // Виведення повних шляхів до файлів даних при запуску
            PrintDataPaths();

            // Автоматичне завантаження даних при запуску (довідник і користувачі перед записами авто)
            LoadAllData(
                ids, vins, brands, modelIds, years, mileages, colors, prices, isSold,
                ref count, ref nextId, Capacity,
                catIds, catNames, catActive, ref catCount, ref nextCatId, CatCapacity,
                userIds, logins, passwordHashes, fullNames, roles, userActive, ref userCount, ref nextUserId, UserCapacity,
                quietMissing: false);

            // Якщо сховище користувачів порожнє — створюємо першого адміністратора автоматично
            EnsureDefaultAdmin(userIds, logins, passwordHashes, fullNames, roles, userActive, ref userCount, ref nextUserId, UserCapacity);

            // Вхід або реєстрація перед доступом до дій програми
            while (currentUserIndex < 0)
            {
                Console.WriteLine();
                Console.WriteLine("=== Доступ до системи «Автосалон» ===");
                Console.WriteLine("1 - увійти");
                Console.WriteLine("2 - зареєструватися");
                Console.WriteLine("0 - вийти з програми");
                string authChoice = Normalize(Console.ReadLine());

                if (authChoice == "1")
                {
                    currentUserIndex = LoginUser(logins, passwordHashes, userActive, userCount);
                }
                else if (authChoice == "2")
                {
                    if (RegisterUser(userIds, logins, passwordHashes, fullNames, roles, userActive, ref userCount, ref nextUserId, UserCapacity))
                    {
                        hasUnsavedChanges = true;
                        Console.WriteLine("Тепер виконайте вхід за своїм логіном і паролем.");
                    }
                }
                else if (authChoice == "0")
                {
                    Console.WriteLine("Роботу завершено. До побачення!");
                    return;
                }
                else
                {
                    Console.WriteLine("Оберіть 1, 2 або 0.");
                }
            }

            string currentRole = roles[currentUserIndex];
            string currentLogin = logins[currentUserIndex];

            bool running = true;
            while (running)
            {
                ShowRoleMenu(currentLogin, currentRole, count, catCount, hasUnsavedChanges);
                string choice = Normalize(Console.ReadLine());
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        ShowAllCars(ids, vins, brands, modelIds, years, mileages, colors, prices, isSold, count, catIds, catNames, catCount);
                        Pause();
                        break;

                    case "2":
                        SearchCarsMenu(ids, vins, brands, modelIds, years, mileages, colors, prices, isSold, count, catIds, catNames, catCount);
                        Pause();
                        break;

                    case "3":
                        ShowSummaryReport(ids, brands, prices, isSold, count);
                        Pause();
                        break;

                    case "4":
                        RunPivotGridAction(modelIds, prices, count, catIds, catNames, catCount);
                        Pause();
                        break;

                    case "5":
                        if (ChangePassword(currentUserIndex, logins, passwordHashes, userActive, userCount))
                        {
                            hasUnsavedChanges = true;
                        }
                        Pause();
                        break;

                    case "6":
                        if (!IsAdmin(currentRole))
                        {
                            Console.WriteLine("Відмовлено у доступі: дія «Додати запис» доступна лише адміністратору.");
                            Pause();
                            break;
                        }
                        if (AddCar(ids, vins, brands, modelIds, years, mileages, colors, prices, isSold, ref count, ref nextId, Capacity, catIds, catNames, catActive, catCount))
                        {
                            hasUnsavedChanges = true;
                        }
                        Pause();
                        break;

                    case "7":
                        if (!IsAdmin(currentRole))
                        {
                            Console.WriteLine("Відмовлено у доступі: дія «Змінити запис» доступна лише адміністратору.");
                            Pause();
                            break;
                        }
                        if (UpdateCarById(ids, vins, brands, modelIds, years, mileages, colors, prices, isSold, count, catIds, catNames, catActive, catCount))
                        {
                            hasUnsavedChanges = true;
                        }
                        Pause();
                        break;

                    case "8":
                        if (!IsAdmin(currentRole))
                        {
                            Console.WriteLine("Відмовлено у доступі: дія «Видалити запис» доступна лише адміністратору.");
                            Pause();
                            break;
                        }
                        if (DeleteCarById(ids, vins, brands, modelIds, years, mileages, colors, prices, isSold, ref count))
                        {
                            hasUnsavedChanges = true;
                        }
                        Pause();
                        break;

                    case "9":
                        if (!IsAdmin(currentRole))
                        {
                            Console.WriteLine("Відмовлено у доступі: дія «Зберегти у файл» доступна лише адміністратору.");
                            Pause();
                            break;
                        }
                        if (SaveAllData(
                            ids, vins, brands, modelIds, years, mileages, colors, prices, isSold, count,
                            catIds, catNames, catActive, catCount,
                            userIds, logins, passwordHashes, fullNames, roles, userActive, userCount))
                        {
                            hasUnsavedChanges = false;
                        }
                        Pause();
                        break;

                    case "10":
                        if (!IsAdmin(currentRole))
                        {
                            Console.WriteLine("Відмовлено у доступі: дія «Завантажити з файлу» доступна лише адміністратору.");
                            Pause();
                            break;
                        }
                        LoadAllData(
                            ids, vins, brands, modelIds, years, mileages, colors, prices, isSold,
                            ref count, ref nextId, Capacity,
                            catIds, catNames, catActive, ref catCount, ref nextCatId, CatCapacity,
                            userIds, logins, passwordHashes, fullNames, roles, userActive, ref userCount, ref nextUserId, UserCapacity,
                            quietMissing: false);
                        EnsureDefaultAdmin(userIds, logins, passwordHashes, fullNames, roles, userActive, ref userCount, ref nextUserId, UserCapacity);
                        hasUnsavedChanges = false;
                        Pause();
                        break;

                    case "11":
                        if (!IsAdmin(currentRole))
                        {
                            Console.WriteLine("Відмовлено у доступі: керування довідником доступне лише адміністратору.");
                            Pause();
                            break;
                        }
                        if (ManageModelsMenu(catIds, catNames, catActive, ref catCount, ref nextCatId, CatCapacity))
                        {
                            hasUnsavedChanges = true;
                        }
                        Pause();
                        break;

                    case "12":
                        if (!IsAdmin(currentRole))
                        {
                            Console.WriteLine("Відмовлено у доступі: заповнення тестових даних доступне лише адміністратору.");
                            Pause();
                            break;
                        }
                        SeedSampleData(ids, vins, brands, modelIds, years, mileages, colors, prices, isSold, ref count, ref nextId, Capacity, catIds, catNames, catActive, ref catCount, ref nextCatId, CatCapacity);
                        hasUnsavedChanges = true;
                        Pause();
                        break;

                    case "13":
                        ShowCharResearch();
                        Pause();
                        break;

                    case "14":
                        ShowAbout();
                        Pause();
                        break;

                    case "15":
                        RunTabulationAction();
                        Pause();
                        break;

                    case "16":
                        RunMatrixReportAction();
                        Pause();
                        break;

                    case "0":
                        if (hasUnsavedChanges)
                        {
                            bool saveBeforeExit = ReadBool("Є незбережені зміни. Зберегти дані у файли перед виходом? (так/ні): ");
                            if (saveBeforeExit)
                            {
                                if (IsAdmin(currentRole))
                                {
                                    SaveAllData(
                                        ids, vins, brands, modelIds, years, mileages, colors, prices, isSold, count,
                                        catIds, catNames, catActive, catCount,
                                        userIds, logins, passwordHashes, fullNames, roles, userActive, userCount);
                                }
                                else
                                {
                                    Console.WriteLine("Увага: збереження усіх сутностей у файли дозволено лише адміністратору.");
                                }
                            }
                        }
                        running = false;
                        Console.WriteLine("Роботу завершено. До побачення!");
                        break;

                    default:
                        Console.WriteLine("Немає такого пункту меню. Спробуйте ще раз.");
                        Pause();
                        break;
                }
            }
        }

        // --- Лабораторна 13: Нормалізація, форматування таблиць і перевірка змісту ---

        static string Normalize(string? input)
        {
            if (input == null) return string.Empty;
            string result = input.Trim();
            while (result.Contains("  "))
            {
                result = result.Replace("  ", " ");
            }
            return result;
        }

        static string Fit(string? value, int width)
        {
            string text = value ?? string.Empty;
            if (width <= 0) return string.Empty;
            if (text.Length <= width)
            {
                return text.PadRight(width);
            }
            if (width == 1) return "…";
            return text.Substring(0, width - 1) + "…";
        }

        static bool IsValidNameOrBrand(string value)
        {
            string normalized = Normalize(value);
            if (normalized.Length < 2) return false;

            int letterCount = 0;
            for (int i = 0; i < normalized.Length; i++)
            {
                char c = normalized[i];
                if (char.IsLetter(c))
                {
                    letterCount++;
                }
                else if (c == ''' || c == '’' || c == '-' || c == ' ')
                {
                    // Дозволені розділові символи в назвах та прізвищах/марках
                }
                else
                {
                    return false;
                }
            }

            return letterCount >= 2;
        }

        static string ReadValidatedName(string prompt, int minLength, int maxLength)
        {
            while (true)
            {
                Console.Write(prompt);
                string value = Normalize(Console.ReadLine());
                if (value.Length < minLength)
                {
                    Console.WriteLine($"Помилка: потрібно щонайменше {minLength} символи.");
                    continue;
                }
                if (value.Length > maxLength)
                {
                    Console.WriteLine($"Помилка: не більше {maxLength} символів.");
                    continue;
                }
                if (!IsValidNameOrBrand(value))
                {
                    Console.WriteLine("Помилка: значення має містити щонайменше 2 літери та лише літери, пробіли, дефіси або апострофи.");
                    continue;
                }
                return value;
            }
        }

        // --- Лабораторна 14: Коди символів, UTF-8, геш пароля, вхід та ролі ---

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
            string password = string.Empty;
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
                        Console.Write(" ");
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

        static void EnsureDefaultAdmin(
            int[] userIds, string[] logins, int[] passwordHashes, string[] fullNames,
            string[] roles, bool[] userActive, ref int userCount, ref int nextUserId, int userCapacity)
        {
            if (userCount > 0) return;
            if (userCapacity <= 0) return;

            userIds[0] = nextUserId++;
            logins[0] = "admin";
            passwordHashes[0] = PasswordHash("admin123");
            fullNames[0] = "Адміністратор Системи";
            roles[0] = "адміністратор";
            userActive[0] = true;
            userCount = 1;

            Console.WriteLine("Створено стартового адміністратора (логін: admin, пароль: admin123).");
        }

        static bool RegisterUser(
            int[] userIds, string[] logins, int[] passwordHashes, string[] fullNames,
            string[] roles, bool[] userActive, ref int userCount, ref int nextUserId, int userCapacity)
        {
            if (userCount >= userCapacity)
            {
                Console.WriteLine("Досягнуто ліміт користувачів.");
                return false;
            }

            string login = ReadNonEmptyText("Новий логін (3..20 символів): ", 3);
            if (login.Length > 20)
            {
                Console.WriteLine("Логін не може перевищувати 20 символів.");
                return false;
            }

            for (int i = 0; i < userCount; i++)
            {
                if (string.Equals(logins[i], login, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Такий логін уже зареєстрований.");
                    return false;
                }
            }

            string password = ReadPassword("Пароль (мінімум 4 символи): ");
            if (password.Length < 4)
            {
                Console.WriteLine("Пароль має містити щонайменше 4 символи.");
                return false;
            }

            string fullName = ReadValidatedName("Прізвище та ім'я: ", 2, 40);

            userIds[userCount] = nextUserId++;
            logins[userCount] = login;
            passwordHashes[userCount] = PasswordHash(password);
            fullNames[userCount] = fullName;
            roles[userCount] = "користувач";
            userActive[userCount] = true;
            userCount++;

            Console.WriteLine($"Користувача «{login}» зареєстровано з роллю «користувач».");
            return true;
        }

        static int LoginUser(string[] logins, int[] passwordHashes, bool[] userActive, int userCount)
        {
            string login = Normalize(ReadNonEmptyText("Логін: ", 1));
            string password = ReadPassword("Пароль: ");
            int hash = PasswordHash(password);

            for (int i = 0; i < userCount; i++)
            {
                if (userActive[i] &&
                    string.Equals(logins[i], login, StringComparison.OrdinalIgnoreCase) &&
                    passwordHashes[i] == hash)
                {
                    Console.WriteLine($"Вхід успішний. Вітаємо, {logins[i]} (роль: {roles[i]})!");
                    return i;
                }
            }

            Console.WriteLine("Неправильний логін або пароль.");
            return -1;
        }

        static bool ChangePassword(int userIdx, string[] logins, int[] passwordHashes, bool[] userActive, int userCount)
        {
            if (userIdx < 0 || userIdx >= userCount || !userActive[userIdx])
            {
                Console.WriteLine("Користувача не знайдено.");
                return false;
            }

            string currentPass = ReadPassword("Введіть поточний пароль: ");
            if (PasswordHash(currentPass) != passwordHashes[userIdx])
            {
                Console.WriteLine("Поточний пароль введено невірно.");
                return false;
            }

            string newPass1 = ReadPassword("Введіть новий пароль (мінімум 4 символи): ");
            if (newPass1.Length < 4)
            {
                Console.WriteLine("Новий пароль має містити щонайменше 4 символи.");
                return false;
            }

            string newPass2 = ReadPassword("Повторіть новий пароль: ");
            if (newPass1 != newPass2)
            {
                Console.WriteLine("Паролі не збігаються. Зміну скасовано.");
                return false;
            }

            passwordHashes[userIdx] = PasswordHash(newPass1);
            Console.WriteLine($"Пароль для користувача «{logins[userIdx]}» успішно змінено.");
            return true;
        }

        static bool IsAdmin(string role)
        {
            return string.Equals(role, "адміністратор", StringComparison.OrdinalIgnoreCase);
        }

        static void ShowCharResearch()
        {
            Console.WriteLine("=== Дослідження кодів символів та розміру в UTF-8 ===");
            Console.Write("Введіть рядок для аналізу (латиниця, кирилиця, цифри, пробіли, емодзі): ");
            string text = Console.ReadLine() ?? string.Empty;

            Console.WriteLine($"{"Символ",-8} | {"Код (int)",10} | {"Байт UTF-8",10}");
            Console.WriteLine(new string('-', 36));

            for (int i = 0; i < text.Length; i++)
            {
                char ch = text[i];
                int code = (int)ch;
                int bytesForChar = Encoding.UTF8.GetByteCount(new char[] { ch });
                string displayChar = char.IsControl(ch) ? $"[0x{code:X2}]" : ch.ToString();
                Console.WriteLine($"{Fit(displayChar, 8)} | {code,10} | {bytesForChar,10}");
            }

            int totalChars = text.Length;
            int totalUtf8Bytes = Encoding.UTF8.GetByteCount(text);
            Console.WriteLine();
            Console.WriteLine($"Підсумок: символів (Length) = {totalChars}, байтів у UTF-8 = {totalUtf8Bytes}.");
        }

        // --- Лабораторна 15: Файли даних, PathTo, збереження та завантаження ---

        static string PathTo(string name)
        {
            return Path.Combine(AppContext.BaseDirectory, name);
        }

        static void PrintDataPaths()
        {
            Console.WriteLine("Шляхи до файлів сховища:");
            Console.WriteLine("  - " + PathTo("categories.txt"));
            Console.WriteLine("  - " + PathTo("users.txt"));
            Console.WriteLine("  - " + PathTo("cars.txt"));
        }

        static string CarToLine(int i, int[] ids, string[] vins, string[] brands, int[] modelIds, int[] years, int[] mileages, string[] colors, double[] prices, bool[] isSold)
        {
            return ids[i].ToString(CultureInfo.InvariantCulture) + ";" +
                   vins[i] + ";" +
                   brands[i] + ";" +
                   modelIds[i].ToString(CultureInfo.InvariantCulture) + ";" +
                   years[i].ToString(CultureInfo.InvariantCulture) + ";" +
                   mileages[i].ToString(CultureInfo.InvariantCulture) + ";" +
                   colors[i] + ";" +
                   prices[i].ToString("F2", CultureInfo.InvariantCulture) + ";" +
                   (isSold[i] ? "1" : "0");
        }

        static bool SaveAllData(
            int[] ids, string[] vins, string[] brands, int[] modelIds,
            int[] years, int[] mileages, string[] colors, double[] prices, bool[] isSold, int count,
            int[] catIds, string[] catNames, bool[] catActive, int catCount,
            int[] userIds, string[] logins, int[] passwordHashes, string[] fullNames,
            string[] roles, bool[] userActive, int userCount)
        {
            try
            {
                string[] catLines = new string[catCount];
                for (int i = 0; i < catCount; i++)
                {
                    catLines[i] = catIds[i] + ";" + catNames[i] + ";" + (catActive[i] ? "1" : "0");
                }
                File.WriteAllLines(PathTo("categories.txt"), catLines, Encoding.UTF8);

                string[] userLines = new string[userCount];
                for (int i = 0; i < userCount; i++)
                {
                    userLines[i] = userIds[i] + ";" + logins[i] + ";" + passwordHashes[i] + ";" + fullNames[i] + ";" + roles[i] + ";" + (userActive[i] ? "1" : "0");
                }
                File.WriteAllLines(PathTo("users.txt"), userLines, Encoding.UTF8);

                string[] carLines = new string[count];
                for (int i = 0; i < count; i++)
                {
                    carLines[i] = CarToLine(i, ids, vins, brands, modelIds, years, mileages, colors, prices, isSold);
                }
                File.WriteAllLines(PathTo("cars.txt"), carLines, Encoding.UTF8);

                Console.WriteLine($"Збережено: моделей ({catCount}), користувачів ({userCount}), автомобілів ({count}).");
                return true;
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Помилка запису у файл: {ex.Message}");
                return false;
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine($"Немає прав доступу до файлу: {ex.Message}");
                return false;
            }
        }

        static void LoadAllData(
            int[] ids, string[] vins, string[] brands, int[] modelIds,
            int[] years, int[] mileages, string[] colors, double[] prices, bool[] isSold,
            ref int count, ref int nextId, int capacity,
            int[] catIds, string[] catNames, bool[] catActive, ref int catCount, ref int nextCatId, int catCapacity,
            int[] userIds, string[] logins, int[] passwordHashes, string[] fullNames,
            string[] roles, bool[] userActive, ref int userCount, ref int nextUserId, int userCapacity,
            bool quietMissing)
        {
            // 1. Спершу завантажуємо довідник моделей
            string catPath = PathTo("categories.txt");
            if (!File.Exists(catPath))
            {
                if (!quietMissing)
                {
                    Console.WriteLine("Файл довідника (categories.txt) не знайдено.");
                }
            }
            else
            {
                try
                {
                    string[] lines = File.ReadAllLines(catPath, Encoding.UTF8);
                    catCount = 0;
                    nextCatId = 1;
                    for (int i = 0; i < lines.Length; i++)
                    {
                        if (lines[i].Trim().Length == 0) continue;
                        if (catCount >= catCapacity) break;

                        string[] parts = lines[i].Split(';');
                        if (parts.Length != 3) continue;
                        if (!int.TryParse(parts[0].Trim(), out int id) || id <= 0) continue;
                        string name = Normalize(parts[1]);
                        if (name.Length < 2) continue;
                        bool active = parts[2].Trim() == "1" || string.Equals(parts[2].Trim(), "true", StringComparison.OrdinalIgnoreCase);

                        catIds[catCount] = id;
                        catNames[catCount] = name;
                        catActive[catCount] = active;
                        if (id >= nextCatId) nextCatId = id + 1;
                        catCount++;
                    }
                    Console.WriteLine($"Завантажено моделей з файлу: {catCount}.");
                }
                catch (IOException ex)
                {
                    Console.WriteLine($"Помилка читання categories.txt: {ex.Message}");
                }
            }

            // 2. Далі завантажуємо користувачів
            string usersPath = PathTo("users.txt");
            if (!File.Exists(usersPath))
            {
                if (!quietMissing)
                {
                    Console.WriteLine("Файл користувачів (users.txt) не знайдено.");
                }
            }
            else
            {
                try
                {
                    string[] lines = File.ReadAllLines(usersPath, Encoding.UTF8);
                    userCount = 0;
                    nextUserId = 1;
                    for (int i = 0; i < lines.Length; i++)
                    {
                        if (lines[i].Trim().Length == 0) continue;
                        if (userCount >= userCapacity) break;

                        string[] parts = lines[i].Split(';');
                        if (parts.Length != 6) continue;
                        if (!int.TryParse(parts[0].Trim(), out int uId) || uId <= 0) continue;
                        string login = Normalize(parts[1]);
                        if (login.Length < 3) continue;
                        if (!int.TryParse(parts[2].Trim(), out int hash)) continue;
                        string fullName = Normalize(parts[3]);
                        string role = Normalize(parts[4]);
                        if (role.Length == 0) role = "користувач";
                        bool active = parts[5].Trim() == "1" || string.Equals(parts[5].Trim(), "true", StringComparison.OrdinalIgnoreCase);

                        userIds[userCount] = uId;
                        logins[userCount] = login;
                        passwordHashes[userCount] = hash;
                        fullNames[userCount] = fullName;
                        roles[userCount] = role;
                        userActive[userCount] = active;
                        if (uId >= nextUserId) nextUserId = uId + 1;
                        userCount++;
                    }
                    Console.WriteLine($"Завантажено користувачів з файлу: {userCount}.");
                }
                catch (IOException ex)
                {
                    Console.WriteLine($"Помилка читання users.txt: {ex.Message}");
                }
            }

            // 3. Наприкінці завантажуємо записи автомобілів
            string carsPath = PathTo("cars.txt");
            if (!File.Exists(carsPath))
            {
                if (!quietMissing)
                {
                    Console.WriteLine("Файл даних (cars.txt) не знайдено, починаємо з порожнього сховища авто.");
                }
                return;
            }

            try
            {
                string[] lines = File.ReadAllLines(carsPath, Encoding.UTF8);
                count = 0;
                nextId = 1;

                for (int i = 0; i < lines.Length; i++)
                {
                    if (lines[i].Trim().Length == 0) continue;
                    if (count >= capacity) break;

                    string[] parts = lines[i].Split(';');
                    if (parts.Length != 9) continue;

                    if (!int.TryParse(parts[0].Trim(), out int id) || id <= 0) continue;
                    string vin = Normalize(parts[1]);
                    string brand = Normalize(parts[2]);
                    if (!int.TryParse(parts[3].Trim(), out int modelId)) continue;
                    if (!int.TryParse(parts[4].Trim(), out int year)) continue;
                    if (!int.TryParse(parts[5].Trim(), out int mileage)) continue;
                    string color = Normalize(parts[6]);
                    if (!double.TryParse(parts[7].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double price)) continue;
                    string soldRaw = parts[8].Trim();
                    bool sold = soldRaw == "1" || string.Equals(soldRaw, "true", StringComparison.OrdinalIgnoreCase) || string.Equals(soldRaw, "так", StringComparison.OrdinalIgnoreCase);

                    ids[count] = id;
                    vins[count] = vin;
                    brands[count] = brand;
                    modelIds[count] = modelId;
                    years[count] = year;
                    mileages[count] = mileage;
                    colors[count] = color;
                    prices[count] = price;
                    isSold[count] = sold;

                    if (id >= nextId) nextId = id + 1;
                    count++;
                }

                Console.WriteLine($"Завантажено записів автомобілів з файлу: {count}.");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Помилка читання cars.txt: {ex.Message}");
            }
        }

        // --- Довідник моделей ---

        static bool ManageModelsMenu(
            int[] catIds, string[] catNames, bool[] catActive,
            ref int catCount, ref int nextCatId, int catCapacity)
        {
            Console.WriteLine("=== Довідник моделей ===");
            Console.WriteLine("1 - переглянути всі моделі");
            Console.WriteLine("2 - додати нову модель");
            Console.WriteLine("3 - вимкнути модель (без видалення старих записів)");
            int action = ReadInt("Оберіть дію (1..3): ", 1, 3);
            Console.WriteLine();

            if (action == 1)
            {
                PrintAllCategories(catIds, catNames, catActive, catCount);
                return false;
            }
            if (action == 2)
            {
                return AddCategory(catIds, catNames, catActive, ref catCount, ref nextCatId, catCapacity);
            }
            return DeactivateCategory(catIds, catNames, catActive, catCount);
        }

        static void PrintAllCategories(int[] catIds, string[] catNames, bool[] catActive, int catCount)
        {
            if (catCount == 0)
            {
                Console.WriteLine("Довідник моделей порожній.");
                return;
            }

            Console.WriteLine($"{Fit("Код", 5)} | {Fit("Назва моделі", 24)} | {Fit("Статус", 10)}");
            Console.WriteLine(new string('-', 45));
            for (int i = 0; i < catCount; i++)
            {
                string status = catActive[i] ? "активна" : "вимкнена";
                Console.WriteLine($"{Fit(catIds[i].ToString(), 5)} | {Fit(catNames[i], 24)} | {Fit(status, 10)}");
            }
        }

        static bool AddCategory(
            int[] catIds, string[] catNames, bool[] catActive,
            ref int catCount, ref int nextCatId, int catCapacity)
        {
            if (catCount >= catCapacity)
            {
                Console.WriteLine("Довідник заповнений (максимум 20 позицій).");
                return false;
            }

            string name = ReadValidatedName("Введіть назву моделі: ", 2, 30);

            for (int i = 0; i < catCount; i++)
            {
                if (string.Equals(catNames[i], name, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine($"Помилка: модель з назвою «{catNames[i]}» уже існує в довіднику.");
                    return false;
                }
            }

            catIds[catCount] = nextCatId++;
            catNames[catCount] = name;
            catActive[catCount] = true;
            catCount++;

            Console.WriteLine($"Модель «{name}» додано до довідника (код {catIds[catCount - 1]}).");
            return true;
        }

        static bool DeactivateCategory(int[] catIds, string[] catNames, bool[] catActive, int catCount)
        {
            if (catCount == 0)
            {
                Console.WriteLine("Довідник порожній.");
                return false;
            }

            PrintAllCategories(catIds, catNames, catActive, catCount);
            int targetId = ReadInt("Введіть код моделі для вимкнення: ", 1, int.MaxValue);

            for (int i = 0; i < catCount; i++)
            {
                if (catIds[i] == targetId)
                {
                    if (!catActive[i])
                    {
                        Console.WriteLine("Ця модель уже вимкнена.");
                        return false;
                    }
                    catActive[i] = false;
                    Console.WriteLine($"Модель «{catNames[i]}» вимкнено. Назви в існуючих записах збережуться.");
                    return true;
                }
            }

            Console.WriteLine($"Моделі з кодом {targetId} не знайдено.");
            return false;
        }

        static string CategoryName(int id, int[] catIds, string[] catNames, int catCount)
        {
            for (int i = 0; i < catCount; i++)
            {
                if (catIds[i] == id)
                {
                    return catNames[i];
                }
            }
            return "(невідома)";
        }

        static int CategoryIndex(int id, int[] catIds, int catCount)
        {
            for (int i = 0; i < catCount; i++)
            {
                if (catIds[i] == id)
                {
                    return i;
                }
            }
            return -1;
        }

        static int ReadActiveCategoryId(int[] catIds, string[] catNames, bool[] catActive, int catCount)
        {
            int activeTotal = 0;
            Console.WriteLine("Доступні активні моделі:");
            for (int i = 0; i < catCount; i++)
            {
                if (catActive[i])
                {
                    Console.WriteLine($"  Код {catIds[i]} — {catNames[i]}");
                    activeTotal++;
                }
            }

            if (activeTotal == 0)
            {
                return -1;
            }

            while (true)
            {
                int selectedId = ReadInt("Оберіть код активної моделі з переліку: ", 1, int.MaxValue);
                int idx = CategoryIndex(selectedId, catIds, catCount);
                if (idx >= 0 && catActive[idx])
                {
                    return selectedId;
                }
                Console.WriteLine("Помилка: оберіть код існуючої та активної моделі.");
            }
        }

        // --- Зведена таблиця ---

        static double[,] BuildPivotGrid(
            int[] modelIds, double[] prices, int count,
            int[] catIds, int catCount, bool sumMode)
        {
            const int colsCount = 4;
            double[,] grid = new double[catCount, colsCount];

            for (int k = 0; k < count; k++)
            {
                int row = CategoryIndex(modelIds[k], catIds, catCount);
                int col = k % colsCount;
                if (row >= 0 && col >= 0)
                {
                    grid[row, col] += sumMode ? prices[k] : 1.0;
                }
            }

            return grid;
        }

        static void PrintPivotGrid(double[,] grid, string[] catNames, int catCount, bool sumMode)
        {
            int rows = grid.GetLength(0);
            int cols = grid.GetLength(1);

            string modeTitle = sumMode ? "СУМА ЦІН (у.о.)" : "КІЛЬКІСТЬ АВТО";
            Console.WriteLine($"=== Зведена таблиця за моделями: {modeTitle} ===");
            Console.Write(Fit("Модель", 18));
            for (int j = 0; j < cols; j++)
            {
                Console.Write(Fit($"Блок {j + 1}", 12));
            }
            Console.WriteLine(Fit("Разом ряд", 14));

            double[] colTotals = new double[cols];
            double grandTotal = 0.0;
            double rowTotalsSum = 0.0;

            for (int i = 0; i < rows; i++)
            {
                double rowTotal = 0.0;
                Console.Write(Fit(catNames[i], 18));

                for (int j = 0; j < cols; j++)
                {
                    double val = grid[i, j];
                    rowTotal += val;
                    colTotals[j] += val;
                    Console.Write(sumMode ? Fit(val.ToString("F2", CultureInfo.InvariantCulture), 12) : Fit(((int)val).ToString(), 12));
                }

                rowTotalsSum += rowTotal;
                grandTotal += rowTotal;
                Console.WriteLine(sumMode ? Fit(rowTotal.ToString("F2", CultureInfo.InvariantCulture), 14) : Fit(((int)rowTotal).ToString(), 14));
            }

            Console.Write(Fit("Разом стовп", 18));
            double colTotalsSum = 0.0;
            for (int j = 0; j < cols; j++)
            {
                colTotalsSum += colTotals[j];
                Console.Write(sumMode ? Fit(colTotals[j].ToString("F2", CultureInfo.InvariantCulture), 12) : Fit(((int)colTotals[j]).ToString(), 12));
            }
            Console.WriteLine(sumMode ? Fit(grandTotal.ToString("F2", CultureInfo.InvariantCulture), 14) : Fit(((int)grandTotal).ToString(), 14));

            Console.WriteLine();
            Console.WriteLine(sumMode
                ? $"Перевірка підсумків: сума рядків = {rowTotalsSum:F2}, сума стовпців = {colTotalsSum:F2}, загальний підсумок = {grandTotal:F2}."
                : $"Перевірка підсумків: сума рядків = {(int)rowTotalsSum}, сума стовпців = {(int)colTotalsSum}, загальний підсумок = {(int)grandTotal}.");
        }

        static void RunPivotGridAction(int[] modelIds, double[] prices, int count, int[] catIds, string[] catNames, int catCount)
        {
            if (catCount == 0)
            {
                Console.WriteLine("Довідник моделей порожній.");
                return;
            }

            if (count == 0)
            {
                Console.WriteLine("Сховище автомобілів порожнє.");
                return;
            }

            Console.WriteLine("Оберіть режим зведення:");
            Console.WriteLine("  1 - кількість автомобілів");
            Console.WriteLine("  2 - сума цін автомобілів");
            int modeChoice = ReadInt("Ваш вибір (1..2): ", 1, 2);
            bool sumMode = modeChoice == 2;

            Console.WriteLine();
            double[,] grid = BuildPivotGrid(modelIds, prices, count, catIds, catCount, sumMode);
            PrintPivotGrid(grid, catNames, catCount, sumMode);
        }

        // --- Пошук за кількома полями, без регістру, з режимом «будь-де» або «з початку» ---

        static bool MatchesField(string fieldValue, string query, bool startsWithOnly)
        {
            if (startsWithOnly)
            {
                return fieldValue.StartsWith(query, StringComparison.OrdinalIgnoreCase);
            }
            return fieldValue.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        static void SearchCarsMenu(
            int[] ids, string[] vins, string[] brands, int[] modelIds,
            int[] years, int[] mileages, string[] colors, double[] prices, bool[] isSold,
            int count, int[] catIds, string[] catNames, int catCount)
        {
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє. Пошук неможливий.");
                return;
            }

            Console.WriteLine("Оберіть спосіб пошуку:");
            Console.WriteLine("  1 - за текстом у полях (марка, модель, колір, VIN)");
            Console.WriteLine("  2 - за діапазоном ціни (від і до)");
            int mode = ReadInt("Ваш вибір (1..2): ", 1, 2);

            if (mode == 1)
            {
                string query = Normalize(Console.ReadLine() ?? string.Empty);
                if (query.Length == 0)
                {
                    Console.Write("Введіть пошуковий запит: ");
                    query = Normalize(Console.ReadLine() ?? string.Empty);
                }

                if (query.Length == 0)
                {
                    Console.WriteLine("Порожній пошуковий запит. Пошук не виконано.");
                    return;
                }

                Console.WriteLine("Режим збігу:");
                Console.WriteLine("  1 - будь-де в рядку");
                Console.WriteLine("  2 - лише з початку значення");
                int matchMode = ReadInt("Ваш вибір (1..2): ", 1, 2);
                bool startsWithOnly = matchMode == 2;

                int found = 0;
                for (int i = 0; i < count; i++)
                {
                    string modName = CategoryName(modelIds[i], catIds, catNames, catCount);
                    string matchedFields = string.Empty;

                    if (MatchesField(brands[i], query, startsWithOnly))
                    {
                        matchedFields += (matchedFields.Length > 0 ? ", " : "") + "Марка";
                    }
                    if (MatchesField(modName, query, startsWithOnly))
                    {
                        matchedFields += (matchedFields.Length > 0 ? ", " : "") + "Модель";
                    }
                    if (MatchesField(colors[i], query, startsWithOnly))
                    {
                        matchedFields += (matchedFields.Length > 0 ? ", " : "") + "Колір";
                    }
                    if (MatchesField(vins[i], query, startsWithOnly))
                    {
                        matchedFields += (matchedFields.Length > 0 ? ", " : "") + "VIN";
                    }

                    if (matchedFields.Length > 0)
                    {
                        if (found == 0)
                        {
                            PrintCarsHeaderWithMatch();
                        }
                        PrintSingleCarRowWithMatch(ids[i], vins[i], brands[i], modName, years[i], mileages[i], colors[i], prices[i], isSold[i], matchedFields);
                        found++;
                    }
                }

                if (found == 0)
                {
                    Console.WriteLine($"За запитом «{query}» нічого не знайдено.");
                }
                else
                {
                    Console.WriteLine($"Знайдено записів: {found}.");
                }
            }
            else
            {
                double minPrice = ReadDouble("Введіть нижню межу ціни: ", 0.0, 5000000.0);
                double maxPrice = ReadDouble("Введіть верхню межу ціни: ", 0.0, 5000000.0);

                if (minPrice > maxPrice)
                {
                    Console.WriteLine("Помилка: нижня межа ціни не може бути більшою за верхню.");
                    return;
                }

                int found = 0;
                for (int i = 0; i < count; i++)
                {
                    if (prices[i] >= minPrice && prices[i] <= maxPrice)
                    {
                        if (found == 0)
                        {
                            PrintCarsHeader();
                        }
                        string modName = CategoryName(modelIds[i], catIds, catNames, catCount);
                        PrintSingleCarRow(ids[i], vins[i], brands[i], modName, years[i], mileages[i], colors[i], prices[i], isSold[i]);
                        found++;
                    }
                }

                if (found == 0)
                {
                    Console.WriteLine($"Автомобілів у ціновому діапазоні [{minPrice:F2}; {maxPrice:F2}] не знайдено.");
                }
                else
                {
                    Console.WriteLine($"Знайдено записів у діапазоні: {found}.");
                }
            }
        }

        // --- Зміна та видалення записів ---

        static bool UpdateCarById(
            int[] ids, string[] vins, string[] brands, int[] modelIds,
            int[] years, int[] mileages, string[] colors, double[] prices, bool[] isSold,
            int count, int[] catIds, string[] catNames, bool[] catActive, int catCount)
        {
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє. Змінювати нічого.");
                return false;
            }

            int targetId = ReadInt("Введіть номер запису для зміни: ", 1, int.MaxValue);
            int index = FindIndexById(ids, count, targetId);
            if (index == -1)
            {
                Console.WriteLine($"Запису з номером №{targetId} не знайдено.");
                return false;
            }

            bool changed = false;
            Console.WriteLine($"Редагування запису №{ids[index]} (порожній Enter залишає поле без змін):");

            Console.Write($"VIN [{vins[index]}]: ");
            string vinInput = Normalize(Console.ReadLine());
            if (vinInput.Length > 0)
            {
                vins[index] = vinInput;
                changed = true;
            }

            Console.Write($"Марка [{brands[index]}]: ");
            string brandInput = Normalize(Console.ReadLine());
            if (brandInput.Length > 0)
            {
                if (IsValidNameOrBrand(brandInput))
                {
                    brands[index] = brandInput;
                    changed = true;
                }
                else
                {
                    Console.WriteLine("Некоректна марка — поле залишено без змін.");
                }
            }

            string currentModelName = CategoryName(modelIds[index], catIds, catNames, catCount);
            Console.Write($"Код активної моделі [{modelIds[index]} — {currentModelName}]: ");
            string modelInput = Normalize(Console.ReadLine());
            if (modelInput.Length > 0)
            {
                if (int.TryParse(modelInput, out int newModelId))
                {
                    int idx = CategoryIndex(newModelId, catIds, catCount);
                    if (idx >= 0 && catActive[idx])
                    {
                        modelIds[index] = newModelId;
                        changed = true;
                    }
                    else
                    {
                        Console.WriteLine("Модель не знайдена або вимкнена — поле залишено без змін.");
                    }
                }
                else
                {
                    Console.WriteLine("Некоректний код — поле залишено без змін.");
                }
            }

            int currentYear = DateTime.Now.Year;
            Console.Write($"Рік випуску [{years[index]}]: ");
            string yearInput = Normalize(Console.ReadLine());
            if (yearInput.Length > 0 && int.TryParse(yearInput, out int newYear) && newYear >= 1900 && newYear <= currentYear)
            {
                years[index] = newYear;
                changed = true;
            }

            Console.Write($"Пробіг [{mileages[index]}]: ");
            string mileageInput = Normalize(Console.ReadLine());
            if (mileageInput.Length > 0 && int.TryParse(mileageInput, out int newMileage) && newMileage >= 0 && newMileage <= 1000000)
            {
                mileages[index] = newMileage;
                changed = true;
            }

            Console.Write($"Колір [{colors[index]}]: ");
            string colorInput = Normalize(Console.ReadLine());
            if (colorInput.Length > 0)
            {
                if (IsValidNameOrBrand(colorInput))
                {
                    colors[index] = colorInput;
                    changed = true;
                }
                else
                {
                    Console.WriteLine("Некоректний колір — поле залишено без змін.");
                }
            }

            Console.Write($"Ціна [{prices[index].ToString("F2", CultureInfo.InvariantCulture)}]: ");
            string priceInput = Normalize(Console.ReadLine()).Replace(',', '.');
            if (priceInput.Length > 0 && double.TryParse(priceInput, NumberStyles.Float, CultureInfo.InvariantCulture, out double newPrice) && newPrice >= 0.0 && newPrice <= 5000000.0)
            {
                prices[index] = newPrice;
                changed = true;
            }

            string soldText = isSold[index] ? "так" : "ні";
            Console.Write($"Чи проданий [{soldText}] (так/ні): ");
            string soldInput = Normalize(Console.ReadLine()).ToLower();
            if (soldInput == "так")
            {
                isSold[index] = true;
                changed = true;
            }
            else if (soldInput == "ні")
            {
                isSold[index] = false;
                changed = true;
            }

            if (changed)
            {
                Console.WriteLine($"Запис №{ids[index]} оновлено.");
            }
            else
            {
                Console.WriteLine("Змін не внесено.");
            }
            return changed;
        }

        static bool DeleteCarById(
            int[] ids, string[] vins, string[] brands, int[] modelIds,
            int[] years, int[] mileages, string[] colors, double[] prices, bool[] isSold,
            ref int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє. Видаляти нічого.");
                return false;
            }

            int targetId = ReadInt("Введіть номер запису для видалення: ", 1, int.MaxValue);
            int index = FindIndexById(ids, count, targetId);
            if (index == -1)
            {
                Console.WriteLine($"Запис із номером №{targetId} не знайдено.");
                return false;
            }

            Console.Write($"Видалити запис №{ids[index]} ({brands[index]}, VIN {vins[index]})? (так/ні): ");
            string confirm = Normalize(Console.ReadLine()).ToLower();
            if (confirm != "так")
            {
                Console.WriteLine("Видалення скасовано.");
                return false;
            }

            for (int i = index; i < count - 1; i++)
            {
                ids[i] = ids[i + 1];
                vins[i] = vins[i + 1];
                brands[i] = brands[i + 1];
                modelIds[i] = modelIds[i + 1];
                years[i] = years[i + 1];
                mileages[i] = mileages[i + 1];
                colors[i] = colors[i + 1];
                prices[i] = prices[i + 1];
                isSold[i] = isSold[i + 1];
            }

            count--;
            Console.WriteLine($"Запис №{targetId} видалено. Залишилось записів: {count}.");
            return true;
        }

        static int FindIndexById(int[] ids, int count, int targetId)
        {
            for (int i = 0; i < count; i++)
            {
                if (ids[i] == targetId) return i;
            }
            return -1;
        }

        // --- Підсумки та виведення таблиць ---

        static void ComputeSinglePassSummary(
            int[] ids, double[] prices, bool[] isSold, int count,
            out int totalCount, out int soldCount, out double avgPrice,
            out double maxPrice, out int maxPriceId, out double minPrice, out int minPriceId)
        {
            totalCount = count;
            soldCount = 0;
            avgPrice = 0.0;
            maxPrice = 0.0;
            maxPriceId = -1;
            minPrice = 0.0;
            minPriceId = -1;

            if (count == 0) return;

            double sumPrice = 0.0;
            maxPrice = prices[0];
            maxPriceId = ids[0];
            minPrice = prices[0];
            minPriceId = ids[0];

            for (int i = 0; i < count; i++)
            {
                sumPrice += prices[i];
                if (isSold[i]) soldCount++;
                if (prices[i] > maxPrice) { maxPrice = prices[i]; maxPriceId = ids[i]; }
                if (prices[i] < minPrice) { minPrice = prices[i]; minPriceId = ids[i]; }
            }

            avgPrice = sumPrice / count;
        }

        static void ShowSummaryReport(int[] ids, string[] brands, double[] prices, bool[] isSold, int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє. Підсумки обчислити неможливо.");
                return;
            }

            ComputeSinglePassSummary(
                ids, prices, isSold, count,
                out int totalCount, out int soldCount, out double avgPrice,
                out double maxPrice, out int maxPriceId, out double minPrice, out int minPriceId);

            Console.WriteLine("=== Підсумки за сховищем автомобілів (один прохід) ===");
            Console.WriteLine($"Кількість записів: {totalCount}");
            Console.WriteLine($"Кількість проданих авто: {soldCount}");
            Console.WriteLine($"Середня ціна авто: {avgPrice:F2}");
            Console.WriteLine($"Найбільша ціна: {maxPrice:F2} (запис №{maxPriceId})");
            Console.WriteLine($"Найменша ціна: {minPrice:F2} (запис №{minPriceId})");
        }

        static bool AddCar(
            int[] ids, string[] vins, string[] brands, int[] modelIds,
            int[] years, int[] mileages, string[] colors, double[] prices, bool[] isSold,
            ref int count, ref int nextId, int capacity,
            int[] catIds, string[] catNames, bool[] catActive, int catCount)
        {
            if (count >= capacity)
            {
                Console.WriteLine("Сховище заповнене (максимум 100 записів). Додавання неможливе.");
                return false;
            }

            int activeModelId = ReadActiveCategoryId(catIds, catNames, catActive, catCount);
            if (activeModelId == -1)
            {
                Console.WriteLine("У довіднику немає активних моделей. Спочатку додайте або активуйте модель.");
                return false;
            }

            int currentYear = DateTime.Now.Year;
            string vin = ReadNonEmptyText("Введіть VIN-код авто: ", 5);
            string brand = ReadValidatedName("Введіть марку авто: ", 2, 25);
            int year = ReadInt($"Введіть рік випуску (1900..{currentYear}): ", 1900, currentYear);
            int mileage = ReadInt("Введіть пробіг, км (0..1000000): ", 0, 1000000);
            string color = ReadValidatedName("Введіть колір авто: ", 2, 20);
            double price = ReadDouble("Введіть ціну авто (0..5000000): ", 0.0, 5000000.0);
            bool sold = ReadBool("Чи проданий автомобіль? (так/ні): ");

            ids[count] = nextId;
            vins[count] = vin;
            brands[count] = brand;
            modelIds[count] = activeModelId;
            years[count] = year;
            mileages[count] = mileage;
            colors[count] = color;
            prices[count] = price;
            isSold[count] = sold;

            count++;
            nextId++;

            Console.WriteLine($"Автомобіль успішно додано під номером №{ids[count - 1]}. Записів у сховищі: {count}.");
            return true;
        }

        static void ShowAllCars(
            int[] ids, string[] vins, string[] brands, int[] modelIds,
            int[] years, int[] mileages, string[] colors, double[] prices, bool[] isSold,
            int count, int[] catIds, string[] catNames, int catCount)
        {
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє. Записів поки немає.");
                return;
            }

            PrintCarsHeader();
            for (int i = 0; i < count; i++)
            {
                string modelTitle = CategoryName(modelIds[i], catIds, catNames, catCount);
                PrintSingleCarRow(ids[i], vins[i], brands[i], modelTitle, years[i], mileages[i], colors[i], prices[i], isSold[i]);
            }

            ComputeSinglePassSummary(
                ids, prices, isSold, count,
                out int totalCount, out int soldCount, out double avgPrice,
                out _, out _, out _, out _);

            Console.WriteLine();
            Console.WriteLine($"Записів: {totalCount}.");
            Console.WriteLine($"Підсумкова величина: середня ціна авто = {avgPrice:F2}; продано авто = {soldCount}.");
        }

        static void PrintCarsHeader()
        {
            Console.WriteLine($"{Fit("№", 4)} | {Fit("VIN", 17)} | {Fit("Марка", 14)} | {Fit("Модель", 16)} | {Fit("Рік", 4)} | {Fit("Пробіг", 8)} | {Fit("Колір", 12)} | {Fit("Ціна", 11)} | {Fit("Проданий", 8)}");
            Console.WriteLine(new string('-', 116));
        }

        static void PrintSingleCarRow(int id, string vin, string brand, string modelTitle, int year, int mileage, string color, double price, bool sold)
        {
            string soldLabel = sold ? "так" : "ні";
            Console.WriteLine($"{Fit(id.ToString(), 4)} | {Fit(vin, 17)} | {Fit(brand, 14)} | {Fit(modelTitle, 16)} | {Fit(year.ToString(), 4)} | {Fit(mileage.ToString(), 8)} | {Fit(color, 12)} | {Fit(price.ToString("F2", CultureInfo.InvariantCulture), 11)} | {Fit(soldLabel, 8)}");
        }

        static void PrintCarsHeaderWithMatch()
        {
            Console.WriteLine($"{Fit("№", 4)} | {Fit("VIN", 17)} | {Fit("Марка", 14)} | {Fit("Модель", 16)} | {Fit("Рік", 4)} | {Fit("Колір", 12)} | {Fit("Ціна", 11)} | {Fit("Збіг у полі", 22)}");
            Console.WriteLine(new string('-', 114));
        }

        static void PrintSingleCarRowWithMatch(int id, string vin, string brand, string modelTitle, int year, int mileage, string color, double price, bool sold, string matchedFields)
        {
            Console.WriteLine($"{Fit(id.ToString(), 4)} | {Fit(vin, 17)} | {Fit(brand, 14)} | {Fit(modelTitle, 16)} | {Fit(year.ToString(), 4)} | {Fit(color, 12)} | {Fit(price.ToString("F2", CultureInfo.InvariantCulture), 11)} | {Fit(matchedFields, 22)}");
        }

        static void SeedSampleData(
            int[] ids, string[] vins, string[] brands, int[] modelIds,
            int[] years, int[] mileages, string[] colors, double[] prices, bool[] isSold,
            ref int count, ref int nextId, int capacity,
            int[] catIds, string[] catNames, bool[] catActive,
            ref int catCount, ref int nextCatId, int catCapacity)
        {
            string[] sampleModels = { "Passat", "Camry", "Model 3", "X5", "Tucson" };
            for (int m = 0; m < sampleModels.Length && catCount < catCapacity; m++)
            {
                string normModel = Normalize(sampleModels[m]);
                bool exists = false;
                for (int k = 0; k < catCount; k++)
                {
                    if (string.Equals(catNames[k], normModel, StringComparison.OrdinalIgnoreCase))
                    {
                        exists = true;
                        break;
                    }
                }
                if (!exists)
                {
                    catIds[catCount] = nextCatId++;
                    catNames[catCount] = normModel;
                    catActive[catCount] = true;
                    catCount++;
                }
            }

            string[] sVins = { "WVWZZZ3CZWE123401", "JTNB11HK503049102", "5YJ3E1EA7RF208411", "WBA5A5C57FD901234", "KM8K33A59MU712890", "WVWZZZ3CZWE123999" };
            string[] sBrands = { "Volkswagen", "Toyota", "Tesla", "BMW", "Hyundai", "Volkswagen" };
            int[] sModelCodes = { 1, 2, 3, 4, 5, 1 };
            int[] sYears = { 2021, 2022, 2024, 2020, 2023, 2019 };
            int[] sMileages = { 34500, 18200, 4100, 52800, 12900, 61000 };
            string[] sColors = { "Сірий", "Білий", "Синій", "Чорний", "Срібний", "Темно-синій" };
            double[] sPrices = { 21500.0, 26800.0, 39400.0, 28900.0, 22300.0, 18400.0 };
            bool[] sSold = { false, true, false, true, false, true };

            int added = 0;
            for (int i = 0; i < sVins.Length && count < capacity; i++)
            {
                ids[count] = nextId++;
                vins[count] = Normalize(sVins[i]);
                brands[count] = Normalize(sBrands[i]);
                modelIds[count] = sModelCodes[i];
                years[count] = sYears[i];
                mileages[count] = sMileages[i];
                colors[count] = Normalize(sColors[i]);
                prices[count] = sPrices[i];
                isSold[count] = sSold[i];
                count++;
                added++;
            }

            Console.WriteLine($"Завантажено моделей у довіднику: {catCount}; додано записів авто: {added} (усього: {count}).");
        }

        static string ReadNonEmptyText(string prompt, int minLength)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = Normalize(Console.ReadLine());
                if (text.Length < minLength)
                {
                    Console.WriteLine($"Помилка: значення має містити щонайменше {minLength} символів.");
                    continue;
                }
                return text;
            }
        }

        static bool ReadBool(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string answer = Normalize(Console.ReadLine()).ToLower();
                if (answer == "так" || answer == "yes" || answer == "y" || answer == "1") return true;
                if (answer == "ні" || answer == "no" || answer == "n" || answer == "0") return false;
                Console.WriteLine("Помилка: введіть «так» або «ні».");
            }
        }

        static void ShowRoleMenu(string login, string role, int count, int catCount, bool hasUnsavedChanges)
        {
            string dirtyMark = hasUnsavedChanges ? " [є незбережені зміни]" : " [збережено]";
            Console.WriteLine($"=== Автосалон | Користувач: {login} ({role}) | Авто: {count}/{Capacity}, Моделей: {catCount}/{CatCapacity}{dirtyMark} ===");
            Console.WriteLine("1 - показати всі записи");
            Console.WriteLine("2 - знайти за умовою (кілька полів / діапазон ціни)");
            Console.WriteLine("3 - підсумки за сховищем");
            Console.WriteLine("4 - зведена таблиця");
            Console.WriteLine("5 - змінити пароль");

            if (IsAdmin(role))
            {
                Console.WriteLine("6 - додати запис (адмін)");
                Console.WriteLine("7 - змінити запис (адмін)");
                Console.WriteLine("8 - видалити запис (адмін)");
                Console.WriteLine("9 - зберегти у файл (адмін)");
                Console.WriteLine("10 - завантажити з файлу (адмін)");
                Console.WriteLine("11 - довідник моделей (адмін)");
                Console.WriteLine("12 - заповнити довідник і 6 тестових авто (адмін)");
            }

            Console.WriteLine("13 - дослід кодів символів та UTF-8");
            Console.WriteLine("14 - довідка про тему та сутності");
            Console.WriteLine("15 - таблиця вартості авто зі збором (табулювання)");
            Console.WriteLine("16 - таблиця-звіт за марками та періодами");
            Console.WriteLine("0 - вихід");
            Console.Write("Ваш вибір: ");
        }

        static void ShowAbout()
        {
            Console.WriteLine("=== Довідка про проєкт ===");
            Console.WriteLine("Тема №16: Автосалон");
            Console.WriteLine("Головна сутність: Автомобіль");
            Console.WriteLine("Довідник: Модель (код, назва, чи активний)");
            Console.WriteLine("Сутність доступу: Користувач (код, логін, геш пароля, ПІБ, роль, чи активний)");
        }

        static void RunTabulationAction()
        {
            Console.WriteLine("=== Табулювання вартості автомобіля залежно від ставки збору (%) ===");
            double fromRate = ReadDouble("Введіть початкову ставку збору, % (0..50): ", 0.0, 50.0);
            double toRate = ReadDouble("Введіть кінцеву ставку збору, % (0..50): ", fromRate, 50.0);
            double stepRate = ReadDouble("Введіть крок зміни ставки, % (0.1..10): ", 0.1, 10.0);

            Console.WriteLine();
            PrintFeeTabulation(fromRate, toRate, stepRate);
        }

        static void PrintFeeTabulation(double fromRate, double toRate, double stepRate)
        {
            double basePrice = 25000.0;
            Console.WriteLine($"{Fit("Ставка, %", 10)} | {Fit("Сума збору", 14)} | {Fit("Підсумкова ціна", 16)}");
            Console.WriteLine(new string('-', 46));

            for (double rate = fromRate; rate <= toRate + 1e-9; rate += stepRate)
            {
                double fee = CalculateFee(basePrice, rate);
                double totalPrice = basePrice + fee;
                Console.WriteLine($"{Fit(rate.ToString("F2", CultureInfo.InvariantCulture), 10)} | {Fit(fee.ToString("F2", CultureInfo.InvariantCulture), 14)} | {Fit(totalPrice.ToString("F2", CultureInfo.InvariantCulture), 16)}");
            }
        }

        static void RunMatrixReportAction()
        {
            int rows = ReadInt("Введіть кількість марок авто (рядків, 1..20): ", 1, 20);
            int cols = ReadInt("Введіть кількість місяців (стовпців, 1..12): ", 1, 12);

            Console.WriteLine();
            PrintSalesMatrix(rows, cols);
        }

        static void PrintSalesMatrix(int rows, int cols)
        {
            Console.Write(Fit("Марка", 12));
            for (int col = 1; col <= cols; col++)
            {
                Console.Write(Fit($"Міс.{col}", 10));
            }
            Console.WriteLine(Fit("Разом ряд", 12));

            int[] colTotals = new int[cols];
            int grandTotal = 0;

            for (int row = 1; row <= rows; row++)
            {
                int rowTotal = 0;
                Console.Write(Fit($"Марка-{row}", 12));

                for (int col = 1; col <= cols; col++)
                {
                    int soldCount = row + col;
                    rowTotal += soldCount;
                    colTotals[col - 1] += soldCount;
                    Console.Write(Fit(soldCount.ToString(), 10));
                }

                grandTotal += rowTotal;
                Console.WriteLine(Fit(rowTotal.ToString(), 12));
            }

            Console.Write(Fit("Разом стовп", 12));
            for (int col = 0; col < cols; col++)
            {
                Console.Write(Fit(colTotals[col].ToString(), 10));
            }
            Console.WriteLine(Fit(grandTotal.ToString(), 12));
        }

        static double CalculateFee(double basePrice, double ratePercent)
        {
            return basePrice * (ratePercent / 100.0);
        }

        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string raw = Console.ReadLine() ?? string.Empty;

                if (!int.TryParse(raw.Trim(), out int value))
                {
                    Console.WriteLine("Помилка: введіть коректне ціле число.");
                    continue;
                }

                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: число має бути в межах від {min} до {max}.");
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
                string raw = Console.ReadLine() ?? string.Empty;
                string normalized = Normalize(raw).Replace(',', '.');

                if (!double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out double value) ||
                    double.IsNaN(value) || double.IsInfinity(value))
                {
                    Console.WriteLine("Помилка: введіть коректне дійсне число.");
                    continue;
                }

                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: значення має бути в межах від {min} до {max}.");
                    continue;
                }

                return value;
            }
        }

        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey(true);
            Console.Clear();
        }
    }
}
