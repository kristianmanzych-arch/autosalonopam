using System;
using System.Globalization;
using System.Text;

namespace AutoSalon
{
    internal class Program
    {
        const int Capacity = 100;

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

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

            bool running = true;

            while (running)
            {
                ShowMenu(count);
                string choice = Console.ReadLine() ?? string.Empty;
                Console.WriteLine();

                switch (choice.Trim())
                {
                    case "1":
                        ShowAllCars(ids, vins, brands, modelIds, years, mileages, colors, prices, isSold, count);
                        Pause();
                        break;

                    case "2":
                        AddCar(ids, vins, brands, modelIds, years, mileages, colors, prices, isSold, ref count, ref nextId, Capacity);
                        Pause();
                        break;

                    case "3":
                        SearchCarsMenu(ids, vins, brands, modelIds, years, mileages, colors, prices, isSold, count);
                        Pause();
                        break;

                    case "4":
                        UpdateCarById(ids, vins, brands, modelIds, years, mileages, colors, prices, isSold, count);
                        Pause();
                        break;

                    case "5":
                        DeleteCarById(ids, vins, brands, modelIds, years, mileages, colors, prices, isSold, ref count);
                        Pause();
                        break;

                    case "6":
                        Console.WriteLine("Поки не зроблено.");
                        Pause();
                        break;

                    case "7":
                    case "8":
                    case "9":
                    case "10":
                        Console.WriteLine("Поки не зроблено.");
                        Pause();
                        break;

                    case "11":
                        ShowAbout();
                        Pause();
                        break;

                    case "12":
                        RunTabulationAction();
                        Pause();
                        break;

                    case "13":
                        RunMatrixReportAction();
                        Pause();
                        break;

                    case "14":
                        SeedSampleCars(ids, vins, brands, modelIds, years, mileages, colors, prices, isSold, ref count, ref nextId, Capacity);
                        Pause();
                        break;

                    case "15":
                        ShowSummaryReport(ids, brands, prices, isSold, count);
                        Pause();
                        break;

                    case "0":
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

        // Підменю пошуку: за частиною марки/VIN або за діапазоном ціни
        static void SearchCarsMenu(
            int[] ids, string[] vins, string[] brands, int[] modelIds,
            int[] years, int[] mileages, string[] colors, double[] prices, bool[] isSold,
            int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє. Пошук неможливий.");
                return;
            }

            Console.WriteLine("Оберіть спосіб пошуку:");
            Console.WriteLine("  1 - за частиною марки або VIN");
            Console.WriteLine("  2 - за діапазоном ціни (від і до)");
            int mode = ReadInt("Ваш вибір (1..2): ", 1, 2);

            if (mode == 1)
            {
                Console.Write("Введіть фрагмент марки або VIN: ");
                string query = (Console.ReadLine() ?? string.Empty).Trim();
                if (query.Length == 0)
                {
                    Console.WriteLine("Пошуковий запит порожній.");
                    return;
                }

                int found = 0;
                for (int i = 0; i < count; i++)
                {
                    if (brands[i].Contains(query) || vins[i].Contains(query))
                    {
                        if (found == 0)
                        {
                            PrintCarsHeader();
                        }
                        PrintSingleCarRow(ids[i], vins[i], brands[i], modelIds[i], years[i], mileages[i], colors[i], prices[i], isSold[i]);
                        found++;
                    }
                }

                if (found == 0)
                {
                    Console.WriteLine($"За запитом "{query}" нічого не знайдено.");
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
                        PrintSingleCarRow(ids[i], vins[i], brands[i], modelIds[i], years[i], mileages[i], colors[i], prices[i], isSold[i]);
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

        // Зміна запису за номером: показує поточні значення в підказках, порожній Enter лишає без змін
        static void UpdateCarById(
            int[] ids, string[] vins, string[] brands, int[] modelIds,
            int[] years, int[] mileages, string[] colors, double[] prices, bool[] isSold,
            int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє. Змінювати нічого.");
                return;
            }

            int targetId = ReadInt("Введіть номер запису для зміни: ", 1, int.MaxValue);
            int index = FindIndexById(ids, count, targetId);
            if (index == -1)
            {
                Console.WriteLine($"Запису з номером №{targetId} не знайдено.");
                return;
            }

            Console.WriteLine($"Редагування запису №{ids[index]} (натисніть Enter, щоб залишити поточне значення):");

            Console.Write($"VIN [{vins[index]}]: ");
            string vinInput = (Console.ReadLine() ?? string.Empty).Trim();
            if (vinInput.Length > 0)
            {
                vins[index] = vinInput;
            }

            Console.Write($"Марка [{brands[index]}]: ");
            string brandInput = (Console.ReadLine() ?? string.Empty).Trim();
            if (brandInput.Length > 0)
            {
                brands[index] = brandInput;
            }

            Console.Write($"Код моделі [{modelIds[index]}]: ");
            string modelInput = (Console.ReadLine() ?? string.Empty).Trim();
            if (modelInput.Length > 0)
            {
                if (int.TryParse(modelInput, out int newModelId) && newModelId >= 1 && newModelId <= 50)
                {
                    modelIds[index] = newModelId;
                }
                else
                {
                    Console.WriteLine("Некоректний код моделі — поле залишено без змін.");
                }
            }

            int currentYear = DateTime.Now.Year;
            Console.Write($"Рік випуску [{years[index]}]: ");
            string yearInput = (Console.ReadLine() ?? string.Empty).Trim();
            if (yearInput.Length > 0)
            {
                if (int.TryParse(yearInput, out int newYear) && newYear >= 1900 && newYear <= currentYear)
                {
                    years[index] = newYear;
                }
                else
                {
                    Console.WriteLine("Некоректний рік — поле залишено без змін.");
                }
            }

            Console.Write($"Пробіг [{mileages[index]}]: ");
            string mileageInput = (Console.ReadLine() ?? string.Empty).Trim();
            if (mileageInput.Length > 0)
            {
                if (int.TryParse(mileageInput, out int newMileage) && newMileage >= 0 && newMileage <= 1000000)
                {
                    mileages[index] = newMileage;
                }
                else
                {
                    Console.WriteLine("Некоректний пробіг — поле залишено без змін.");
                }
            }

            Console.Write($"Колір [{colors[index]}]: ");
            string colorInput = (Console.ReadLine() ?? string.Empty).Trim();
            if (colorInput.Length > 0)
            {
                colors[index] = colorInput;
            }

            Console.Write($"Ціна [{prices[index]:F2}]: ");
            string priceInput = (Console.ReadLine() ?? string.Empty).Trim().Replace(',', '.');
            if (priceInput.Length > 0)
            {
                if (double.TryParse(priceInput, NumberStyles.Float, CultureInfo.InvariantCulture, out double newPrice) &&
                    newPrice >= 0.0 && newPrice <= 5000000.0)
                {
                    prices[index] = newPrice;
                }
                else
                {
                    Console.WriteLine("Некоректна ціна — поле залишено без змін.");
                }
            }

            string currentSoldText = isSold[index] ? "так" : "ні";
            Console.Write($"Чи проданий [{currentSoldText}] (так/ні): ");
            string soldInput = (Console.ReadLine() ?? string.Empty).Trim().ToLower();
            if (soldInput.Length > 0)
            {
                if (soldInput == "так")
                {
                    isSold[index] = true;
                }
                else if (soldInput == "ні")
                {
                    isSold[index] = false;
                }
                else
                {
                    Console.WriteLine("Некоректне значення — поле залишено без змін.");
                }
            }

            Console.WriteLine($"Запис №{ids[index]} оновлено.");
        }

        // Видалення запису за номером зі зсувом усіх паралельних масивів вліво
        static void DeleteCarById(
            int[] ids, string[] vins, string[] brands, int[] modelIds,
            int[] years, int[] mileages, string[] colors, double[] prices, bool[] isSold,
            ref int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє. Видаляти нічого.");
                return;
            }

            int targetId = ReadInt("Введіть номер запису для видалення: ", 1, int.MaxValue);
            int index = FindIndexById(ids, count, targetId);
            if (index == -1)
            {
                Console.WriteLine($"Запис із номером №{targetId} не знайдено.");
                return;
            }

            Console.Write($"Видалити запис №{ids[index]} ({brands[index]}, VIN {vins[index]})? (так/ні): ");
            string confirm = (Console.ReadLine() ?? string.Empty).Trim().ToLower();
            if (confirm != "так")
            {
                Console.WriteLine("Видалення скасовано.");
                return;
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
        }

        // Пошук індексу запису в масиві за ідентифікатором (повертає -1, якщо не знайдено)
        static int FindIndexById(int[] ids, int count, int targetId)
        {
            for (int i = 0; i < count; i++)
            {
                if (ids[i] == targetId)
                {
                    return i;
                }
            }
            return -1;
        }

        // Обчислює всі підсумкові величини за один прохід масиву та повертає через out-параметри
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

            if (count == 0)
            {
                return;
            }

            double sumPrice = 0.0;
            maxPrice = prices[0];
            maxPriceId = ids[0];
            minPrice = prices[0];
            minPriceId = ids[0];

            for (int i = 0; i < count; i++)
            {
                sumPrice += prices[i];
                if (isSold[i])
                {
                    soldCount++;
                }
                if (prices[i] > maxPrice)
                {
                    maxPrice = prices[i];
                    maxPriceId = ids[i];
                }
                if (prices[i] < minPrice)
                {
                    minPrice = prices[i];
                    minPriceId = ids[i];
                }
            }

            avgPrice = sumPrice / count;
        }

        // Виводить підсумковий звіт за результатами однопрохідного обчислення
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

        // Додає новий автомобіль у паралельні масиви з попередньою перевіркою кожного поля
        static void AddCar(
            int[] ids, string[] vins, string[] brands, int[] modelIds,
            int[] years, int[] mileages, string[] colors, double[] prices, bool[] isSold,
            ref int count, ref int nextId, int capacity)
        {
            if (count >= capacity)
            {
                Console.WriteLine("Сховище заповнене (максимум 100 записів). Додавання неможливе.");
                return;
            }

            int currentYear = DateTime.Now.Year;
            string vin = ReadNonEmptyText("Введіть VIN-код авто: ", 5);
            string brand = ReadNonEmptyText("Введіть марку авто: ", 2);
            int modelId = ReadInt("Введіть код моделі з довідника (1..50): ", 1, 50);
            int year = ReadInt($"Введіть рік випуску (1900..{currentYear}): ", 1900, currentYear);
            int mileage = ReadInt("Введіть пробіг, км (0..1000000): ", 0, 1000000);
            string color = ReadNonEmptyText("Введіть колір авто: ", 2);
            double price = ReadDouble("Введіть ціну авто (0..5000000): ", 0.0, 5000000.0);
            bool sold = ReadBool("Чи проданий автомобіль? (так/ні): ");

            ids[count] = nextId;
            vins[count] = vin;
            brands[count] = brand;
            modelIds[count] = modelId;
            years[count] = year;
            mileages[count] = mileage;
            colors[count] = color;
            prices[count] = price;
            isSold[count] = sold;

            count++;
            nextId++;

            Console.WriteLine($"Автомобіль успішно додано під номером №{ids[count - 1]}. Записів у сховищі: {count}.");
        }

        // Виводить усі автомобілі таблицею та підсумкову величину теми
        static void ShowAllCars(
            int[] ids, string[] vins, string[] brands, int[] modelIds,
            int[] years, int[] mileages, string[] colors, double[] prices, bool[] isSold,
            int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє. Записів поки немає.");
                return;
            }

            PrintCarsHeader();
            for (int i = 0; i < count; i++)
            {
                PrintSingleCarRow(ids[i], vins[i], brands[i], modelIds[i], years[i], mileages[i], colors[i], prices[i], isSold[i]);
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
            Console.WriteLine($"{"№",4} | {"VIN",-17} | {"Марка",-14} | {"Мод.",4} | {"Рік",4} | {"Пробіг",8} | {"Колір",-12} | {"Ціна",12} | {"Проданий",8}");
            Console.WriteLine(new string('-', 108));
        }

        static void PrintSingleCarRow(int id, string vin, string brand, int modelId, int year, int mileage, string color, double price, bool sold)
        {
            string soldLabel = sold ? "так" : "ні";
            Console.WriteLine($"{id,4} | {vin,-17} | {brand,-14} | {modelId,4} | {year,4} | {mileage,8} | {color,-12} | {price,12:F2} | {soldLabel,8}");
        }

        // Заповнює сховище 6 готовими записами автомобілів для швидкої перевірки
        static void SeedSampleCars(
            int[] ids, string[] vins, string[] brands, int[] modelIds,
            int[] years, int[] mileages, string[] colors, double[] prices, bool[] isSold,
            ref int count, ref int nextId, int capacity)
        {
            string[] sVins = { "WVWZZZ3CZWE123401", "JTNB11HK503049102", "5YJ3E1EA7RF208411", "WBA5A5C57FD901234", "KM8K33A59MU712890", "VF1RFA00465198422" };
            string[] sBrands = { "Volkswagen", "Toyota", "Tesla", "BMW", "Hyundai", "Renault" };
            int[] sModels = { 1, 2, 3, 4, 5, 6 };
            int[] sYears = { 2021, 2022, 2024, 2020, 2023, 2019 };
            int[] sMileages = { 34500, 18200, 4100, 52800, 12900, 76400 };
            string[] sColors = { "Сірий", "Білий", "Синій", "Чорний", "Срібний", "Червоний" };
            double[] sPrices = { 21500.0, 26800.0, 39400.0, 28900.0, 22300.0, 14600.0 };
            bool[] sSold = { false, true, false, true, false, true };

            int added = 0;
            for (int i = 0; i < sVins.Length; i++)
            {
                if (count >= capacity)
                {
                    Console.WriteLine("Сховище досягло максимальної місткості.");
                    break;
                }

                ids[count] = nextId++;
                vins[count] = sVins[i];
                brands[count] = sBrands[i];
                modelIds[count] = sModels[i];
                years[count] = sYears[i];
                mileages[count] = sMileages[i];
                colors[count] = sColors[i];
                prices[count] = sPrices[i];
                isSold[count] = sSold[i];
                count++;
                added++;
            }

            Console.WriteLine($"Додано готових записів: {added}. Усього записів у сховищі: {count}.");
        }

        // Зчитує не порожній текст із перевіркою мінімальної довжини після Trim()
        static string ReadNonEmptyText(string prompt, int minLength)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = (Console.ReadLine() ?? string.Empty).Trim();
                if (text.Length < minLength)
                {
                    Console.WriteLine($"Помилка: значення має містити щонайменше {minLength} символів.");
                    continue;
                }
                return text;
            }
        }

