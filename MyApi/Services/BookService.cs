using MyApi.Models;

namespace MyApi.Services
{
    public class BookService
    {
        private readonly List<Book> BookList = new();
        private int nextId = 1;

        public Book AddBook(Book book)
        {
            if (BookList.Any(b => b.ISBN == book.ISBN))
                return null;
            book.BookId = nextId++;
            BookList.Add(book);

            return book;
        }

        public List<Book> GetAllBooks()
        {
            return BookList;
        }

        public Book? GetBookById(int id)
        {
            return BookList.FirstOrDefault(b => b.BookId == id);
        }

        public Book? UpdateBook(int id, Book book)
        {
            if (book==null) return null;
            if (BookList.Any(b => b.BookId != id && b.ISBN == book.ISBN))
                return null;

            var bookToUpdate = BookList.FirstOrDefault(b => b.BookId == id);
            if (bookToUpdate==null) return null;

            bookToUpdate.Author = book.Author;
            bookToUpdate.ISBN = book.ISBN;
            bookToUpdate.Genre = book.Genre;
            bookToUpdate.Price = book.Price;
            bookToUpdate.PublicationYear = book.PublicationYear;
            bookToUpdate.Title = book.Title;
            bookToUpdate.QuantityAvailable = book.QuantityAvailable;
            return bookToUpdate;
        }

        public Book? DeleteBook(int id)
        {
            var book = BookList.FirstOrDefault(b => b.BookId == id);
            if (book==null) return null;

            BookList.Remove(book);
            return book;
        }

        public List<Book> GetBooksByPriceRange(decimal minPrice, decimal maxPrice)
        {
            if (minPrice > maxPrice){
                throw new ArgumentException("minPrice cannot be greater than maxPrice.");
            }
            return BookList.Where(b => b.Price >= minPrice && b.Price <= maxPrice).ToList();
        }

        public List<Book> GetBooksByGenre(string genre)
        {
            if (string.IsNullOrWhiteSpace(genre)){
                return new List<Book>(); //return empty list
            }
            return BookList.Where(b =>b.Genre==genre).ToList();
        }
    }
}