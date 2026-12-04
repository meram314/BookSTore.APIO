using BookSTore.APIO.Models;
using BookSTore.APIO.Repositories.GenericReositories;
using BookSTore.APIO.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BookSTore.APIO.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookController : ControllerBase
    {
        private readonly BookService _bookService;

        public BookController(BookService bookService)
        {
            _bookService = bookService;
        }

        [HttpGet("GetBooksByAuthor/{authorId}")]
        public async Task<IActionResult> GetBooksByAuthor(int authorId)
        {
            var books = await _bookService.GetBooksByAuthorAsync(authorId);
            return Ok(books);
        }

        [HttpGet("GetBooksByCategory/{Id}")]
        public async Task<IActionResult> GetBooksById(int Id)
        {
            var books = await _bookService.GetBookByIdAsync(Id);
            if (books == null)
            {
                return NotFound();
            }
            return Ok(books);
        }
        [HttpGet("GetBooksByCategory/{CategoryId}")]
        public async Task<IActionResult> GetBooksByCategory(int CategoryId)
        {
            var books = await _bookService.GetBooksByCategoryAsync(CategoryId);
            if (books == null)
            {
                return NotFound();
            }
            return Ok(books);
        }
        [HttpGet("GetBooksByAuthor/{AuthorId}")]
        public async Task<IActionResult> GetBookByAuthor(int AuthorId)
        {
            var books = await _bookService.GetBooksByAuthorAsync(AuthorId);
            if (books == null)
            {
                return NotFound();
            }
            return Ok(books);
        }

        [HttpGet("SearchBooks/{searchTerm}")]
        public async Task<IActionResult> SearchBooks(string searchTerm)
        {
            var books = await _bookService.SearchBooksAsync(searchTerm);
            return Ok(books);
        }
        [HttpGet("GetFeaturedBooks")]
        public async Task<IActionResult> GetFeaturedBooks()
        {
            var books = await _bookService.GetFeaturedBooksAsync();
            return Ok(books);
        }
        [HttpGet("GetBestSellingBooks")]
        public async Task<IActionResult> GetBestSellingBooks()
        {
            var books = await _bookService.GetBestSellingBooksAsync();
            return Ok(books);
        }
        [HttpPost("AddBook")]
        public async Task<IActionResult> AddBook(Book book)
        {
            await _bookService.AddBookAsync(book);
            if (book == null)
            {
                return BadRequest();
            }
            return Ok("Book added successfully");
        }
        [HttpPut("UpdateBook")]
        public async Task<IActionResult> UpdateBook(Book book,int id)
        {
            var existingBook = await _bookService.GetBookByIdAsync(id);
            if (existingBook == null)
            {
                return BadRequest();
            }
            book.BookID = id;
            await _bookService.UpdateBookAsync(book);
            return Ok("Book updated successfully");
        }
        [HttpDelete("DeleteBook/{bookId}")]
        public async Task<IActionResult> DeleteBook(int bookId)
        {
            var existingBook = await _bookService.GetBookByIdAsync(bookId);
            if (existingBook == null)
            {
                return BadRequest();
            }
            await _bookService.DeleteBookAsync(bookId);
            return Ok("Book deleted successfully");
        }
    }
}
