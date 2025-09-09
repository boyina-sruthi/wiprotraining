namespace WebApplication3.Models
{
    public class DbModels
    {
        public class Book
        {
            public int Id { get; set; }

            public string Type { get; set; } = null!;

            public int AuthorId { get; set; }

            public string Description { get; set; } = null!;

            public virtual Author Author { get; set; } = null!;
        }
        public class Author
        {
            public int Id { get; set; }

            public string Name { get; set; } = null!;

            public virtual ICollection<Book> Books { get; set; } = new List<Book>();
        }
    }
}
