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
                    case "4":
                    case "5":
                    case "6":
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

            Console.WriteLine($"{"№",4} | {"VIN",-17} | {"Марка",-14} | {"Мод.",4} | {"Рік",4} | {"Пробіг",8} | {"Колір",-12} | {"Ціна",12} | {"Проданий",8}");
            Console.WriteLine(new string('-', 108));

            for (int i = 0; i < count; i++)
            {
                string soldLabel = isSold[i] ? "так" : "ні";
                Console.WriteLine($"{ids[i],4} | {vins[i],-17} | {brands[i],-14} | {modelIds[i],4} | {years[i],4} | {mileages[i],8} | {colors[i],-12} | {prices[i],12:F2} | {soldLabel,8}");
            }

            double avgPrice = CalculateAveragePrice(prices, count);
            int soldCount = CountSoldCars(isSold, count);

            Console.WriteLine();
            Console.WriteLine($"Записів: {count}.");
            Console.WriteLine($"Підсумкова величина: середня ціна авто = {avgPrice:F2}; продано авто = {soldCount}.");
        }

        // Обчислює середню ціну автомобілів (повертає 0 для порожнього сховища)
        static double CalculateAveragePrice(double[] prices, int count)
        {
            if (count == 0)
            {
                return 0.0;
            }

            double sum = 0.0;
            for (int i = 0; i < count; i++)
            {
                sum += prices[i];
            }

            return sum / count;
        }

        // Підраховує кількість проданих автомобілів
        static int CountSoldCars(bool[] isSold, int count)
        {
            int totalSold = 0;
            for (int i = 0; i < count; i++)
            {
                if (isSold[i])
                {
                    totalSold++;
                }
            }

            return totalSold;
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
            Console.WriteLine("3 - знайти за умовою (поки не зроблено)");
            Console.WriteLine("4 - змінити запис (поки не зроблено)");
            Console.WriteLine("5 - видалити запис (поки не зроблено)");
            Console.WriteLine("6 - зведена таблиця (поки не зроблено)");
            Console.WriteLine("7 - зберегти у файл (поки не зроблено)");
            Console.WriteLine("8 - завантажити з файлу (поки не зроблено)");
            Console.WriteLine("9 - експорт у CSV (поки не зроблено)");
            Console.WriteLine("10 - довідник моделей (поки не зроблено)");
            Console.WriteLine("11 - довідка про тему та сутності");
            Console.WriteLine("12 - таблиця вартості авто зі збором (табулювання)");
            Console.WriteLine("13 - таблиця-звіт за марками та періодами");
            Console.WriteLine("14 - заповнити 6 тестовими записами");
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
