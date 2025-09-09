using LibModels;
using LibraryRepository.ILibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryRepository.Library
{
    public class BookRep : IBook
    {
        private readonly LibraryContext _context;
        public BookRep(LibraryContext context)
        {
            _context = context;
        }
        public string AddBook(Book book)
        {
            try
            {
                _context.Books.Add(book);
                _context.SaveChanges();
                return "Successful addition of new book!";
            }
            catch(Exception ex)
            {
                return "Addition of book failed with message: " + ex.InnerException;
            }
            
        }

        public string DeleteBook(int id)
        {
            throw new NotImplementedException();
        }

        public List<Book> GetBooks()
        {
            return _context.Books.ToList();
        }

        public string UpdateBook(Book book)
        {
            throw new NotImplementedException();
        }
    }
}
