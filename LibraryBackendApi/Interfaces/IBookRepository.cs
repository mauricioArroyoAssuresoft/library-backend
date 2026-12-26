using LibraryBackendApi.Models;

namespace LibraryBackendApi.Interfaces
{
  public interface IBookRepository
  {
    Task<Book?> GetById(Guid bookId);
    Task<Book> Save(Book book);
  }

}