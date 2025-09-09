using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVCExample1.Data;
using MVCExample1.Models;

namespace MVCExample1.Controllers
{
    public class DoctorsController : Controller
    {
        private readonly ApplicationDbContext _context;
        public DoctorsController(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            List<Doctor> plist = _context.doctors.ToList();
            return View(plist);
        }
        
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(string Name, string Qualification)
        {

            Doctor d = new Doctor();
            d.Name = Name;
            d.Qualification = Qualification;
            _context.Add(d);
            _context.SaveChanges();
            return RedirectToAction("index");
        }
        public IActionResult Edit(int Id)
        {
            if (Id == null)
                return NotFound();
            Doctor d = _context.doctors.Find(Id);
            return View(d);
        }
        [HttpPost]
        public IActionResult Edit(Doctor d)
        {
            _context.doctors.Update(d);
            _context.SaveChanges();
            return RedirectToAction("index");

        }
        public IActionResult Delete(int Id)
        {

            return View(_context.doctors.Find(Id));
        }
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteMethod(int Id)
        {
            _context.doctors.Remove(_context.doctors.Find(Id));
            _context.SaveChanges();
            return RedirectToAction("index");
        }
        public IActionResult GetDocsBySpeciality(string speciality)
        {
            var query = _context.doctors.AsQueryable();

            if (!string.IsNullOrEmpty(speciality))
            {
                query = query.Where(d => d.Qualification == speciality);
            }

            var result = query.ToList();
            return View(result);
        }
        public async Task<IActionResult> GetDoctorsByExperience()
        {
            return View();
        }



    }
}
