using System;
using System.Collections.Generic;
using System.Text;

namespace FlowerStoreLab4
{
    class Program
    {
        // ------------------ КОЛЕКЦІЇ ------------------
        static List<Flowers> flowers = new List<Flowers>();
        static List<string> systemLog = new List<string>();

        static double[] purchaseHistory = new double[200];
        static int purchaseIndex = 0;

        // ------------------ ЛІЧИЛЬНИКИ ------------------
        static int flowerIdCounter = 0;
        const int MAX_FLOWERS = 100;

        // ------------------ ПОКУПКА ------------------
        static double lastTotalPrice = 0;
        static double lastDiscount = 0;
        static DateTime lastPurchaseDate;

        // ======================================================
        // MAIN
        // ======================================================
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Login();
            SeedTestData();
            MainMenu();
        }

        // ======================================================
        // АВТОРИЗАЦІЯ
        // ======================================================
        static void Login()
        {
            string correctLogin = "admin";
            string correctPassword = "1234";
            int attempts = 3;

            while (attempts > 0)
            {
                Console.Clear();
                Console.WriteLine("========= ВХІД У СИСТЕМУ =========");
                Console.Write("Логін: ");
                string login = Console.ReadLine();
                Console.Write("Пароль: ");
                string password = Console.ReadLine();

                if (login == correctLogin && password == correctPassword)
                {
                    systemLog.Add("Успішний вхід у систему");
                    return;
                }

                attempts--;
                Console.WriteLine($"Помилка. Спроб залишилось: {attempts}");
                Console.ReadKey();
            }

            Console.WriteLine("Доступ заборонено.");
            Environment.Exit(0);
        }

