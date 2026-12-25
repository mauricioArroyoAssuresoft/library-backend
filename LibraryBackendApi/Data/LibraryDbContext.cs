


using LibraryBackendApi.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryBackendApi.Data
{
    public class LibraryDbContext : DbContext
    {
        public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options)
        {

        }

        public DbSet<Book> Books { get; set; }

    }
}