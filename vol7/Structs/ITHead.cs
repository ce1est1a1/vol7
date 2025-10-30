using Company.Enums;

namespace Company.Classes
{
    // Класс для начальника и зама отдела ИТ
    public class ITHead : Employee
    {
        public ITHead(string name, Employee boss) : base(name, boss)
        {
        }

        // Начальство берет задачи, предназначенные начальству
        public override bool CanTakeTask(Employee from, Task task)
        {
            // Берем, если это наш начальник И задача для начальства
            return from == Boss && task.Target == TaskTarget.Начальству;
        }
    }
}