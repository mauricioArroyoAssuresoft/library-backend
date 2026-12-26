
using LibraryBackendApi.Data;
using LibraryBackendApi.Interfaces;
using LibraryBackendApi.Models;

namespace LibraryBackendApi.Infrastructure
{
  public class EfBookRepository : IBookRepository
  {
    private readonly LibraryDbContext _libraryDbContext;

    public EfBookRepository(LibraryDbContext libraryDbContext)
    {
      _libraryDbContext = libraryDbContext;
    }

    public async Task<Book?> GetById(Guid bookId)
    {
      return await _libraryDbContext.Books.FindAsync(bookId);
    }


    public async Task<Book> Save(Book book)
    {
      var existingBook = await _libraryDbContext.Books.FindAsync(book.Id);
      if(existingBook is null)
      {
        _libraryDbContext.Books.Add(book);
      }
      else
      {
        _libraryDbContext.Entry(existingBook).CurrentValues.SetValues(book);
      }

      await _libraryDbContext.SaveChangesAsync();
      return book;
    }
  }
}