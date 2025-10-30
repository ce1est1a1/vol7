using Company.Enums;

namespace Company.Classes
{
    // Класс для представления задачи
    public class Task
    {
        private static int nextId = 1;  // Счетчик для номеров задач

        public int Id { get; private set; }           // Номер задачи
        public string Description { get; private set; } // Описание задачи
        public TaskTarget Target { get; private set; }  // Кому предназначена

        // Конструктор задачи
        public Task(string description, TaskTarget target)
        {
            Id = nextId;
            nextId = nextId + 1;
            Description = description;
            Target = target;
        }

        // Вывести информацию о задаче
        public void Print()
        {
            Console.WriteLine("Задача " + Id + ": " + Description);
            Console.WriteLine("Предназначена: " + Target);
        }
    }
}