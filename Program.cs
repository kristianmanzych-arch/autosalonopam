using System;
using System.Globalization;
using System.Text;

namespace AutoSalon
{
    internal class Program
    {
        const int SampleCapacity = 100;

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            // Масив значень (наприклад, цін авто) та лічильник оголошені в Main і передаються параметрами
            double[] prices = new double[SampleCapacity];
            int count = 0;

            bool running = true;

            while (running)
            {
                ShowMenu();
                string choice = Console.ReadLine() ?? string.Empty;
                Console.WriteLine();

                switch (choice.Trim())
                {
                    case "1":
                    case "2":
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
                        double newValue = ReadDouble("Введіть значення ціни (0..1000000): ", 0.0, 1000000.0);
                        AddValue(prices, ref count, newValue, SampleCapacity);
                        Console.WriteLine($"Поточний лічильник у Main: {count}");
                        Pause();
                        break;

                    case "15":
                        PrintValuesTable(prices, count);
                        Pause();
                        break;

                    case "16":
                        int indexToRemove = ReadInt("Введіть індекс елемента для видалення: ", 0, SampleCapacity - 1);
                        RemoveAt(prices, ref count, indexToRemove);
                        Pause();
                        break;

                    case "17":
                        ShowStatistics(prices, count);
                        Pause();
                        break;

                    case "18":
                        DemonstrateValueVsReference();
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

        // Додає значення в масив і збільшує лічильник через ref
        static void AddValue(double[] values, ref int count, double newValue, int capacity)
        {
            if (count >= capacity)
            {
                Console.WriteLine("Сховище заповнене.");
                return;
            }

            values[count] = newValue;
            count++;
            Console.WriteLine($"Додано значення {newValue:F2}. Записів: {count}.");
        }

        // Виводить вміст масиву до count таблицею з номерами позицій
        static void PrintValuesTable(double[] values, int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Масив порожній.");
                return;
            }

            Console.WriteLine($"{"№",6} | {"Значення",14}");
            Console.WriteLine(new string('-', 24));
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"{i,6} | {values[i],14:F2}");
            }
            Console.WriteLine($"Усього елементів: {count}");
        }

        // Видаляє елемент за індексом зі зсувом решти вліво та зменшує лічильник через ref
        static void RemoveAt(double[] values, ref int count, int index)
        {
            if (index < 0 || index >= count)
            {
                Console.WriteLine("Неправильний номер елемента. Змін не виконано.");
                return;
            }

            for (int i = index; i < count - 1; i++)
            {
                values[i] = values[i + 1];
            }

            count--;
            Console.WriteLine($"Елемент за індексом {index} видалено. Залишилось: {count}.");
        }

        // Обчислює найбільше значення та його індекс через out-параметри
        static void FindMaxValue(double[] values, int count, out double maxValue, out int maxIndex)
        {
            maxValue = values[0];
            maxIndex = 0;

            for (int i = 1; i < count; i++)
            {
                if (values[i] > maxValue)
                {
                    maxValue = values[i];
                    maxIndex = i;
                }
            }
        }

        // Виводить статистику масиву, перевіряючи випадок порожнього набору
        static void ShowStatistics(double[] values, int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Немає даних для статистики: набір порожній.");
                return;
            }

            double sum = 0.0;
            for (int i = 0; i < count; i++)
            {
                sum += values[i];
            }

            double average = sum / count;
            FindMaxValue(values, count, out double maxVal, out int maxIdx);

            Console.WriteLine($"Кількість елементів: {count}");
            Console.WriteLine($"Сума: {sum:F2}");
            Console.WriteLine($"Середнє значення: {average:F2}");
            Console.WriteLine($"Найбільше значення: {maxVal:F2} (індекс {maxIdx})");
        }

        // Демонструє різницю між передаванням значимого типу за значенням та зміною елемента масиву
        static void DemonstrateValueVsReference()
        {
            int number = 50;
            Console.WriteLine($"До виклику TryModifyInt: number = {number}");
            TryModifyInt(number);
            Console.WriteLine($"Після виклику TryModifyInt: number = {number} (значення в Main не змінилось)");

            double[] demoArray = new double[] { 15000.0, 22000.0 };
            Console.WriteLine($"До виклику ModifyFirstArrayElement: demoArray[0] = {demoArray[0]:F2}");
            ModifyFirstArrayElement(demoArray);
            Console.WriteLine($"Після виклику ModifyFirstArrayElement: demoArray[0] = {demoArray[0]:F2} (зміна елемента масиву видна ззовні)");
        }

        // Намагається змінити параметр значимого типу без ref — змінюється лише копія
        static void TryModifyInt(int value)
        {
            value += 100;
        }

        // Змінює елемент масиву за посиланням на масив у пам'яті
        static void ModifyFirstArrayElement(double[] arr)
        {
            if (arr.Length > 0)
            {
                arr[0] += 2500.0;
            }
        }

        // Виводить головне меню застосунку на екран
        static void ShowMenu()
        {
            Console.WriteLine("=== Автосалон ===");
            Console.WriteLine("1 - показати всі записи (поки не зроблено)");
            Console.WriteLine("2 - додати запис (поки не зроблено)");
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
            Console.WriteLine("14 - додати значення (робочий масив ЛР9)");
            Console.WriteLine("15 - показати масив значень (ЛР9)");
            Console.WriteLine("16 - видалити значення за індексом (ЛР9)");
            Console.WriteLine("17 - показати статистику масиву (ЛР9)");
            Console.WriteLine("18 - дослід: значимий тип vs посилальний масив (ЛР9)");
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
