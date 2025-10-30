using Tumakov.Classes;
using Tumakov.Enums;

namespace Tumakov
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== tmkv vol7 ===\n");
                Console.WriteLine("1. Task 8.1 - Перевод денег между счетами");
                Console.WriteLine("2. Task 8.2 - Переворот строки");
                Console.WriteLine("3. Task 8.4 - Проверка интерфейса IFormattable");
                Console.WriteLine("4. Task 8.2 - Список песен");
                Console.Write("\nВыберите номер задачи: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Exercise_8_1();
                        break;
                    case "2":
                        Eexercise_8_2();
                        break;
                    case "3":
                        Exercise_8_4();
                        break;
                    case "4":
                        Homework_8_2();
                        break;
                    default:
                        Console.WriteLine("Неверный выбор!");
                        break;
                }

                Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                Console.ReadKey();
            }
        }

        // Упражнение 8.1 - Перевод денег между счетами
        static void Exercise_8_1()
        {
            Console.Clear();
            Console.WriteLine("=== Перевод денег ===\n");

            // Создаем два счета
            BankAccount account1 = new BankAccount(5000, AccountType.Current);
            BankAccount account2 = new BankAccount(3000, AccountType.SAving);

            Console.WriteLine("Счет 1 до перевода:");
            account1.PrintInfo();
            Console.WriteLine("\nСчет 2 до перевода:");
            account2.PrintInfo();

            // Переводим 2000 руб со счета 1 на счет 2
            Console.WriteLine("\n--- Переводим 2000 руб со счета 1 на счет 2 ---");
            bool success = account2.Transfer(account1, 2000);

            if (success)
            {
                Console.WriteLine("Перевод выполнен успешно!");
            }
            else
            {
                Console.WriteLine("Ошибка: недостаточно средств!");
            }

            Console.WriteLine("\nСчет 1 после перевода:");
            account1.PrintInfo();
            Console.WriteLine("\nСчет 2 после перевода:");
            account2.PrintInfo();
        }

        // Упражнение 8.2 - Переворот строки
        static void Eexercise_8_2()
        {
            Console.Clear();
            Console.WriteLine("=== Переворот строки ===\n");

            Console.Write("Введите строку: ");
            string input = Console.ReadLine();

            string reversed = StringHelper.ReverseString(input);

            Console.WriteLine("\nИсходная строка: " + input);
            Console.WriteLine("Перевернутая строка: " + reversed);
        }

        // Упражнение 8.4 - Проверка интерфейса IFormattable
        static void Exercise_8_4()
        {
            Console.Clear();
            Console.WriteLine("=== Проверка IFormattable ===\n");

            // Проверяем разные типы объектов
            int number = 42;
            string text = "Привет";
            DateTime date = DateTime.Now;
            object obj = new object();

            TypeChecker.CheckIFormattable(number);    // int реализует IFormattable
            TypeChecker.CheckIFormattable(text);      // string НЕ реализует IFormattable
            TypeChecker.CheckIFormattable(date);      // DateTime реализует IFormattable
            TypeChecker.CheckIFormattable(obj);       // object НЕ реализует IFormattable
        }

        // ДЗ 8.2 - Список песен
        static void Homework_8_2()
        {
            Console.Clear();
            Console.WriteLine("=== Плейлист ===\n");

            // Создаем список из 4 песен
            List<Song> playlist = new List<Song>();

            Song song1 = new Song("The Blonde", "TV Girl");
            Song song2 = new Song("505", "Arctic Monkeys");
            Song song3 = new Song("Пыль в глаза", "Mirele");
            Song song4 = new Song("самокрутки", "CUPSIZE");

            // Устанавливаем связи между песнями
            song2.SetPrev(song1);
            song3.SetPrev(song2);
            song4.SetPrev(song3);

            // Добавляем в список
            playlist.Add(song1);
            playlist.Add(song2);
            playlist.Add(song3);
            playlist.Add(song4);

            // Выводим информацию о каждой песне
            Console.WriteLine("Список песен:");
            for (int i = 0; i < playlist.Count; i++)
            {
                Console.Write((i + 1) + ". ");
                playlist[i].Print();
            }

            // Сравниваем первую и вторую песню
            Console.WriteLine("\nСравнение первой и второй песни:");
            Console.WriteLine("Первая песня: " + song1.Title());
            Console.WriteLine("Вторая песня: " + song2.Title());

            if (song1.Equals(song2))
            {
                Console.WriteLine("Песни одинаковые");
            }
            else
            {
                Console.WriteLine("Песни разные");
            }
        }
    }
}