using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Core
{
    public class BookStorage : IEnumerable<Book>
    {
        private List<Book> books = new List<Book>();

        private Dictionary<int, Book> bookDictionary =
            new Dictionary<int, Book>();

        public void AddBook(int id, Book book)
        {
            books.Add(book);
            bookDictionary[id] = book;
        }

        public Book FindById(int id)
        {
            if (bookDictionary.ContainsKey(id))
            {
                return bookDictionary[id];
            }

            return null;
        }

        public IEnumerable<Book> GetExpensiveBooks(double minPrice)
        {
            return bookDictionary
                .Where(x => x.Value.Price > minPrice)
                .Select(x => x.Value);
        }

        public IEnumerator<Book> GetEnumerator()
        {
            foreach (var book in books)
            {
                yield return book;
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}