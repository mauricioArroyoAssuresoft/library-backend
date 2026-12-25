
using LibraryBackendApi.Data;
using LibraryBackendApi.Models;

namespace LibraryBackendApi.Services
{
    public class BookService
    {
        private readonly LibraryDbContext _libraryContext;

        public BookService(LibraryDbContext libraryDbContext)
        {
            _libraryContext = libraryDbContext;
        }

        public async Task<Book> AddBook(string title)
        {
            var book = new Book()
            {
                Title = title,
                IsAvailble = true
            };

            await _libraryContext.Books.AddAsync(book);
            await _libraryContext.SaveChangesAsync();

            return book;
        }
    }
}