        // Зчитує логічне значення у форматі «так» або «ні» в будь-якому регістрі
        static bool ReadBool(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string answer = (Console.ReadLine() ?? string.Empty).Trim().ToLower();
                if (answer == "так" || answer == "yes" || answer == "y" || answer == "1")
                {
                    return true;
                }
                if (answer == "ні" || answer == "no" || answer == "n" || answer == "0")
                {
                    return false;
                }
                Console.WriteLine("Помилка: введіть «так» або «ні».");
            }
        }

        // Виводить головне меню застосунку на екран
        static void ShowMenu(int count)
        {
            Console.WriteLine($"=== Автосалон (записів: {count}/{Capacity}) ===");
            Console.WriteLine("1 - показати всі записи");
            Console.WriteLine("2 - додати запис");
            Console.WriteLine("3 - знайти за умовою");
            Console.WriteLine("4 - змінити запис");
            Console.WriteLine("5 - видалити запис");
            Console.WriteLine("6 - зведена таблиця (поки не зроблено)");
            Console.WriteLine("7 - зберегти у файл (поки не зроблено)");
            Console.WriteLine("8 - завантажити з файлу (поки не зроблено)");
            Console.WriteLine("9 - експорт у CSV (поки не зроблено)");
            Console.WriteLine("10 - довідник моделей (поки не зроблено)");
            Console.WriteLine("11 - довідка про тему та сутності");
            Console.WriteLine("12 - таблиця вартості авто зі збором (табулювання)");
            Console.WriteLine("13 - таблиця-звіт за марками та періодами");
            Console.WriteLine("14 - заповнити 6 тестовими записами");
            Console.WriteLine("15 - підсумки за сховищем (один прохід)");
            Console.WriteLine("0 - вихід");
            Console.Write("Ваш вибір: ");
        }

