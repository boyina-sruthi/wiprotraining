using BsModels;
using System.Collections.Generic;
using System.Linq;

namespace Repository
{
    public class Dept : IDept
    {
        private readonly RepoContext _context;

        public Dept(RepoContext context)
        {
            _context = context;
        }

        public IEnumerable<Department> GetAll()
        {
            return _context.Departments.ToList();
        }

        public Department GetById(int id)
        {
            return _context.Departments.Find(id);
        }

        public void Add(Department dept)
        {
            _context.Departments.Add(dept);
            _context.SaveChanges();
        }

        public void Update(Department dept)
        {
            _context.Departments.Update(dept);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var dept = _context.Departments.Find(id);
            if (dept != null)
            {
                _context.Departments.Remove(dept);
                _context.SaveChanges();
            }
        }
    }
}
