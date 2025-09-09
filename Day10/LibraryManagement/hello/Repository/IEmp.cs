using BsModels;
using System.Collections.Generic;

namespace Repository
{
    public interface IEmp
    {
        IEnumerable<Employee> GetAll();
        Employee GetById(int id);
        void Add(Employee emp);
        void Update(Employee emp);
        void Delete(int id);
    }
}
