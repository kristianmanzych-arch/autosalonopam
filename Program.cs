using System;
using System.Globalization;
using System.Text;

namespace AutoSalon
{
    internal class Program
    {
        const int Capacity = 100;
        const int CatCapacity = 20;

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

            int[] catIds = new int[CatCapacity];
            string[] catNames = new string[CatCapacity];
            bool[] catActive = new bool[CatCapacity];
            int catCount = 0;
            int nextCatId = 1;

            bool running = true;

            while (running)
            {
                ShowMenu(count, catCount);
                string choice = Normalize(Console.ReadLine());
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        ShowAllCars(ids, vins, brands, modelIds, years, mileages, colors, prices, isSold, count, catIds, catNames, catCount);
                        Pause();
                        break;

                    case "2":
                        AddCar(ids, vins, brands, modelIds, years, mileages, colors, prices, isSold, ref count, ref nextId, Capacity, catIds, catNames, catActive, catCount);
                        Pause();
                        break;

                    case "3":
                        SearchCarsMenu(ids, vins, brands, modelIds, years, mileages, colors, prices, isSold, count, catIds, catNames, catCount);
                        Pause();
                        break;

                    case "4":
                        UpdateCarById(ids, vins, brands, modelIds, years, mileages, colors, prices, isSold, count, catIds, catNames, catActive, catCount);
                        Pause();
                        break;

                    case "5":
                        DeleteCarById(ids, vins, brands, modelIds, years, mileages, colors, prices, isSold, ref count);
                        Pause();
                        break;

                    case "6":
                        RunPivotGridAction(modelIds, prices, count, catIds, catNames, catCount);
                        Pause();
                        break;

                    case "7":
                    case "8":
                    case "9":
                        Console.WriteLine("Поки не зроблено.");
                        Pause();
                        break;

                    case "10":
                        ManageModelsMenu(catIds, catNames, catActive, ref catCount, ref nextCatId, CatCapacity);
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
                        SeedSampleData(ids, vins, brands, modelIds, years, mileages, colors, prices, isSold, ref count, ref nextId, Capacity, catIds, catNames, catActive, ref catCount, ref nextCatId, CatCapacity);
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
            if (text.Length <= width) return text.PadRight(width);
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
                if (char.IsLetter(c)) letterCount++;
                else if (c == '\'' || c == '’' || c == '-' || c == ' ') { }
                else return false;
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

        static void ManageModelsMenu(int[] catIds, string[] catNames, bool[] catActive, ref int catCount, ref int nextCatId, int catCapacity)
        {
            Console.WriteLine("=== Довідник моделей ===");
            Console.WriteLine("1 - переглянути всі моделі");
            Console.WriteLine("2 - додати нову модель");
            Console.WriteLine("3 - вимкнути модель (без видалення старих записів)");
            int action = ReadInt("Оберіть дію (1..3): ", 1, 3);
            Console.WriteLine();

            if (action == 1) PrintAllCategories(catIds, catNames, catActive, catCount);
            else if (action == 2) AddCategory(catIds, catNames, catActive, ref catCount, ref nextCatId, catCapacity);
            else DeactivateCategory(catIds, catNames, catActive, catCount);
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

        static void AddCategory(int[] catIds, string[] catNames, bool[] catActive, ref int catCount, ref int nextCatId, int catCapacity)
        {
            if (catCount >= catCapacity)
            {
                Console.WriteLine("Довідник заповнений (максимум 20 позицій).");
                return;
            }
            string name = ReadValidatedName("Введіть назву моделі: ", 2, 30);
            for (int i = 0; i < catCount; i++)
            {
                if (string.Equals(catNames[i], name, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine($"Помилка: модель з назвою «{catNames[i]}» уже існує в довіднику.");
                    return;
                }
            }
            catIds[catCount] = nextCatId++;
            catNames[catCount] = name;
            catActive[catCount] = true;
            catCount++;
            Console.WriteLine($"Модель «{name}» додано до довідника (код {catIds[catCount - 1]}).");
        }

        static void DeactivateCategory(int[] catIds, string[] catNames, bool[] catActive, int catCount)
        {
            if (catCount == 0)
            {
                Console.WriteLine("Довідник порожній.");
                return;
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
                        return;
                    }
                    catActive[i] = false;
                    Console.WriteLine($"Модель «{catNames[i]}» вимкнено. Назви в існуючих записах збережуться.");
                    return;
                }
            }
            Console.WriteLine($"Моделі з кодом {targetId} не знайдено.");
        }

        static string CategoryName(int id, int[] catIds, string[] catNames, int catCount)
        {
            for (int i = 0; i < catCount; i++)
            {
                if (catIds[i] == id) return catNames[i];
            }
            return "(невідома)";
        }

        static int CategoryIndex(int id, int[] catIds, int catCount)
        {
            for (int i = 0; i < catCount; i++)
            {
                if (catIds[i] == id) return i;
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
            if (activeTotal == 0) return -1;
            while (true)
            {
                int selectedId = ReadInt("Оберіть код активної моделі з переліку: ", 1, int.MaxValue);
                int idx = CategoryIndex(selectedId, catIds, catCount);
                if (idx >= 0 && catActive[idx]) return selectedId;
                Console.WriteLine("Помилка: оберіть код існуючої та активної моделі.");
            }
        }

        static double[,] BuildPivotGrid(int[] modelIds, double[] prices, int count, int[] catIds, int catCount, bool sumMode)
        {
            const int colsCount = 4;
            double[,] grid = new double[catCount, colsCount];
            for (int k = 0; k < count; k++)
            {
                int row = CategoryIndex(modelIds[k], catIds, catCount);
                int col = k % colsCount;
                if (row >= 0 && col >= 0) grid[row, col] += sumMode ? prices[k] : 1.0;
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
            for (int j = 0; j < cols; j++) Console.Write(Fit($"Блок {j + 1}", 12));
            Console.WriteLine(Fit("Разом ряд", 14));

            double[] colTotals = new double[cols];
            double grandTotal = 0.0;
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
                grandTotal += rowTotal;
                Console.WriteLine(sumMode ? Fit(rowTotal.ToString("F2", CultureInfo.InvariantCulture), 14) : Fit(((int)rowTotal).ToString(), 14));
            }
            Console.Write(Fit("Разом стовп", 18));
            for (int j = 0; j < cols; j++) Console.Write(sumMode ? Fit(colTotals[j].ToString("F2", CultureInfo.InvariantCulture), 12) : Fit(((int)colTotals[j]).ToString(), 12));
            Console.WriteLine(sumMode ? Fit(grandTotal.ToString("F2", CultureInfo.InvariantCulture), 14) : Fit(((int)grandTotal).ToString(), 14));
        }

        static void RunPivotGridAction(int[] modelIds, double[] prices, int count, int[] catIds, string[] catNames, int catCount)
        {
            if (catCount == 0 || count == 0)
            {
                Console.WriteLine("Недостатньо даних для зведеної таблиці.");
                return;
            }
            int modeChoice = ReadInt("Режим (1 - кількість, 2 - сума цін): ", 1, 2);
            double[,] grid = BuildPivotGrid(modelIds, prices, count, catIds, catCount, modeChoice == 2);
            PrintPivotGrid(grid, catNames, catCount, modeChoice == 2);
        }

        static bool MatchesField(string fieldValue, string query, bool startsWithOnly)
        {
            return startsWithOnly
                ? fieldValue.StartsWith(query, StringComparison.OrdinalIgnoreCase)
                : fieldValue.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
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
                Console.Write("Введіть пошуковий запит: ");
                string query = Normalize(Console.ReadLine());
                if (query.Length == 0)
                {
                    Console.WriteLine("Порожній пошуковий запит. Пошук не виконано.");
                    return;
                }

                Console.WriteLine("Режим збігу: 1 - будь-де в рядку, 2 - лише з початку значення");
                bool startsWithOnly = ReadInt("Ваш вибір (1..2): ", 1, 2) == 2;

                int found = 0;
                for (int i = 0; i < count; i++)
                {
                    string modName = CategoryName(modelIds[i], catIds, catNames, catCount);
                    string matchedFields = string.Empty;
                    if (MatchesField(brands[i], query, startsWithOnly)) matchedFields += (matchedFields.Length > 0 ? ", " : "") + "Марка";
                    if (MatchesField(modName, query, startsWithOnly)) matchedFields += (matchedFields.Length > 0 ? ", " : "") + "Модель";
                    if (MatchesField(colors[i], query, startsWithOnly)) matchedFields += (matchedFields.Length > 0 ? ", " : "") + "Колір";
                    if (MatchesField(vins[i], query, startsWithOnly)) matchedFields += (matchedFields.Length > 0 ? ", " : "") + "VIN";

                    if (matchedFields.Length > 0)
                    {
                        if (found == 0)
                        {
                            Console.WriteLine($"{Fit("№", 4)} | {Fit("VIN", 17)} | {Fit("Марка", 14)} | {Fit("Модель", 16)} | {Fit("Колір", 12)} | {Fit("Ціна", 11)} | {Fit("Збіг у полі", 22)}");
                            Console.WriteLine(new string('-', 108));
                        }
                        Console.WriteLine($"{Fit(ids[i].ToString(), 4)} | {Fit(vins[i], 17)} | {Fit(brands[i], 14)} | {Fit(modName, 16)} | {Fit(colors[i], 12)} | {Fit(prices[i].ToString("F2", CultureInfo.InvariantCulture), 11)} | {Fit(matchedFields, 22)}");
                        found++;
                    }
                }
                Console.WriteLine(found == 0 ? $"За запитом «{query}» нічого не знайдено." : $"Знайдено записів: {found}.");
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
                        if (found == 0) PrintCarsHeader();
                        PrintSingleCarRow(ids[i], vins[i], brands[i], CategoryName(modelIds[i], catIds, catNames, catCount), years[i], mileages[i], colors[i], prices[i], isSold[i]);
                        found++;
                    }
                }
                Console.WriteLine(found == 0 ? "Автомобілів у діапазоні не знайдено." : $"Знайдено записів: {found}.");
            }
        }

