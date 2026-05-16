using System;
using System.Collections.Generic;
using System.Text;
using Core;

namespace ConsoleUI
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine("=== ЛАБОРАТОРНА РОБОТА 3 ===\n");

            // 🔹 Метод розширення
            double price = 550.75;

            Console.WriteLine("МЕТОД РОЗШИРЕННЯ:");
            Console.WriteLine(price.ToCurrencyString());

            Console.WriteLine();

            // 🔹 Контейнер
            BookStorage storage = new BookStorage();

            storage.AddBook(1,
                new Book("Кобзар", 1840, 150, true));

            storage.AddBook(2,
                new Book("Лісова пісня", 1911, 320, true));

            storage.AddBook(3,
                new Book("Тигролови", 1944, 500, false));

            storage.AddBook(4,
                new Book("Місто", 1928, 270, true));

            storage.AddBook(5,
                new Book("Енеїда", 1798, 700, true));

            // 🔹 foreach + yield return
            Console.WriteLine("ІТЕРАЦІЯ ЧЕРЕЗ FOREACH:");
            Console.WriteLine("--------------------------------");

            foreach (var book in storage)
            {
                Console.WriteLine(
                    $"{book.Title,-20} | {book.Price.ToCurrencyString()}");
            }

            Console.WriteLine();

            // 🔹 Dictionary
            Console.WriteLine("ПОШУК У СЛОВНИКУ:");

            Book foundBook = storage.FindById(3);

            if (foundBook != null)
            {
                Console.WriteLine(foundBook.GetInfo());
            }
            else
            {
                Console.WriteLine("Книгу не знайдено");
            }

            Console.WriteLine();

            // 🔹 LINQ до Dictionary
            Console.WriteLine("ФІЛЬТР КНИГ ДОРОЖЧИХ ЗА 300:");
            Console.WriteLine("--------------------------------");

            var expensiveBooks = storage.GetExpensiveBooks(300);

            foreach (var book in expensiveBooks)
            {
                Console.WriteLine(
                    $"{book.Title,-20} | {book.Price.ToCurrencyString()}");
            }

            Console.WriteLine();

            // 🔹 HashSet
            Console.WriteLine("HASHSET:");
            Console.WriteLine("--------------------------------");

            HashSet<string> categories1 = new HashSet<string>()
            {
                "Роман",
                "Поезія",
                "Драма"
            };

            HashSet<string> categories2 = new HashSet<string>()
            {
                "Поезія",
                "Фантастика",
                "Драма"
            };

            bool added = categories1.Add("Роман");

            Console.WriteLine("Спроба додати дублікат 'Роман':");

            if (!added)
            {
                Console.WriteLine("Дублікат не додано");
            }

            Console.WriteLine();

            categories1.IntersectWith(categories2);

            Console.WriteLine("СПІЛЬНІ КАТЕГОРІЇ:");

            foreach (var category in categories1)
            {
                Console.WriteLine(category);
            }

            Console.WriteLine("\nНатисніть Enter для виходу...");
            Console.ReadLine();
        }
    }
}