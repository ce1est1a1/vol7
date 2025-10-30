using Company.Enums;

namespace Company.Classes
{
    // Класс для обычного сотрудника (системщик или разработчик)
    public class Worker : Employee
    {
        private TaskTarget sectorType;  // Тип сектора

        public Worker(string name, Employee boss, TaskTarget sectorType) : base(name, boss)
        {
            this.sectorType = sectorType;
        }

        // Сотрудник берет задачи своего типа только от своего зама
        public override bool CanTakeTask(Employee from, Task task)
        {
            // Проверяем, что задача для нашего сектора И от непосредственного начальника (зама)
            return task.Target == sectorType && from == Boss;
        }
    }
}