        // Виводить довідкову інформацію за темою №16 «Автосалон»
        static void ShowAbout()
        {
            Console.WriteLine("=== Довідка про проєкт ===");
            Console.WriteLine("Тема №16: Автосалон");
            Console.WriteLine("Головна сутність: Автомобіль");
            Console.WriteLine("Довідник: Модель (код, назва, чи активний)");
            Console.WriteLine("Сутність доступу: Користувач");
            Console.WriteLine("Поля головної сутності «Автомобіль»:");
            Console.WriteLine("  1. VIN (string)");
            Console.WriteLine("  2. Марка (string)");
            Console.WriteLine("  3. Код моделі з довідника (int)");
            Console.WriteLine("  4. Рік випуску (int)");
            Console.WriteLine("  5. Пробіг (int)");
            Console.WriteLine("  6. Колір (string)");
            Console.WriteLine("  7. Ціна (double)");
            Console.WriteLine("  8. Чи проданий (bool)");
            Console.WriteLine("Підсумкова величина: середня ціна за марками та кількість авто, проданих за місяць.");
        }

        // Запускає табулювання вартості авто з перевіркою меж введених значень
        static void RunTabulationAction()
        {
            Console.WriteLine("=== Табулювання вартості автомобіля залежно від ставки збору (%) ===");
            double fromRate = ReadDouble("Введіть початкову ставку збору, % (0..50): ", 0.0, 50.0);
            double toRate = ReadDouble("Введіть кінцеву ставку збору, % (0..50): ", fromRate, 50.0);
            double stepRate = ReadDouble("Введіть крок зміни ставки, % (0.1..10): ", 0.1, 10.0);

            Console.WriteLine();
            PrintFeeTabulation(fromRate, toRate, stepRate);
        }

