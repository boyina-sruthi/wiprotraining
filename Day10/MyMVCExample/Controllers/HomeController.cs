using Microsoft.AspNetCore.Mvc;
using MyMVCExample.Models;
using System.Diagnostics;

namespace MyMVCExample.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            HttpContext.Session.SetString("SessionMessage", "Welcome, Vineela! This is your session message.");
            return View();
        }

        public IActionResult Privacy()
        {
            var msg = HttpContext.Session.GetString("SessionMessage");
            ViewBag.SessionMessage = msg;
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
