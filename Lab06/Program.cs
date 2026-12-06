using System;
using System.Globalization;
using System.Text;

namespace GameLibrary
{
    internal class Program
    {
        // --- Місткість сховища. Більше за Capacity ігор програма не прийме. ---
        const int Capacity = 100;
        const int MinYear = 1970;     // найраніший допустимий рік виходу
        const int MinRating = 1;      // найнижча оцінка
        const int MaxRating = 10;     // найвища оцінка

        // --- Вісім паралельних масивів: елементи з індексом i разом описують одну гру ---
        static int[] ids = new int[Capacity];                // код гри
        static string[] titles = new string[Capacity];       // назва
        static string[] studios = new string[Capacity];      // студія
        static string[] genres = new string[Capacity];       // жанр
        static int[] releaseYears = new int[Capacity];       // рік виходу
        static decimal[] prices = new decimal[Capacity];     // ціна, грн
        static double[] hoursPlayed = new double[Capacity];  // годин награно
        static int[] ratings = new int[Capacity];            // оцінка від 1 до 10

        static int count = 0;    // скільки перших комірок реально заповнено
        static int nextId = 1;   // лічильник для автонумерації ігор

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Seed();   // демонстраційні дані, щоб не вводити все руками при кожному запуску

            bool running = true;
            while (running)
            {
                Console.WriteLine();
                Console.WriteLine("=== Бібліотека комп'ютерних ігор ===");
                Console.WriteLine("1 — додати гру");
                Console.WriteLine("2 — показати всі ігри");
                Console.WriteLine("3 — знайти гру за номером");
                Console.WriteLine("4 — видалити гру за номером");
                Console.WriteLine("0 — вихід");
                Console.Write("Ваш вибір: ");
                string choice = (Console.ReadLine() ?? "").Trim();

                switch (choice)
                {
                    case "1": AddGame(); break;
                    case "2": PrintAll(); break;
                    case "3": FindById(); break;
                    case "4": DeleteById(); break;
                    case "0": running = false; break;
                    default: Console.WriteLine("Немає такого пункту меню."); break;
                }
            }
            Console.WriteLine("Роботу завершено.");
        }

        // ---------- Запис у першу вільну комірку всіх восьми масивів ----------
        static void Store(string title, string studio, string genre, int year,
                          decimal price, double hours, int rating)
        {
            ids[count] = nextId;
            titles[count] = title;
            studios[count] = studio;
            genres[count] = genre;
            releaseYears[count] = year;
            prices[count] = price;
            hoursPlayed[count] = hours;
            ratings[count] = rating;
            count++;     // зайнятих комірок стало на одну більше
            nextId++;    // наступна гра отримає інший номер
        }

        // ---------- Демонстраційні дані ----------
        static void Seed()
        {
            Store("The Witcher 3", "CD Projekt Red", "RPG", 2015, 499m, 120.5, 10);
            Store("Disco Elysium", "ZA/UM", "RPG", 2019, 429m, 35.0, 9);
            Store("Stardew Valley", "ConcernedApe", "Симулятор", 2016, 199m, 80.0, 9);
        }

        // ---------- Пошук позиції гри за номером: індекс або -1 ----------
        static int IndexOfId(int id)
        {
            for (int i = 0; i < count; i++)   // тільки до count, а не до Capacity
            {
                if (ids[i] == id)
                {
                    return i;
                }
            }
            return -1;
        }

        // ---------- Читання текстового поля: порожній рядок не допускається ----------
        static string? ReadText(string prompt, string emptyMessage)
        {
            Console.Write(prompt);
            string text = (Console.ReadLine() ?? "").Trim();
            if (text.Length == 0)
            {
                Console.WriteLine(emptyMessage);
                return null;
            }
            return text;
        }

        // ---------- Дія 1: додати гру ----------
        static void AddGame()
        {
            if (count >= Capacity)
            {
                Console.WriteLine($"Сховище заповнене: більше за {Capacity} ігор " +
                                  "не вміщується.");
                return;
            }

            Console.WriteLine("--- Нова гра ---");
            string? title = ReadText("Назва: ",
                                     "Назва не може бути порожньою. Гру не додано.");
            if (title == null) { return; }
            string? studio = ReadText("Студія: ",
                                      "Студія не може бути порожньою. Гру не додано.");
            if (studio == null) { return; }
            string? genre = ReadText("Жанр: ",
                                     "Жанр не може бути порожнім. Гру не додано.");
            if (genre == null) { return; }

            Console.Write("Рік виходу: ");
            int maxYear = DateTime.Now.Year + 1;   // допускаємо анонсовані ігри наступного року
            if (!int.TryParse(Console.ReadLine(), out int year)
                || year < MinYear || year > maxYear)
            {
                Console.WriteLine("Рік має бути цілим числом від 1970 до наступного року. " +
                                  "Гру не додано.");
                return;
            }

            Console.Write("Ціна, грн: ");
            // Кому замінюємо на крапку, щоб приймати і 499,50, і 499.50
            string priceText = (Console.ReadLine() ?? "").Trim().Replace(',', '.');
            if (!decimal.TryParse(priceText, NumberStyles.Number, CultureInfo.InvariantCulture,
                                  out decimal price) || price < 0)
            {
                Console.WriteLine("Ціна має бути невід'ємним числом. Гру не додано.");
                return;
            }

            Console.Write("Годин награно: ");
            string hoursText = (Console.ReadLine() ?? "").Trim().Replace(',', '.');
            if (!double.TryParse(hoursText, NumberStyles.Number, CultureInfo.InvariantCulture,
                                 out double hours) || hours < 0)
            {
                Console.WriteLine("Кількість годин має бути невід'ємним числом. " +
                                  "Гру не додано.");
                return;
            }

            Console.Write($"Оцінка (від {MinRating} до {MaxRating}): ");
            if (!int.TryParse(Console.ReadLine(), out int rating)
                || rating < MinRating || rating > MaxRating)
            {
                Console.WriteLine("Оцінка має бути цілим числом від 1 до 10. Гру не додано.");
                return;
            }

            Store(title, studio, genre, year, price, hours, rating);
            Console.WriteLine($"Додано гру №{ids[count - 1]} у позицію {count - 1}. " +
                              $"Зайнято комірок: {count} зі {Capacity}.");
        }

