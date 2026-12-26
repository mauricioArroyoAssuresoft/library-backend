using LibraryBackendApi.Models;
using LibraryBackendApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryBackendApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly BookService _bookService;
        public BooksController(BookService bookService)
        {
            _bookService = bookService;
        }

        [HttpPost]
        public async Task<ActionResult<Book>> AddBook([FromBody] CreateBookRequest createBookRequest)
        {
            try
            {
                var newBook = await _bookService.AddBook(createBookRequest.title);
                return Ok(newBook);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        public async Task<ActionResult<Book[]>> GetBooks()
        {
            var allBooks = await _bookService.GetBooks();

            return Ok(allBooks);
        }

        [HttpPost("{bookId}/borrow")]
        public async Task<ActionResult<Book>> MarkAsBorrowed([FromRoute] Guid bookId)
        {
            try
            {
                var bookUpdated = await _bookService.MarkAsBorrowed(bookId);
                return Ok(bookUpdated);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        public sealed record CreateBookRequest(string title);
    }
}



