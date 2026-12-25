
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
        public async Task<IActionResult> AddBook([FromBody] CreateBookRequest createBookRequest)
        {
            // var book = new { Id = 1, Name = "la odisea" };
            // return Ok(book);
            var newBook = await _bookService.AddBook(createBookRequest.title);
            return Ok(newBook);
        }

        [HttpGet]
        public IActionResult GetBooks()
        {
            var books = new[]
            {
                new { Id = 1, Name = "la odisea" }, 
                new { Id = 1, Name = "the hunger games" }
            };

            return Ok(books);
        }
    }


    public sealed record CreateBookRequest(string title);
}
