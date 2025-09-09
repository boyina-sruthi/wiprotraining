using Microsoft.AspNetCore.Mvc;

namespace WebApplication3.Controllers
{
    public class BooksController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
