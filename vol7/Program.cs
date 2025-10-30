using Company.Classes;
using Company.Enums;

namespace Company
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== ИЕРАРХИЯ КОМПАНИИ ===\n");

            // Создаем всю иерархию компании

            // Генеральный директор
            Employee timur = new Employee("Тимур (CEO)");

            // Финансовый и IT директора
            Employee rashid = new Employee("Рашид (Финансовый директор)", timur);
            Employee ilham = new Employee("Ильхам (Директор по автоматизации)", timur);

            // Главный бухгалтер
            Employee lukas = new Employee("Лукас (Главный бухгалтер)", rashid);

            // Начальство отдела ИТ
            ITHead orkadiy = new ITHead("Оркадий (Начальник ИТ)", ilham);
            ITHead volodya = new ITHead("Володя (Зам. начальника ИТ)", ilham);

            // Сектор системщиков
            SectorHead ilshat = new SectorHead("Ильшат (Главный системщиков)", orkadiy, TaskTarget.Системщикам);
            Deputy ivanych = new Deputy("Иваныч (Зам системщиков)", ilshat, TaskTarget.Системщикам);
            Worker ilya = new Worker("Илья (Системщик)", ivanych, TaskTarget.Системщикам);
            Worker vitya = new Worker("Витя (Системщик)", ivanych, TaskTarget.Системщикам);
            Worker zhenya = new Worker("Женя (Системщик)", ivanych, TaskTarget.Системщикам);

            // Сектор разработчиков
            SectorHead sergey = new SectorHead("Сергей (Главный разработчиков)", orkadiy, TaskTarget.Разрабам);
            Deputy laysan = new Deputy("Ляйсан (Зам разработчиков)", sergey, TaskTarget.Разрабам);
            Worker marat = new Worker("Марат (Разработчик)", laysan, TaskTarget.Разрабам);
            Worker dina = new Worker("Дина (Разработчик)", laysan, TaskTarget.Разрабам);
            Worker ildar = new Worker("Ильдар (Разработчик)", laysan, TaskTarget.Разрабам);
            Worker anton = new Worker("Антон (Разработчик)", laysan, TaskTarget.Разрабам);

            // Создаем разные задачи
            Classes.Task task1 = new Classes.Task("Настроить серверы", TaskTarget.Системщикам);
            Classes.Task task2 = new Classes.Task("Разработать сайт", TaskTarget.Разрабам);
            Classes.Task task3 = new Classes.Task("Подготовить отчет", TaskTarget.Начальству);
            Classes.Task task4 = new Classes.Task("Обновить базу данных", TaskTarget.Разрабам);
            Classes.Task task5 = new Classes.Task("Проверить сетевое оборудование", TaskTarget.Системщикам);

            Console.WriteLine("--- СЦЕНАРИЙ 1: Правильное распределение задач ---\n");

            // Задача системщикам через правильную цепочку
            task1.Print();
            ilham.AssignTask(orkadiy, task1);  // Директор -> Начальник ИТ
            orkadiy.AssignTask(ilshat, task1); // Начальник ИТ -> Главный системщиков
            ilshat.AssignTask(ivanych, task1); // Главный -> Зам
            ivanych.AssignTask(ilya, task1);   // Зам -> Системщик Илья

            Console.WriteLine("\n" + "-----------------------------" + "\n");

            // Задача разработчикам через правильную цепочку
            task2.Print();
            volodya.AssignTask(sergey, task2);  // Зам начальника ИТ -> Главный разработчиков
            sergey.AssignTask(laysan, task2);   // Главный -> Зам
            laysan.AssignTask(dina, task2);     // Зам -> Разработчик Дина

            Console.WriteLine("\n" + "-----------------------------" + "\n");

            // Задача начальству
            task3.Print();
            ilham.AssignTask(orkadiy, task3);   // Директор -> Начальник ИТ

            Console.WriteLine("\n\n--- СЦЕНАРИЙ 2: Неправильное распределение задач ---\n");

            // Попытка дать задачу не своему подчиненному
            task4.Print();
            ilham.AssignTask(dina, task4);      // Директор напрямую разработчику (НЕПРАВИЛЬНО)

            Console.WriteLine("\n" + "-----------------------------" + "\n");

            // Попытка дать задачу разработчикам системщику
            task5.Print();
            ivanych.AssignTask(ilya, task2);    // Даем системщику задачу для разработчиков (НЕПРАВИЛЬНО)

            Console.WriteLine("\n" + "-----------------------------" + "\n");

            // Бухгалтерия пытается дать задачу ИТ
            Classes.Task task6 = new Classes.Task("Автоматизировать бухгалтерию", TaskTarget.Разрабам);
            task6.Print();
            lukas.AssignTask(sergey, task6);    // Бухгалтер -> Главный разработчиков (НЕПРАВИЛЬНО)

            Console.WriteLine("\n\n=== КОНЕЦ ДЕМОНСТРАЦИИ ===");
            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}