using LibraryBookManagementSystem.Repositories;
using LibraryBookManagementSystem.Models;
using System.Xml.Serialization;

namespace LibraryBookManagementSystem.Repositories
{
    public class MemoryBookRepository : IBookRepository
    {
        private static List<Book> _books { get; set; } = new List<Book>()
        {
            new Book(){BookId = 101, Author = "Robert C. Martin", Price = 999, Title = "Clean Code"},
            new Book(){BookId = 102, Author = "GoF", Price = 1100, Title = "Design Pattern"},
            new Book(){BookId = 103, Author = "Martin Fowler", Price = 599, Title = "Refactoring"}
        };

        public List<Book> GetAllBooks()
        {
            return _books.AsReadOnly().ToList();
        }

        public Book GetBookById(int id)
        {
            var book = _books.FirstOrDefault(i => i.BookId == id);
            if (book == null)
            {
                throw new Exception("Book not Found");
            }
            return book;
        }

        public void AddBook(Book book)
        {
            var isPresent = _books.FirstOrDefault(i => i.BookId == book.BookId);
            if (isPresent != null)
            {
                Console.WriteLine("Book Already Present");
                return;
            }
            _books.Add(book);
        }

        public void DeleteBook(int id)
        {
            var toRemove = _books.FirstOrDefault(i => i.BookId == id);
            if(toRemove != null)
            {
                _books.Remove(toRemove);
            }
        }
    }
}
