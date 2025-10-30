using Company.Enums;

namespace Company.Classes
{
    // Базовый класс сотрудника
    public class Employee
    {
        public string Name { get; protected set; }        // Имя сотрудника
        public Employee Boss { get; protected set; }      // Начальник этого сотрудника

        public Employee(string name, Employee boss = null)
        {
            Name = name;
            Boss = boss;
        }

        // Виртуальный метод - может ли сотрудник взять задачу
        // from - от кого задача, task - сама задача
        public virtual bool CanTakeTask(Employee from, Task task)
        {
            // Базовое правило: берем задачу только от непосредственного начальника
            return from == Boss;
        }

        // Метод для назначения задачи
        public void AssignTask(Employee to, Task task)
        {
            Console.WriteLine("\nОт " + Name + " даётся задача " + task.Id +
                            " \"" + task.Description + "\" сотруднику " + to.Name);

            // Проверяем, берет ли сотрудник задачу
            if (to.CanTakeTask(this, task))
            {
                Console.WriteLine("Результат: " + to.Name + " БЕРЕТ задачу");
            }
            else
            {
                Console.WriteLine("Результат: " + to.Name + " НЕ БЕРЕТ задачу (это не его начальник)");
            }
        }
    }
}