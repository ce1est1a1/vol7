using Company.Enums;

namespace Company.Classes
{
    // Класс для главного сектора (системщиков или разработчиков)
    public class SectorHead : Employee
    {
        private TaskTarget sectorType;  // Тип сектора

        public SectorHead(string name, Employee boss, TaskTarget sectorType) : base(name, boss)
        {
            this.sectorType = sectorType;
        }

        // Главный сектора берет задачи своего типа от своих начальников
        public override bool CanTakeTask(Employee from, Task task)
        {
            // Проверяем, что задача для нашего сектора
            if (task.Target != sectorType)
            {
                return false;
            }

            // Берем от непосредственного начальника
            if (from == Boss)
            {
                return true;
            }

            // Также берем от начальника нашего начальника (если он есть)
            if (Boss != null && from == Boss.Boss)
            {
                return true;
            }

            return false;
        }
    }
}