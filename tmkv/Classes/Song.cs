namespace Tumakov.Classes
{
    // ДЗ 8.2 - Класс для представления песни
    public class Song
    {
        private string name;    
        private string author;  
        private Song prev;      

        // Конструктор по умолчанию
        public Song()
        {
            name = "";
            author = "";
            prev = null;
        }

        // Конструктор с параметрами
        public Song(string author, string name)
        {
            this.name = name;
            this.author = author;
            this.prev = null;
        }

        // Устанавливает название песни
        public void SetName(string name)
        {
            this.name = name;
        }

        // Устанавливает автора песни
        public void SetAuthor(string author)
        {
            this.author = author;
        }

        // Устанавливает связь с предыдущей песней
        public void SetPrev(Song prev)
        {
            this.prev = prev;
        }

        // Возвращает строку "название - автор"
        public string Title()
        {
            return name + " - " + author;
        }

        // Печатает информацию о песне
        public void Print()
        {
            Console.WriteLine(Title());
        }

        // Сравнивает две песни (переопределяем метод Equals)
        public override bool Equals(object obj)
        {
            // Проверяем, что obj это Song
            if (obj is Song otherSong)
            {
                // Песни равны, если совпадают название и автор
                return this.name == otherSong.name && this.author == otherSong.author;
            }
            return false;
        }

        // Переопределяем GetHashCode (требуется при переопределении Equals)
        public override int GetHashCode()
        {
            // Простой способ получить хеш-код из полей
            return (name + author).GetHashCode();
        }
    }
}