using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleApp2.Models;

namespace ConsoleApp2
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
            foreach(DataRow drow in dt.Rows)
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

    }
}
