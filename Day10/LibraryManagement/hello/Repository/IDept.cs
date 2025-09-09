using BsModels;
using System.Collections.Generic;

namespace Repository
{
    public interface IDept
    {
        IEnumerable<Department> GetAll();
        Department GetById(int id);
        void Add(Department dept);
        void Update(Department dept);
        void Delete(int id);
    }
}
