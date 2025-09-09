using BsModels;
using Repository;
using System.Collections.Generic;

namespace Services
{
    public class DeptService : IDeptService
    {
        private readonly IDept _deptRepo;

        public DeptService(IDept deptRepo)
        {
            _deptRepo = deptRepo;
        }

        public IEnumerable<Department> GetAllDepartments()
        {
            return _deptRepo.GetAll();
        }

        public Department GetDepartmentById(int id)
        {
            return _deptRepo.GetById(id);
        }

        public void AddDepartment(Department dept)
        {
            _deptRepo.Add(dept);
        }

        public void UpdateDepartment(Department dept)
        {
            _deptRepo.Update(dept);
        }

        public void DeleteDepartment(int id)
        {
            _deptRepo.Delete(id);
        }
    }
}
