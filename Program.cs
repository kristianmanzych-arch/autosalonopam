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

            bool running = true;

            while (running)
            {
                ShowMenu(count, catCount);
                string choice = Console.ReadLine() ?? string.Empty;
                Console.WriteLine();

                switch (choice.Trim())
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

        // Управління довідником моделей: перегляд, додавання з перевіркою унікальності, вимкнення
        static void ManageModelsMenu(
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
            }
            else if (action == 2)
            {
                AddCategory(catIds, catNames, catActive, ref catCount, ref nextCatId, catCapacity);
            }
            else
            {
                DeactivateCategory(catIds, catNames, catActive, catCount);
            }
        }

        static void PrintAllCategories(int[] catIds, string[] catNames, bool[] catActive, int catCount)
        {
            if (catCount == 0)
            {
                Console.WriteLine("Довідник моделей порожній.");
                return;
            }

            Console.WriteLine($"{"Код",5} | {"Назва моделі",-24} | {"Статус",10}");
            Console.WriteLine(new string('-', 45));
            for (int i = 0; i < catCount; i++)
            {
                string status = catActive[i] ? "активна" : "вимкнена";
                Console.WriteLine($"{catIds[i],5} | {catNames[i],-24} | {status,10}");
            }
        }

        static void AddCategory(
            int[] catIds, string[] catNames, bool[] catActive,
            ref int catCount, ref int nextCatId, int catCapacity)
        {
            if (catCount >= catCapacity)
            {
                Console.WriteLine("Довідник заповнений (максимум 20 позицій).");
                return;
            }

            string name = ReadNonEmptyText("Введіть назву моделі: ", 2);
            string normalizedNew = name.ToLower();

            for (int i = 0; i < catCount; i++)
            {
                if (catNames[i].ToLower() == normalizedNew)
                {
                    Console.WriteLine($"Помилка: модель з назвою "{catNames[i]}" уже існує в довіднику.");
                    return;
                }
            }

            catIds[catCount] = nextCatId++;
            catNames[catCount] = name;
            catActive[catCount] = true;
            catCount++;

            Console.WriteLine($"Модель "{name}" додано до довідника (код {catIds[catCount - 1]}).");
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
                    Console.WriteLine($"Модель "{catNames[i]}" вимкнено. Назви в існуючих записах збережуться.");
                    return;
                }
            }

            Console.WriteLine($"Моделі з кодом {targetId} не знайдено.");
        }

        // Повертає назву позиції довідника за її кодом або "(невідома)"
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

        // Повертає індекс позиції в масивах довідника за її кодом або -1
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

        // Виводить перелік активних моделей і зчитує перевірений код активної позиції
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

        // Будує двовимірну зведену таблицю: рядки — моделі довідника, стовпці — умовно-місячні/періодні категорії (4 колонки)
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

        // Виводить зведену таблицю у двовимірному масиві з підсумками по рядках, стовпцях і кутовим підсумком
        static void PrintPivotGrid(double[,] grid, string[] catNames, int catCount, bool sumMode)
        {
            int rows = grid.GetLength(0);
            int cols = grid.GetLength(1);

            string modeTitle = sumMode ? "СУМА ЦІН (у.о.)" : "КІЛЬКІСТЬ АВТО";
            Console.WriteLine($"=== Зведена таблиця за моделями: {modeTitle} ===");
            Console.Write($"{"Модель",-18}");
            for (int j = 0; j < cols; j++)
            {
                Console.Write($"{$"Блок {j + 1}",12}");
            }
            Console.WriteLine($"{"Разом ряд",14}");

            double[] colTotals = new double[cols];
            double grandTotal = 0.0;
            double rowTotalsSum = 0.0;

            for (int i = 0; i < rows; i++)
            {
                double rowTotal = 0.0;
                Console.Write($"{catNames[i],-18}");

                for (int j = 0; j < cols; j++)
                {
                    double val = grid[i, j];
                    rowTotal += val;
                    colTotals[j] += val;
                    Console.Write(sumMode ? $"{val,12:F2}" : $"{(int)val,12}");
                }

                rowTotalsSum += rowTotal;
                grandTotal += rowTotal;
                Console.WriteLine(sumMode ? $"{rowTotal,14:F2}" : $"{(int)rowTotal,14}");
            }

            Console.Write($"{"Разом стовп",-18}");
            double colTotalsSum = 0.0;
            for (int j = 0; j < cols; j++)
            {
                colTotalsSum += colTotals[j];
                Console.Write(sumMode ? $"{colTotals[j],12:F2}" : $"{(int)colTotals[j],12}");
            }
            Console.WriteLine(sumMode ? $"{grandTotal,14:F2}" : $"{(int)grandTotal,14}");

            Console.WriteLine();
            Console.WriteLine(sumMode
                ? $"Перевірка підсумків: сума рядків = {rowTotalsSum:F2}, сума стовпців = {colTotalsSum:F2}, загальний підсумок = {grandTotal:F2}."
                : $"Перевірка підсумків: сума рядків = {(int)rowTotalsSum}, сума стовпців = {(int)colTotalsSum}, загальний підсумок = {(int)grandTotal}.");
        }

        // Запускає зведену таблицю з перемикачем режиму (кількість записів або сума числового поля)
        static void RunPivotGridAction(int[] modelIds, double[] prices, int count, int[] catIds, string[] catNames, int catCount)
        {
            if (catCount == 0)
            {
                Console.WriteLine("Довідник моделей порожній. Спочатку додайте моделі в пункті 10.");
                return;
            }

            if (count == 0)
            {
                Console.WriteLine("Сховище автомобілів порожнє. Спочатку додайте записи.");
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

        // Пошук за частиною тексту або діапазоном ціни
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
            Console.WriteLine("  1 - за частиною марки, моделі або VIN");
            Console.WriteLine("  2 - за діапазоном ціни (від і до)");
            int mode = ReadInt("Ваш вибір (1..2): ", 1, 2);

            if (mode == 1)
            {
                Console.Write("Введіть фрагмент пошуку: ");
                string query = (Console.ReadLine() ?? string.Empty).Trim();
                if (query.Length == 0)
                {
                    Console.WriteLine("Пошуковий запит порожній.");
                    return;
                }

                int found = 0;
                for (int i = 0; i < count; i++)
                {
                    string modName = CategoryName(modelIds[i], catIds, catNames, catCount);
                    if (brands[i].Contains(query) || vins[i].Contains(query) || modName.Contains(query))
                    {
                        if (found == 0)
                        {
                            PrintCarsHeader();
                        }
                        PrintSingleCarRow(ids[i], vins[i], brands[i], modName, years[i], mileages[i], colors[i], prices[i], isSold[i]);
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

        // Зміна запису за номером
        static void UpdateCarById(
            int[] ids, string[] vins, string[] brands, int[] modelIds,
            int[] years, int[] mileages, string[] colors, double[] prices, bool[] isSold,
            int count, int[] catIds, string[] catNames, bool[] catActive, int catCount)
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

            Console.WriteLine($"Редагування запису №{ids[index]} (порожній Enter залишає поле без змін):");

            Console.Write($"VIN [{vins[index]}]: ");
            string vinInput = (Console.ReadLine() ?? string.Empty).Trim();
            if (vinInput.Length > 0) vins[index] = vinInput;

            Console.Write($"Марка [{brands[index]}]: ");
            string brandInput = (Console.ReadLine() ?? string.Empty).Trim();
            if (brandInput.Length > 0) brands[index] = brandInput;

            string currentModelName = CategoryName(modelIds[index], catIds, catNames, catCount);
            Console.Write($"Код активної моделі [{modelIds[index]} — {currentModelName}]: ");
            string modelInput = (Console.ReadLine() ?? string.Empty).Trim();
            if (modelInput.Length > 0)
            {
                if (int.TryParse(modelInput, out int newModelId))
                {
                    int idx = CategoryIndex(newModelId, catIds, catCount);
                    if (idx >= 0 && catActive[idx])
                    {
                        modelIds[index] = newModelId;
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
            string yearInput = (Console.ReadLine() ?? string.Empty).Trim();
            if (yearInput.Length > 0 && int.TryParse(yearInput, out int newYear) && newYear >= 1900 && newYear <= currentYear)
            {
                years[index] = newYear;
            }

            Console.Write($"Пробіг [{mileages[index]}]: ");
            string mileageInput = (Console.ReadLine() ?? string.Empty).Trim();
            if (mileageInput.Length > 0 && int.TryParse(mileageInput, out int newMileage) && newMileage >= 0 && newMileage <= 1000000)
            {
                mileages[index] = newMileage;
            }

            Console.Write($"Колір [{colors[index]}]: ");
            string colorInput = (Console.ReadLine() ?? string.Empty).Trim();
            if (colorInput.Length > 0) colors[index] = colorInput;

            Console.Write($"Ціна [{prices[index]:F2}]: ");
            string priceInput = (Console.ReadLine() ?? string.Empty).Trim().Replace(',', '.');
            if (priceInput.Length > 0 && double.TryParse(priceInput, NumberStyles.Float, CultureInfo.InvariantCulture, out double newPrice) && newPrice >= 0.0 && newPrice <= 5000000.0)
            {
                prices[index] = newPrice;
            }

            string soldText = isSold[index] ? "так" : "ні";
            Console.Write($"Чи проданий [{soldText}] (так/ні): ");
            string soldInput = (Console.ReadLine() ?? string.Empty).Trim().ToLower();
            if (soldInput == "так") isSold[index] = true;
            else if (soldInput == "ні") isSold[index] = false;

            Console.WriteLine($"Запис №{ids[index]} оновлено.");
        }

        // Видалення запису за номером зі зсувом усіх масивів вліво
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

        static int FindIndexById(int[] ids, int count, int targetId)
        {
            for (int i = 0; i < count; i++)
            {
                if (ids[i] == targetId) return i;
            }
            return -1;
        }

        // Однопрохідне обчислення статистики через out-параметри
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

        // Додає автомобіль з вибором активної моделі з довідника
        static void AddCar(
            int[] ids, string[] vins, string[] brands, int[] modelIds,
            int[] years, int[] mileages, string[] colors, double[] prices, bool[] isSold,
            ref int count, ref int nextId, int capacity,
            int[] catIds, string[] catNames, bool[] catActive, int catCount)
        {
            if (count >= capacity)
            {
                Console.WriteLine("Сховище заповнене (максимум 100 записів). Додавання неможливе.");
                return;
            }

            int activeModelId = ReadActiveCategoryId(catIds, catNames, catActive, catCount);
            if (activeModelId == -1)
            {
                Console.WriteLine("У довіднику немає активних моделей. Спочатку додайте або активуйте модель у пункті 10.");
                return;
            }

            int currentYear = DateTime.Now.Year;
            string vin = ReadNonEmptyText("Введіть VIN-код авто: ", 5);
            string brand = ReadNonEmptyText("Введіть марку авто: ", 2);
            int year = ReadInt($"Введіть рік випуску (1900..{currentYear}): ", 1900, currentYear);
            int mileage = ReadInt("Введіть пробіг, км (0..1000000): ", 0, 1000000);
            string color = ReadNonEmptyText("Введіть колір авто: ", 2);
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
        }

        // Виводить усі автомобілі таблицею з підстановкою назви моделі з довідника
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
            Console.WriteLine($"{"№",4} | {"VIN",-17} | {"Марка",-12} | {"Модель",-16} | {"Рік",4} | {"Пробіг",8} | {"Колір",-11} | {"Ціна",11} | {"Проданий",8}");
            Console.WriteLine(new string('-', 114));
        }

        static void PrintSingleCarRow(int id, string vin, string brand, string modelTitle, int year, int mileage, string color, double price, bool sold)
        {
            string soldLabel = sold ? "так" : "ні";
            Console.WriteLine($"{id,4} | {vin,-17} | {brand,-12} | {modelTitle,-16} | {year,4} | {mileage,8} | {color,-11} | {price,11:F2} | {soldLabel,8}");
        }

        // Заповнює довідник моделей (5 позицій) та сховище автомобілів (6 записів)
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
                bool exists = false;
                for (int k = 0; k < catCount; k++)
                {
                    if (catNames[k].ToLower() == sampleModels[m].ToLower())
                    {
                        exists = true;
                        break;
                    }
                }
                if (!exists)
                {
                    catIds[catCount] = nextCatId++;
                    catNames[catCount] = sampleModels[m];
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
                vins[count] = sVins[i];
                brands[count] = sBrands[i];
                modelIds[count] = sModelCodes[i];
                years[count] = sYears[i];
                mileages[count] = sMileages[i];
                colors[count] = sColors[i];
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
                string text = (Console.ReadLine() ?? string.Empty).Trim();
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
                string answer = (Console.ReadLine() ?? string.Empty).Trim().ToLower();
                if (answer == "так" || answer == "yes" || answer == "y" || answer == "1") return true;
                if (answer == "ні" || answer == "no" || answer == "n" || answer == "0") return false;
                Console.WriteLine("Помилка: введіть «так» або «ні».");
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
            Console.WriteLine("15 - підсумки за сховищем (один прохід)");
            Console.WriteLine("0 - вихід");
            Console.Write("Ваш вибір: ");
        }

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
            Console.WriteLine($"{"Ставка, %",10} | {"Сума збору",14} | {"Підсумкова ціна",16}");
            Console.WriteLine(new string('-', 46));

            for (double rate = fromRate; rate <= toRate + 1e-9; rate += stepRate)
            {
                double fee = CalculateFee(basePrice, rate);
                double totalPrice = basePrice + fee;
                Console.WriteLine($"{rate,10:F2} | {fee,14:F2} | {totalPrice,16:F2}");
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

        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey(true);
            Console.Clear();
        }
    }
}
