using ConsoleApp1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            CRUD C = new CRUD();
            List<Book> bookList = C.GetBooks();
            foreach(Book b in bookList)
            {
                Console.WriteLine($"ID :{b.Id} | AuthorID: {b.AuthorId} | Type:{b.Type} | Description: {b.Description}");
            }
            CRUD crud = new CRUD();
            Console.WriteLine("\n Get Book By Id (Enter Id):");
            int id = Convert.ToInt32(Console.ReadLine());
            var singleBook = crud.GetBookById(id);
            if (singleBook != null)
            {
                Console.WriteLine($"Found Book -> {singleBook.Description} ({singleBook.Type})");
            }
            else
            {
                Console.WriteLine(" Book not found");
            }
            Book newBook = new Book()
            {
                AuthorId = 1,
                Description = "C# Basics Guide",
                Type = "Programming"
            };
            crud.AddBook(newBook);
            Console.WriteLine("Book Added!");

        }
    }
}