        static void UpdateCarById(
            int[] ids, string[] vins, string[] brands, int[] modelIds,
            int[] years, int[] mileages, string[] colors, double[] prices, bool[] isSold,
            int count, int[] catIds, string[] catNames, bool[] catActive, int catCount)
        {
            if (count == 0) { Console.WriteLine("Сховище порожнє."); return; }
            int targetId = ReadInt("Введіть номер запису для зміни: ", 1, int.MaxValue);
            int index = FindIndexById(ids, count, targetId);
            if (index == -1) { Console.WriteLine($"Запису з номером №{targetId} не знайдено."); return; }

            Console.Write($"VIN [{vins[index]}]: ");
            string vinInput = Normalize(Console.ReadLine());
            if (vinInput.Length > 0) vins[index] = vinInput;

            Console.Write($"Марка [{brands[index]}]: ");
            string brandInput = Normalize(Console.ReadLine());
            if (brandInput.Length > 0 && IsValidNameOrBrand(brandInput)) brands[index] = brandInput;

            Console.Write($"Колір [{colors[index]}]: ");
            string colorInput = Normalize(Console.ReadLine());
            if (colorInput.Length > 0 && IsValidNameOrBrand(colorInput)) colors[index] = colorInput;

            Console.Write($"Ціна [{prices[index]:F2}]: ");
            string priceInput = Normalize(Console.ReadLine()).Replace(',', '.');
            if (priceInput.Length > 0 && double.TryParse(priceInput, NumberStyles.Float, CultureInfo.InvariantCulture, out double newPrice) && newPrice >= 0.0)
                prices[index] = newPrice;

            Console.WriteLine($"Запис №{ids[index]} оновлено.");
        }

