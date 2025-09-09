using BsModels;
using System.Collections.Generic;

namespace Services
{
    public interface IDeptService
    {
        IEnumerable<Department> GetAllDepartments();
        Department GetDepartmentById(int id);
        void AddDepartment(Department dept);
        void UpdateDepartment(Department dept);
        void DeleteDepartment(int id);
    }
}
