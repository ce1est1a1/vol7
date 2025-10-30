using Company.Enums;

namespace Company.Classes
{
    // Класс для зама сектора
    public class Deputy : Employee
    {
        private TaskTarget sectorType;  // Тип сектора

        public Deputy(string name, Employee boss, TaskTarget sectorType) : base(name, boss)
        {
            this.sectorType = sectorType;
        }

        // Зам берет задачи своего типа только от главного сектора
        public override bool CanTakeTask(Employee from, Task task)
        {
            // Проверяем, что задача для нашего сектора И от непосредственного начальника
            return task.Target == sectorType && from == Boss;
        }
    }
}