        static void DeleteCarById(
            int[] ids, string[] vins, string[] brands, int[] modelIds,
            int[] years, int[] mileages, string[] colors, double[] prices, bool[] isSold,
            ref int count)
        {
            if (count == 0) { Console.WriteLine("Сховище порожнє."); return; }
            int targetId = ReadInt("Введіть номер запису для видалення: ", 1, int.MaxValue);
            int index = FindIndexById(ids, count, targetId);
            if (index == -1) { Console.WriteLine($"Запис із номером №{targetId} не знайдено."); return; }

            for (int i = index; i < count - 1; i++)
            {
                ids[i] = ids[i + 1]; vins[i] = vins[i + 1]; brands[i] = brands[i + 1];
                modelIds[i] = modelIds[i + 1]; years[i] = years[i + 1]; mileages[i] = mileages[i + 1];
                colors[i] = colors[i + 1]; prices[i] = prices[i + 1]; isSold[i] = isSold[i + 1];
            }
            count--;
            Console.WriteLine($"Запис №{targetId} видалено.");
        }

        static int FindIndexById(int[] ids, int count, int targetId)
        {
            for (int i = 0; i < count; i++) if (ids[i] == targetId) return i;
            return -1;
        }

        static void ShowSummaryReport(int[] ids, string[] brands, double[] prices, bool[] isSold, int count)
        {
            if (count == 0) { Console.WriteLine("Сховище порожнє."); return; }
            double sum = 0; int sold = 0;
            for (int i = 0; i < count; i++) { sum += prices[i]; if (isSold[i]) sold++; }
            Console.WriteLine($"Записів: {count}, продано: {sold}, середня ціна: {sum / count:F2}");
        }

