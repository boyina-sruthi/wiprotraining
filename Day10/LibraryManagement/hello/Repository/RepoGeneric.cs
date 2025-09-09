using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Repository
{
    // Generic Repository Interface
    public interface IRepoGeneric<T> where T : class
    {
        IEnumerable<T> GetAll();
        T GetByID(int? id);
        string Create(T obj);
        string Update(T obj);
        string Delete(T obj);
    }

    // Generic Repository Implementation
    public class RepoGeneric<T> : IRepoGeneric<T> where T : class
    {
        private readonly RepoContext _context;
        private readonly DbSet<T> _db;

        public RepoGeneric(RepoContext context)
        {
            _context = context;
            _db = _context.Set<T>();
        }

        public IEnumerable<T> GetAll()
        {
            return _db.ToList();
        }

        public T GetByID(int? id)
        {
            return _db.Find(id);
        }

        public string Create(T obj)
        {
            _db.Add(obj);
            _context.SaveChanges();
            return "Record Added Successfully";
        }

        public string Update(T obj)
        {
            _db.Update(obj);
            _context.SaveChanges();
            return "Record Updated Successfully";
        }

        public string Delete(T obj)
        {
            _db.Remove(obj);
            _context.SaveChanges();
            return "Record Deleted Successfully";
        }
    }
}