        // ======================================================
        // ГОЛОВНЕ МЕНЮ
        // ======================================================
        static void MainMenu()
        {
            bool work = true;

            while (work)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("============== КВІТКОВИЙ МАГАЗИН ==============");
                Console.ResetColor();

                Console.WriteLine("1. Покупка квітів");
                Console.WriteLine("2. Додати квіти на склад");
                Console.WriteLine("3. Управління складом");
                Console.WriteLine("4. Аналітика та статистика");
                Console.WriteLine("5. Звіт (чек)");
                Console.WriteLine("6. Журнал дій");
                Console.WriteLine("7. Додаткові операції");
                Console.WriteLine("0. Вихід");
                Console.Write("Ваш вибір: ");

                int choice = ReadInt();

                switch (choice)
                {
                    case 1: PurchaseMenu(); break;
                    case 2: AddFlowersMenu(); break;
                    case 3: InventoryMenu(); break;
                    case 4: StatisticsMenu(); break;
                    case 5: PrintReceipt(); break;
                    case 6: ShowLog(); break;
                    case 7: ExtraMenu(); break;
                    case 0: work = false; break;
                    default: Pause(); break;
                }
            }
        }

        // ======================================================
        // ПОКУПКА
        // ======================================================
        static void PurchaseMenu()
        {
            Console.Clear();

            double priceRose = 80;
            double priceTulip = 60;
            double priceLily = 150;
            double priceChamomile = 20;
            double pricePeony = 240;
            double priceChrysanthemum = 85;

            Console.WriteLine("КВІТИ В НАЯВНОСТІ");
            Console.WriteLine($"Троянди – {priceRose}");
            Console.WriteLine($"Тюльпани – {priceTulip}");
            Console.WriteLine($"Лілії – {priceLily}");
            Console.WriteLine($"Ромашки – {priceChamomile}");
            Console.WriteLine($"Півонії – {pricePeony}");
            Console.WriteLine($"Хризантеми – {priceChrysanthemum}");

            Console.WriteLine("\nВведіть кількість:");

            Console.Write("Троянди: "); double r = ReadDouble();
            Console.Write("Тюльпани: "); double t = ReadDouble();
            Console.Write("Лілії: "); double l = ReadDouble();
            Console.Write("Ромашки: "); double c = ReadDouble();
            Console.Write("Півонії: "); double p = ReadDouble();
            Console.Write("Хризантеми: "); double h = ReadDouble();

            double total =
                r * priceRose +
                t * priceTulip +
                l * priceLily +
                c * priceChamomile +
                p * pricePeony +
                h * priceChrysanthemum;

            Random rnd = new Random();
            lastDiscount = rnd.Next(5, 21);
            lastTotalPrice = Math.Round(total, 2);
            lastPurchaseDate = DateTime.Now;

            double finalPrice = lastTotalPrice - lastTotalPrice * lastDiscount / 100;

            purchaseHistory[purchaseIndex++] = finalPrice;

            Console.WriteLine("\n--------------------------------");
            Console.WriteLine($"Сума: {lastTotalPrice} грн");
            Console.WriteLine($"Знижка: {lastDiscount}%");
            Console.WriteLine($"До оплати: {finalPrice:N2} грн");
            Console.WriteLine("--------------------------------");

            systemLog.Add("Покупка на суму " + finalPrice);
            Pause();
        }

        // ======================================================
        // ДОДАВАННЯ КВІТІВ
        // ======================================================
        static void AddFlowersMenu()
        {
            Console.Clear();
            Console.Write("Скільки позицій додати: ");
            int count = ReadInt();

            for (int i = 0; i < count; i++)
            {
                if (flowers.Count >= MAX_FLOWERS)
                {
                    Console.WriteLine("Склад переповнений!");
                    break;
                }

                Console.WriteLine($"\nКвітка #{i + 1}");
                Console.Write("Назва: ");
                string name = Console.ReadLine();
                Console.Write("Категорія: ");
                string cat = Console.ReadLine();
                Console.Write("Ціна: ");
                double price = ReadDouble();
                Console.Write("Кількість: ");
                int qty = ReadInt();

                flowers.Add(new Flowers(++flowerIdCounter, name, cat, price, qty));
            }

            systemLog.Add("Додавання квітів на склад");
            Pause();
        }
        // ======================================================
        // СКЛАД
        // ======================================================
        static void InventoryMenu()
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                Console.WriteLine("=== УПРАВЛІННЯ СКЛАДОМ ===");
                Console.WriteLine("1. Перегляд таблиці");
                Console.WriteLine("2. Пошук за назвою");
                Console.WriteLine("3. Видалення за індексом");
                Console.WriteLine("4. Редагувати дані квітки");
                Console.WriteLine("0. Назад");
                Console.Write("Вибір: ");

                int c = ReadInt();

                switch (c)
                {
                    case 1: ShowTable(); break;
                    case 2: SearchByName(); break;
                    case 3: DeleteByIndex(); break;
                    case 4: EditFlower(); break;
                    case 0: back = true; break;
                }
            }
        }

        static void EditFlower()
        {
            Console.Clear();
            ShowTableShort();
            Console.Write("Введіть індекс квітки для редагування: ");
            int idx = ReadInt();

            if (idx >= 0 && idx < flowers.Count)
            {
                Console.WriteLine($"Редагуємо: {flowers[idx].Name}");
                Console.Write("Нова ціна (залиште 0, щоб не змінювати): ");
                double newPrice = ReadDouble();
                if (newPrice > 0) flowers[idx].Price = newPrice;

                Console.Write("Нова кількість (залиште 0, щоб не змінювати): ");
                int newQty = ReadInt();
                if (newQty > 0) flowers[idx].Quantity = newQty;

                systemLog.Add($"Оновлено дані для {flowers[idx].Name}");
                Console.WriteLine("Дані успішно оновлено!");
            }
            else
            {
                Console.WriteLine("Невірний індекс!");
            }
            Pause();
        }

        static void ShowTable()
        {
            Console.Clear();
            if (flowers.Count == 0)
            {
                Console.WriteLine("Склад порожній");
                Pause();
                return;
            }

            Console.WriteLine("-------------------------------------------------------------------");
            Console.WriteLine("Інд | Назва           | Категорія   | Ціна     | К-сть | Дата");
            Console.WriteLine("-------------------------------------------------------------------");

            for (int i = 0; i < flowers.Count; i++)
                flowers[i].PrintRow(i);

            Console.WriteLine("-------------------------------------------------------------------");
            Pause();
        }

        static void SearchByName()
        {
            Console.Write("Введіть назву: ");
            string q = Console.ReadLine().ToLower();
            bool found = false;

            for (int i = 0; i < flowers.Count; i++)
            {
                if (flowers[i].Name.ToLower().Contains(q))
                {
                    flowers[i].PrintRow(i);
                    found = true;
                }
            }

            if (!found) Console.WriteLine("Нічого не знайдено");
            Pause();
        }

        static void DeleteByIndex()
        {
            Console.Write("Індекс для видалення: ");
            int idx = ReadInt();

            if (idx >= 0 && idx < flowers.Count)
            {
                flowers.RemoveAt(idx);
                systemLog.Add("Видалено квітку");
            }
            else
            {
                Console.WriteLine("Невірний індекс");
            }

            Pause();
        }

        // ======================================================
        // АНАЛІТИКА
        // ======================================================
        static void StatisticsMenu()
        {
            Console.Clear();
            if (flowers.Count == 0)
            {
                Console.WriteLine("Немає даних");
                Pause();
                return;
            }

            double sum = 0;
            double min = flowers[0].Price;
            double max = flowers[0].Price;

            foreach (Flowers f in flowers)
            {
                sum += f.TotalValue();
                if (f.Price < min) min = f.Price;
                if (f.Price > max) max = f.Price;
            }

            Console.WriteLine("=== СТАТИСТИКА СКЛАДУ ===");
            Console.WriteLine($"Кількість позицій: {flowers.Count}");
            Console.WriteLine($"Загальна вартість: {sum:N2} грн");
            Console.WriteLine($"Мінімальна ціна: {min}");
            Console.WriteLine($"Максимальна ціна: {max}");

            if (purchaseIndex > 0)
            {
                double avg = 0;
                for (int i = 0; i < purchaseIndex; i++)
                    avg += purchaseHistory[i];
                avg /= purchaseIndex;

                Console.WriteLine($"Середній чек: {avg:N2}");
            }

            systemLog.Add("Перегляд статистики");
            Pause();
        }

        // ======================================================
        // ЗВІТ
        // ======================================================
        static void PrintReceipt()
        {
            Console.Clear();

            if (lastTotalPrice == 0)
            {
                Console.WriteLine("Покупок ще не було");
                Pause();
                return;
            }

            Console.WriteLine("=========== ФОРМАТОВАНИЙ ЧЕК ===========");
            Console.WriteLine($"Дата: {lastPurchaseDate}");
            Console.WriteLine($"Сума: {lastTotalPrice}");
            Console.WriteLine($"Знижка: {lastDiscount}%");
            Console.WriteLine($"До сплати: {lastTotalPrice - lastTotalPrice * lastDiscount / 100:N2}");
            Console.WriteLine("=======================================");
            Pause();
        }

        // ======================================================
        // ЖУРНАЛ
        // ======================================================
        static void ShowLog()
        {
            Console.Clear();
            Console.WriteLine("=== ЖУРНАЛ ДІЙ ===");

            foreach (string s in systemLog)
                Console.WriteLine("- " + s);

            Pause();
        }
        static void ExtraMenu()
        {
            bool back = false;

            while (!back)
            {
                Console.Clear();
                Console.WriteLine("=== ДОДАТКОВІ ОПЕРАЦІЇ ===");
                Console.WriteLine("1. Історія покупок");
                Console.WriteLine("2. ТОП-3 найдорожчих квітів");
                Console.WriteLine("3. Списання зі складу");
                Console.WriteLine("4. Сортування квітів за ціною");
                Console.WriteLine("0. Назад");
                Console.Write("Вибір: ");

                int c = ReadInt();

                switch (c)
                {
                    case 1: ShowPurchaseHistory(); break;
                    case 2: ShowTopFlowers(); break;
                    case 3: WriteOffFlowers(); break;
                    case 4: SortFlowersMenu(); break;
                    case 0: back = true; break;
                }
            }
        }

        // ======================================================
        // СОРТУВАННЯ КВІТІВ
        // ======================================================
        static void SortFlowersMenu()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("=============== СОРТУВАННЯ КВІТІВ ===============");
            Console.ResetColor();

            if (flowers.Count == 0)
            {
                Console.WriteLine("Список квітів порожній. Нічого сортувати.");
                Pause();
                return;
            }

            bool sorted = false;

            while (!sorted)
            {
                Console.WriteLine("1. За зростанням ціни (від дешевих до дорогих)");
                Console.WriteLine("2. За спаданням ціни (від дорогих до дешевих)");
                Console.WriteLine("0. Назад");
                Console.Write("Введіть номер опції (0-2): ");

                int choice = ReadInt();

                switch (choice)
                {
                    case 1:
                        flowers.Sort((a, b) => a.Price.CompareTo(b.Price));
                        Console.WriteLine("\nТовари відсортовано за зростанням ціни.");
                        sorted = true;
                        break;
                    case 2:
                        flowers.Sort((a, b) => b.Price.CompareTo(a.Price));
                        Console.WriteLine("\nТовари відсортовано за спаданням ціни.");
                        sorted = true;
                        break;
                    case 0:
                        return; // Назад
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Некоректний вибір. Спробуйте ще раз.");
                        Console.ResetColor();
                        Pause();
                        break;
                }
            }

            ShowTable(); // Показуємо відсортовані товари
            Pause();
        }


        static void ShowPurchaseHistory()
        {
            Console.Clear();

            if (purchaseIndex == 0)
            {
                Console.WriteLine("Покупок ще не було");
                Pause();
                return;
            }

            double sum = 0;

            for (int i = 0; i < purchaseIndex; i++)
            {
                Console.WriteLine($"Покупка #{i + 1}: {purchaseHistory[i]:N2} грн");
                sum += purchaseHistory[i];
            }

            Console.WriteLine("----------------------------");
            Console.WriteLine($"Загальна сума: {sum:N2} грн");
            Pause();
        }

        static void ShowTopFlowers()
        {
            Console.Clear();

            if (flowers.Count == 0)
            {
                Console.WriteLine("Склад порожній");
                Pause();
                return;
            }

            List<Flowers> temp = new List<Flowers>(flowers);

            temp.Sort((a, b) => b.Price.CompareTo(a.Price));

            int limit = temp.Count < 3 ? temp.Count : 3;

            Console.WriteLine("ТОП НАЙДОРОЖЧИХ КВІТІВ");

            for (int i = 0; i < limit; i++)
            {
                Console.WriteLine($"{i + 1}. {temp[i].Name} – {temp[i].Price} грн");
            }

            Pause();
        }

        static void WriteOffFlowers()
        {
            Console.Clear();
            ShowTableShort();

            Console.Write("Індекс квітки: ");
            int idx = ReadInt();

            if (idx < 0 || idx >= flowers.Count)
            {
                Console.WriteLine("Невірний індекс");
                Pause();
                return;
            }

            Console.Write("Кількість для списання: ");
            int qty = ReadInt();

            if (qty <= 0 || qty > flowers[idx].Quantity)
            {
                Console.WriteLine("Невірна кількість");
                Pause();
                return;
            }

            flowers[idx].Quantity -= qty;
            systemLog.Add("Списано " + qty + " з " + flowers[idx].Name);

            if (flowers[idx].Quantity == 0)
                flowers.RemoveAt(idx);

            Pause();
        }

        static void ShowTableShort()
        {
            Console.WriteLine("----------------------------------");
            Console.WriteLine("Інд | Назва           | К-сть");
            Console.WriteLine("----------------------------------");

            for (int i = 0; i < flowers.Count; i++)
                Console.WriteLine($"{i,-3} | {flowers[i].Name,-15} | {flowers[i].Quantity}");

            Console.WriteLine("----------------------------------");
        }

        // ======================================================
        // ТЕСТОВІ ДАНІ
        // ======================================================
        static void SeedTestData()
        {
            flowers.Add(new Flowers(++flowerIdCounter, "Троянда", "Весільні", 80, 50));
            flowers.Add(new Flowers(++flowerIdCounter, "Лілія", "Святкові", 150, 30));
            flowers.Add(new Flowers(++flowerIdCounter, "Тюльпан", "Весняні", 60, 100));
            flowers.Add(new Flowers(++flowerIdCounter, "Півонія", "Преміум", 240, 20));
            flowers.Add(new Flowers(++flowerIdCounter, "Ромашка", "Польові", 20, 200));
        }

        // ======================================================
        // ДОПОМІЖНІ МЕТОДИ
        // ======================================================
        static int ReadInt()
        {
            int v;
            while (!int.TryParse(Console.ReadLine(), out v))
                Console.Write("Помилка. Введіть ціле число: ");
            return v;
        }

        static double ReadDouble()
        {
            double v;
            while (!double.TryParse(Console.ReadLine(), out v))
                Console.Write("Помилка. Введіть число: ");
            return v;
        }

        static void Pause()
        {
            Console.WriteLine("\nНатисніть Enter...");
            Console.ReadLine();
        }
    }
}
