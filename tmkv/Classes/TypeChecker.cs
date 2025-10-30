namespace Tumakov.Classes
{
    public class TypeChecker
    {
        // Упражнение 8.4 - Проверяет, реализует ли объект интерфейс IFormattable
        public static void CheckIFormattable(object obj)
        {
            Console.WriteLine("\nПроверяем объект типа: " + obj.GetType().Name);

            // Способ 1: оператор is
            // Проверяет, является ли объект экземпляром IFormattable
            if (obj is IFormattable)
            {
                Console.WriteLine("С помощью 'is': объект реализует IFormattable");
            }
            else
            {
                Console.WriteLine("С помощью 'is': объект НЕ реализует IFormattable");
            }

            // Способ 2: оператор as
            // Пытается привести объект к IFormattable, если не получается - вернет null
            IFormattable formattable = obj as IFormattable;
            if (formattable != null)
            {
                Console.WriteLine("С помощью 'as': объект реализует IFormattable");
            }
            else
            {
                Console.WriteLine("С помощью 'as': объект НЕ реализует IFormattable");
            }
        }
    }
}