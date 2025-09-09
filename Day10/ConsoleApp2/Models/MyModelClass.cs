using System.Collections.Generic;

namespace ConsoleApp2.Models
{
    public class Book
    {
        public int Id { get; set; }

        public string Type { get; set; }

        public int AuthorId { get; set; }

        public string Description { get; set; }

        public virtual Author Author { get; set; }
    }

    public class Author
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public virtual ICollection<Book> Books { get; set; } = new List<Book>();
    }
}