        static void AddCar(
            int[] ids, string[] vins, string[] brands, int[] modelIds,
            int[] years, int[] mileages, string[] colors, double[] prices, bool[] isSold,
            ref int count, ref int nextId, int capacity,
            int[] catIds, string[] catNames, bool[] catActive, int catCount)
        {
            if (count >= capacity) { Console.WriteLine("Сховище заповнене."); return; }
            int activeModelId = ReadActiveCategoryId(catIds, catNames, catActive, catCount);
            if (activeModelId == -1) { Console.WriteLine("Немає активних моделей."); return; }

            int currentYear = DateTime.Now.Year;
            string vin = ReadNonEmptyText("Введіть VIN-код авто: ", 5);
            string brand = ReadValidatedName("Введіть марку авто: ", 2, 25);
            int year = ReadInt($"Введіть рік випуску (1900..{currentYear}): ", 1900, currentYear);
            int mileage = ReadInt("Введіть пробіг, км (0..1000000): ", 0, 1000000);
            string color = ReadValidatedName("Введіть колір авто: ", 2, 20);
            double price = ReadDouble("Введіть ціну авто (0..5000000): ", 0.0, 5000000.0);
            bool sold = ReadBool("Чи проданий автомобіль? (так/ні): ");

            ids[count] = nextId++;
            vins[count] = vin;
            brands[count] = brand;
            modelIds[count] = activeModelId;
            years[count] = year;
            mileages[count] = mileage;
            colors[count] = color;
            prices[count] = price;
            isSold[count] = sold;
            count++;
            Console.WriteLine($"Автомобіль додано під номером №{ids[count - 1]}.");
        }

        static void ShowAllCars(
            int[] ids, string[] vins, string[] brands, int[] modelIds,
            int[] years, int[] mileages, string[] colors, double[] prices, bool[] isSold,
            int count, int[] catIds, string[] catNames, int catCount)
        {
            if (count == 0) { Console.WriteLine("Сховище порожнє."); return; }
            PrintCarsHeader();
            for (int i = 0; i < count; i++)
            {
                PrintSingleCarRow(ids[i], vins[i], brands[i], CategoryName(modelIds[i], catIds, catNames, catCount), years[i], mileages[i], colors[i], prices[i], isSold[i]);
            }
        }

        static void PrintCarsHeader()
        {
            Console.WriteLine($"{Fit("№", 4)} | {Fit("VIN", 17)} | {Fit("Марка", 14)} | {Fit("Модель", 16)} | {Fit("Рік", 4)} | {Fit("Пробіг", 8)} | {Fit("Колір", 12)} | {Fit("Ціна", 11)} | {Fit("Проданий", 8)}");
            Console.WriteLine(new string('-', 116));
        }

