using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using MyApi.Models;
using MyApi.Services;
namespace MyApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookController : ControllerBase
    {
        private readonly ILogger<BookController> _logger;
        private readonly BookService _bookService;

       public BookController(ILogger<BookController> logger, BookService bookService)
        {
           _logger = logger;
           _bookService=bookService;
        }
        [HttpGet("GetAllBooks")]
        public ActionResult<List<Book>> GetAllBooks(){
            return Ok(_bookService.GetAllBooks());
        }
        [HttpGet("GetBookById/{id}")]
        public ActionResult<Book> GetBookById(int id)
        {
            var book=_bookService.GetBookById(id);
            if (book == null) return NotFound($"Book with id {id} not found.");
            return Ok(book);
        }
        [HttpGet("GetBookByGenre/{genre}")]
        public ActionResult<List<Book>> getBookByGenre(string genre)
        {
            return Ok(_bookService.GetBooksByGenre(genre));
        }

        [HttpGet("GetBooksByPriceRange/{minPrice}/{maxPrice}")]
        public ActionResult<List<Book>> getBookByPrice(decimal minPrice, decimal maxPrice)
        {
            if (minPrice > maxPrice|| maxPrice >10000m ||minPrice<0.01m)
                return BadRequest("Price range is not valid.");
            return Ok(_bookService.GetBooksByPriceRange(minPrice, maxPrice));
        }


        [HttpPost("CreateNewBook")]
        public ActionResult AddBook(Book book)
        {
            var existingBook=_bookService.GetBookById(book.BookId);
            if (existingBook != null)
            {
                return Conflict($"Book with this id{book.BookId} already exists");
            }
            if (book == null)
                return BadRequest("Body is required.");
            if (book.QuantityAvailable < 0 )
            {
                return BadRequest("Quantity must be positive");
            } 
            List<string> GenreList = new(){"Fiction", "Non-Fiction", "Science", "Technology", "History","Biography", "Fantasy", "Mystery", "Romance", "Thriller"}; 
            if(!GenreList.Contains(book.Genre))
            {
                return BadRequest("Plz enter one of these genre:  Fiction, Non-Fiction, Science, Technology, History, Biography, Fantasy, Mystery, Romance, Thriller");
            } 
            if (string.IsNullOrWhiteSpace(book.Title) || book.Title.Length < 1 || book.Title.Length > 200)
            {
                return BadRequest("Plz enter title with length range 1-200");
            }
            if (string.IsNullOrWhiteSpace(book.Author))
                return BadRequest("Author is required.");

            if (book.Author.Trim().Length < 2)
                return BadRequest("Author must be at least 2 characters.");

            if (!System.Text.RegularExpressions.Regex.IsMatch(book.Author, @"^[A-Za-z ]+$"))
                return BadRequest("Author must contain letters and spaces only.");
            if (string.IsNullOrWhiteSpace(book.ISBN))
                return BadRequest("ISBN is required.");

            if (!System.Text.RegularExpressions.Regex.IsMatch(book.ISBN, @"^\d{13}$"))
                return BadRequest("ISBN must be exactly 13 numeric digits.");
            if (book.Price <= 0)
                return BadRequest("Price is required.");
            if (decimal.Round(book.Price, 2) != book.Price)
                return BadRequest("Price must have at most 2 decimal places."); 
            int currentYear = DateTime.UtcNow.Year;
            if (book.PublicationYear < 1800 || book.PublicationYear > currentYear)
                return BadRequest($"PublicationYear must be between 1800 and {currentYear}.");

            var created = _bookService.AddBook(book);
            if (created == null)
            {
                return Conflict($"Book with this ISBN {book.ISBN} already exists.");
            }
            return CreatedAtAction(nameof(GetBookById), new { id = created.BookId }, created);
        } 

        [HttpPut("UpdateBook/{id}")]
        public ActionResult UpdateBook(int id, Book book)
        {
            var existingBook=_bookService.GetBookById(id);
            if(existingBook==null)
                return NotFound($"Book with id {id} not found.");
            
            var updated=_bookService.UpdateBook(id,book);
            
             if (updated == null)
                return NotFound($"Book with this ISBN {book.ISBN} already exists.");

            return NoContent(); 
        }
        [HttpPut("DeleteBook/{id}")]
        public ActionResult DeleteBook(int id)
        {
            var updated=_bookService.DeleteBook(id);
            
             if (updated == null)
                return NotFound($"Book with id {id} not found.");

            return NoContent(); 
        }
    }
}
