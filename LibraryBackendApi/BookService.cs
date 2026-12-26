using LibraryBackendApi.Data;
using LibraryBackendApi.Infrastructure;
using LibraryBackendApi.Interfaces;
using LibraryBackendApi.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryBackendApi.Services
{
    public class BookService
    {
        private readonly LibraryDbContext _libraryDbContext;
        private readonly IBookRepository _bookRepository;

        public BookService(
            LibraryDbContext libraryDbContext,
            IBookRepository bookRepository
            )
        {
            _libraryDbContext = libraryDbContext;
            _bookRepository = bookRepository;
        }

        public async Task<Book> AddBook(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                throw new ArgumentException("the title is required.", nameof(title));
            }

            var book = new Book()
            {
                Title = title,
                IsAvailble = true
            };
            await _libraryDbContext.Books.AddAsync(book);
            await _libraryDbContext.SaveChangesAsync();

            return book;
        }

        public async Task<IEnumerable<Book>> GetBooks()
        {
            return await _libraryDbContext.Books.ToListAsync();
        }

        public async Task<Book> MarkAsBorrowed(Guid bookId)
        {
            var book = await GetRequiredBook(bookId);
            if (!book.IsAvailble)
            {
                throw new InvalidOperationException("book is already borrowed");
            }

            book.IsAvailble = false;
            var bookUpdated = await _bookRepository.Save(book);

            return bookUpdated;
        }

        private async Task<Book> GetRequiredBook(Guid bookId)
        {
            return await _bookRepository.GetById(bookId) ?? throw new KeyNotFoundException($"book with {bookId} was not found");
        }

    }
}