        static void PrintSingleCarRow(int id, string vin, string brand, string modelTitle, int year, int mileage, string color, double price, bool sold)
        {
            Console.WriteLine($"{Fit(id.ToString(), 4)} | {Fit(vin, 17)} | {Fit(brand, 14)} | {Fit(modelTitle, 16)} | {Fit(year.ToString(), 4)} | {Fit(mileage.ToString(), 8)} | {Fit(color, 12)} | {Fit(price.ToString("F2", CultureInfo.InvariantCulture), 11)} | {Fit(sold ? "так" : "ні", 8)}");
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
                catIds[catCount] = nextCatId++;
                catNames[catCount] = sampleModels[m];
                catActive[catCount] = true;
                catCount++;
            }
            string[] sVins = { "WVWZZZ3CZWE123401", "JTNB11HK503049102", "5YJ3E1EA7RF208411", "WBA5A5C57FD901234", "KM8K33A59MU712890", "WVWZZZ3CZWE123999" };
            string[] sBrands = { "Volkswagen", "Toyota", "Tesla", "BMW", "Hyundai", "Volkswagen" };
            int[] sModelCodes = { 1, 2, 3, 4, 5, 1 };
            int[] sYears = { 2021, 2022, 2024, 2020, 2023, 2019 };
            int[] sMileages = { 34500, 18200, 4100, 52800, 12900, 61000 };
            string[] sColors = { "Сірий", "Білий", "Синій", "Чорний", "Срібний", "Темно-синій" };
            double[] sPrices = { 21500.0, 26800.0, 39400.0, 28900.0, 22300.0, 18400.0 };
            bool[] sSold = { false, true, false, true, false, true };

            for (int i = 0; i < sVins.Length && count < capacity; i++)
            {
                ids[count] = nextId++; vins[count] = sVins[i]; brands[count] = sBrands[i];
                modelIds[count] = sModelCodes[i]; years[count] = sYears[i]; mileages[count] = sMileages[i];
                colors[count] = sColors[i]; prices[count] = sPrices[i]; isSold[count] = sSold[i];
                count++;
            }
            Console.WriteLine($"Заповнено тестовими даними (усього авто: {count}).");
        }

        static string ReadNonEmptyText(string prompt, int minLength)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = Normalize(Console.ReadLine());
                if (text.Length >= minLength) return text;
                Console.WriteLine($"Помилка: потрібно щонайменше {minLength} символів.");
            }
        }

        static bool ReadBool(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string a = Normalize(Console.ReadLine()).ToLower();
                if (a == "так" || a == "1") return true;
                if (a == "ні" || a == "0") return false;
                Console.WriteLine("Введіть «так» або «ні».");
            }
        }

        static void ShowMenu(int count, int catCount)
        {
            Console.WriteLine($"=== Автосалон (авто: {count}/{Capacity}, моделей: {catCount}/{CatCapacity}) ===");
            Console.WriteLine("1 - показати всі записи");
            Console.WriteLine("2 - додати запис");
            Console.WriteLine("3 - знайти за умовою");
            Console.WriteLine("4 - змінити запис");
            Console.WriteLine("5 - видалити запис");
            Console.WriteLine("6 - зведена таблиця");
            Console.WriteLine("7 - зберегти у файл (поки не зроблено)");
            Console.WriteLine("8 - завантажити з файлу (поки не зроблено)");
            Console.WriteLine("9 - експорт у CSV (поки не зроблено)");
            Console.WriteLine("10 - довідник моделей");
            Console.WriteLine("11 - довідка про тему та сутності");
            Console.WriteLine("12 - таблиця вартості авто зі збором (табулювання)");
            Console.WriteLine("13 - таблиця-звіт за марками та періодами");
            Console.WriteLine("14 - заповнити довідник і 6 тестових авто");
            Console.WriteLine("15 - підсумки за сховищем");
            Console.WriteLine("0 - вихід");
            Console.Write("Ваш вибір: ");
        }

        static void ShowAbout() => Console.WriteLine("Тема №16: Автосалон (ЛР №13: нормалізація рядків, Fit, пошук без регістру).");
        static void RunTabulationAction() => Console.WriteLine("Табулювання вартості авто зі збором.");
        static void RunMatrixReportAction() => Console.WriteLine("Звіт за марками та періодами.");

        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Normalize(Console.ReadLine()), out int v) && v >= min && v <= max) return v;
                Console.WriteLine($"Введіть ціле число від {min} до {max}.");
            }
        }

        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string s = Normalize(Console.ReadLine()).Replace(',', '.');
                if (double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out double v) && v >= min && v <= max) return v;
                Console.WriteLine($"Введіть число від {min} до {max}.");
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