        // Будує таблицю табулювання вартості за трьома параметрами: початок, кінець і крок
        static void PrintFeeTabulation(double fromRate, double toRate, double stepRate)
        {
            double basePrice = 25000.0;
            Console.WriteLine($"{"Ставка, %",10} | {"Сума збору",14} | {"Підсумкова ціна",16}");
            Console.WriteLine(new string('-', 46));

            for (double rate = fromRate; rate <= toRate + 1e-9; rate += stepRate)
            {
                double fee = CalculateFee(basePrice, rate);
                double totalPrice = basePrice + fee;
                Console.WriteLine($"{rate,10:F2} | {fee,14:F2} | {totalPrice,16:F2}");
            }
        }

        // Запускає побудову таблиці продажів за марками та місяцями
        static void RunMatrixReportAction()
        {
            int rows = ReadInt("Введіть кількість марок авто (рядків, 1..20): ", 1, 20);
            int cols = ReadInt("Введіть кількість місяців (стовпців, 1..12): ", 1, 12);

            Console.WriteLine();
            PrintSalesMatrix(rows, cols);
        }

        // Будує таблицю продажів з підсумками по рядках, стовпцях і загальним підсумком
        static void PrintSalesMatrix(int rows, int cols)
        {
            Console.Write($"{"Марка",12}");
            for (int col = 1; col <= cols; col++)
            {
                Console.Write($"{$"Міс.{col}",10}");
            }
            Console.WriteLine($"{"Разом ряд",12}");

            int[] colTotals = new int[cols];
            int grandTotal = 0;

            for (int row = 1; row <= rows; row++)
            {
                int rowTotal = 0;
                Console.Write($"{$"Марка-{row}",12}");

                for (int col = 1; col <= cols; col++)
                {
                    int soldCount = row + col;
                    rowTotal += soldCount;
                    colTotals[col - 1] += soldCount;
                    Console.Write($"{soldCount,10}");
                }

                grandTotal += rowTotal;
                Console.WriteLine($"{rowTotal,12}");
            }

            Console.Write($"{"Разом стовп",12}");
            for (int col = 0; col < cols; col++)
            {
                Console.Write($"{colTotals[col],10}");
            }
            Console.WriteLine($"{grandTotal,12}");
        }

        // Обчислює суму збору за базовою ціною та ставкою у відсотках (нічого не виводить)
        static double CalculateFee(double basePrice, double ratePercent)
        {
            return basePrice * (ratePercent / 100.0);
        }

        // Безпечно зчитує ціле число в межах [min; max] з повторним запитом при помилці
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

        // Безпечно зчитує дійсне число в межах [min; max] з повторним запитом при помилці
        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string raw = Console.ReadLine() ?? string.Empty;
                string normalized = raw.Trim().Replace(',', '.');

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

        // Пауза перед поверненням до головного меню та очищення екрана
        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey(true);
            Console.Clear();
        }
    }
}