        // ---------- Дія 2: показати всі ігри ----------
        static void PrintAll()
        {
            if (count == 0)
            {
                Console.WriteLine("Ігор поки немає.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine($"{"№",3} | {"Назва",-16} | {"Студія",-17} | {"Жанр",-10} | " +
                              $"{"Рік",4} | {"Ціна",9} | {"Годин",7} | {"Оцінка",6}");
            Console.WriteLine(new string('-', 93));

            decimal totalMoney = 0;   // накопичувач витрачених грошей
            double totalHours = 0;    // накопичувач награних годин
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"{ids[i],3} | {titles[i],-16} | {studios[i],-17} | " +
                                  $"{genres[i],-10} | {releaseYears[i],4} | " +
                                  $"{prices[i],9:F2} | {hoursPlayed[i],7:F1} | {ratings[i],6}");
                totalMoney += prices[i];
                totalHours += hoursPlayed[i];
            }
            Console.WriteLine($"Усього ігор: {count}, витрачено {totalMoney:F2} грн, " +
                              $"награно {totalHours:F1} год.");
            PrintGenreSummary();
        }

        // ---------- Підсумок за жанрами: скільки грошей витрачено і годин награно ----------
        static void PrintGenreSummary()
        {
            Console.WriteLine("Підсумок за жанрами:");
            for (int i = 0; i < count; i++)
            {
                // Жанр обробляємо лише на першому його зустрічанні в списку
                bool alreadySeen = false;
                for (int j = 0; j < i; j++)
                {
                    if (string.Equals(genres[j], genres[i], StringComparison.OrdinalIgnoreCase))
                    {
                        alreadySeen = true;
                        break;
                    }
                }
                if (alreadySeen) { continue; }

                int games = 0;
                decimal money = 0;
                double hours = 0;
                for (int k = 0; k < count; k++)
                {
                    if (string.Equals(genres[k], genres[i], StringComparison.OrdinalIgnoreCase))
                    {
                        games++;
                        money += prices[k];
                        hours += hoursPlayed[k];
                    }
                }
                Console.WriteLine($"  {genres[i],-12} ігор: {games,2}, " +
                                  $"витрачено: {money,9:F2} грн, награно: {hours,7:F1} год");
            }
        }

        // ---------- Дія 3: знайти гру за номером ----------
        static void FindById()
        {
            Console.Write("Номер гри для пошуку: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Номер має бути цілим числом.");
                return;
            }

            int index = IndexOfId(id);
            if (index == -1)
            {
                Console.WriteLine($"Гри №{id} у списку немає.");
                return;
            }

            Console.WriteLine($"Знайдено в позиції {index}:");
            Console.WriteLine($"  назва: {titles[index]}");
            Console.WriteLine($"  студія: {studios[index]}");
            Console.WriteLine($"  жанр: {genres[index]}");
            Console.WriteLine($"  рік виходу: {releaseYears[index]}");
            Console.WriteLine($"  ціна: {prices[index]:F2} грн");
            Console.WriteLine($"  годин награно: {hoursPlayed[index]:F1}");
            Console.WriteLine($"  оцінка: {ratings[index]} з {MaxRating}");
        }

        // ---------- Дія 4: видалити гру за номером (зсувом уліво) ----------
        static void DeleteById()
        {
            Console.Write("Номер гри для видалення: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Номер має бути цілим числом.");
                return;
            }

            int index = IndexOfId(id);
            if (index == -1)
            {
                Console.WriteLine($"Гри №{id} у списку немає.");
                return;
            }

            Console.WriteLine($"Видалено гру №{ids[index]} " +
                              $"({titles[index]}, {studios[index]}).");

            // Зсув уліво: кожен наступний елемент переїжджає на місце попереднього.
            // Робимо це одночасно у ВСІХ восьми масивах, інакше поля переплутаються.
            for (int i = index; i < count - 1; i++)
            {
                ids[i] = ids[i + 1];
                titles[i] = titles[i + 1];
                studios[i] = studios[i + 1];
                genres[i] = genres[i + 1];
                releaseYears[i] = releaseYears[i + 1];
                prices[i] = prices[i + 1];
                hoursPlayed[i] = hoursPlayed[i + 1];
                ratings[i] = ratings[i + 1];
            }
            count--;   // остання комірка більше не входить у робочу частину

            // Прибираємо «хвіст», щоб у вивільненій комірці не лишалося старих даних
            ids[count] = 0;
            titles[count] = "";
            studios[count] = "";
            genres[count] = "";
            releaseYears[count] = 0;
            prices[count] = 0m;
            hoursPlayed[count] = 0;
            ratings[count] = 0;

            Console.WriteLine($"Зайнято комірок: {count} зі {Capacity}.");
        }
    }
}