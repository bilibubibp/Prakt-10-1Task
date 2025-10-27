using System;

namespace PracticalWork1
{
    public class Book
    {
        private string title;
        private int pages;

        public string Title
        {
            get { return title; }
            set { title = value; }
        }

        public int Pages
        {
            get { return pages; }
            set
            {
                if (value < 1 || value > 5000)
                {
                    Console.WriteLine("Страниц должно быть от 1 до 5000!");
                }
                else
                {
                    pages = value;
                }
            }
        }

        // Конструктор с title и pages
        public Book(string title, int pages)
        {
            Title = title;
            Pages = pages;
        }

        // Конструктор только с title
        public Book(string title) : this(title, 100)
        {
        }

        // Конструктор без параметров
        public Book() : this("Без названия", 1)
        {
        }

        public void Read()
        {
            Console.WriteLine($"Читаю книгу \"{Title}\", страниц: {Pages}.");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Задание 1: Класс Book ===");

            // Создание книг разными конструкторами
            Book book1 = new Book("Война и мир", 1200);
            Book book2 = new Book("1984");
            Book book3 = new Book();

            // Вызов метода Read
            book1.Read();
            book2.Read();
            book3.Read();

            // Попытка задать 0 страниц
            Book invalidBook = new Book("Неверная книга", 0);

            Console.WriteLine();
        }
    }
}