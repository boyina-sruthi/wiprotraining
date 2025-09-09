using LibModels;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;

namespace LibraryRepository
{
    public class LibraryContext:DbContext
    {
        public LibraryContext(DbContextOptions<LibraryContext> options): base(options)
        {
            
        }
        public DbSet<Author> Authors { get; set; }
        public DbSet<Book> Books { get; set; } 
    }
}
