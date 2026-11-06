using System;
using System.Text;

namespace AutoSalon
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
                // Головне меню застосунку за структурою наскрізного проєкту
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
                Console.WriteLine("0 - вихід");
                Console.Write("Ваш вибір: ");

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
                        // Пункти майбутніх лабораторних робіт залишаються у меню із заглушкою
                        Console.WriteLine("Поки не зроблено.");
                        Pause();
                        break;

                    case "11":
                        // Довідка за темою №16 «Автосалон» з переліком полів та типів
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
                        Pause();
                        break;

                    case "12":
                        // Табулювання вартості авто (базова ціна 25000) при зміні ставки збору від 0% до 7%
                        Console.WriteLine("=== Табулювання вартості автомобіля залежно від ставки збору (%) ===");
                        double basePrice = 25000.0;
                        double fromRate = 0.0;
                        double toRate = 7.0;
                        double stepRate = 1.0;

                        Console.WriteLine($"{"Ставка, %",10} | {"Сума збору",14} | {"Підсумкова ціна",16}");
                        Console.WriteLine(new string('-', 46));

                        for (double rate = fromRate; rate <= toRate + 1e-9; rate += stepRate)
                        {
                            double fee = basePrice * (rate / 100.0);
                            double totalPrice = basePrice + fee;
                            Console.WriteLine($"{rate,10:F2} | {fee,14:F2} | {totalPrice,16:F2}");
                        }

                        Pause();
                        break;

                    case "13":
                        // Таблиця з двома входами вкладеними циклами та підсумками по рядках і стовпцях
                        Console.Write("Введіть кількість марок авто (рядків): ");
                        string rowsInput = Console.ReadLine() ?? string.Empty;
                        Console.Write("Введіть кількість місяців (стовпців): ");
                        string colsInput = Console.ReadLine() ?? string.Empty;

                        if (!int.TryParse(rowsInput.Trim(), out int rows) ||
                            !int.TryParse(colsInput.Trim(), out int cols) ||
                            rows <= 0 || cols <= 0)
                        {
                            Console.WriteLine("Помилка: кількість рядків і стовпців має бути цілим додатним числом.");
                            Pause();
                            break;
                        }

                        Console.WriteLine();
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
                            // Лічильник підсумку рядка оголошується всередині зовнішнього циклу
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

        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey(true);
            Console.Clear();
        }
    }
}
