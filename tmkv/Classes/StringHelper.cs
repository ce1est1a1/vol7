namespace Tumakov.Classes
{
    public class StringHelper
    {
        // Упражнение 8.2 - Переворачивает строку задом наперед
        public static string ReverseString(string input)
        {
            // Если строка пустая, возвращаем её как есть
            if (string.IsNullOrEmpty(input))
            {
                return input;
            }

            // Превращаем строку в массив символов
            char[] chars = input.ToCharArray();

            // Переворачиваем массив
            Array.Reverse(chars);

            // Делаем из массива снова строку и возвращаем
            return new string(chars);
        }

        // ДЗ 8.1 - Извлекает email из строки формата "ФИО # email"
        public static void SearchMail(ref string s)
        {
            // Ищем символ # в строке
            int hashIndex = s.IndexOf('#');

            // Если # найден
            if (hashIndex >= 0 && hashIndex < s.Length - 1)
            {
                // Берем часть после # и убираем пробелы по краям
                s = s.Substring(hashIndex + 1).Trim();
            }
            else
            {
                // Если # не найден, возвращаем пустую строку
                s = "";
            }
        }
    }
}