using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleApp1.Models;

namespace ConsoleApp1
{

    public class CRUD
    {
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["MyConnection"].ToString());
        public List<Book> GetBooks()
        {
            List<Book> booklist = new List<Book>();
            SqlCommand cmd = new SqlCommand("select * from books", con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            foreach (DataRow drow in dt.Rows)
            {
                Book b = new Book()
                {
                    Id = int.Parse(drow["Id"].ToString()),
                    AuthorId = int.Parse(drow["AuthorId"].ToString()),
                    Description = drow["Description"].ToString(),
                    Type = drow["Type"].ToString()
                };
                booklist.Add(b);
            }
            return booklist;
        }
        public Book GetBookById(int id)
        {
            SqlCommand cmd = new SqlCommand("SELECT * FROM Books WHERE Id = @Id", con);
            cmd.Parameters.AddWithValue("@Id", id);
            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            Book book = null;
            if (dr.Read())
            {
                book = new Book()
                {
                    Id = Convert.ToInt32(dr["Id"]),
                    AuthorId = Convert.ToInt32(dr["AuthorId"]),
                    Description = dr["Description"].ToString(),
                    Type = dr["Type"].ToString()
                };
            }
            con.Close();
            return book;
        }
        public void AddBook(Book book)
        {
            SqlCommand cmd = new SqlCommand("INSERT INTO Books (AuthorId, Description, Type) VALUES (@AuthorId, @Description, @Type)", con);
            cmd.Parameters.AddWithValue("@AuthorId", book.AuthorId);
            cmd.Parameters.AddWithValue("@Description", book.Description);
            cmd.Parameters.AddWithValue("@Type", book.Type);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
        }
    }
}
