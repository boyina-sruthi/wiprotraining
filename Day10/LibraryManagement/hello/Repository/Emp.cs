using BsModels;
using System.Collections.Generic;
using System.Linq;

namespace Repository
{
    public class Emp : IEmp
    {
        private readonly RepoContext _context;

        public Emp(RepoContext context)
        {
            _context = context;
        }

        public IEnumerable<Employee> GetAll()
        {
            return _context.Employees.ToList();
        }

        public Employee GetById(int id)
        {
            return _context.Employees.Find(id);
        }

        public void Add(Employee emp)
        {
            _context.Employees.Add(emp);
            _context.SaveChanges();
        }

        public void Update(Employee emp)
        {
            _context.Employees.Update(emp);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var emp = _context.Employees.Find(id);
            if (emp != null)
            {
                _context.Employees.Remove(emp);
                _context.SaveChanges();
            }
        }
    }
}
