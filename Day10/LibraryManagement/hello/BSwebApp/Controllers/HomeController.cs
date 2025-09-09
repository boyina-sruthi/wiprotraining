using BSwebApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Repository;
using System.Diagnostics;
using System.Linq;

namespace BSwebApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly RepoContext _context;   // 

        public HomeController(ILogger<HomeController> logger, RepoContext context)  
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            
            var employees = (from e in _context.Employees
                             join d in _context.Departments
                             on e.DeptId equals d.DeptId
                             select new
                             {
                                 e.EmpId,
                                 e.EmpName,
                                 DeptName = d.DeptName
                             }).ToList();

            return View(employees);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

    }
}
