using BsModels;
using Repository;
using System.Collections.Generic;

namespace Services
{
    public class EmpService : IEmpService
    {
        private readonly IEmp _empRepo;

        public EmpService(IEmp empRepo)
        {
            _empRepo = empRepo;
        }

        public IEnumerable<Employee> GetAllEmployees()
        {
            return _empRepo.GetAll();
        }

        public Employee GetEmployeeById(int id)
        {
            return _empRepo.GetById(id);
        }

        public void AddEmployee(Employee emp)
        {
            _empRepo.Add(emp);
        }

        public void UpdateEmployee(Employee emp)
        {
            _empRepo.Update(emp);
        }

        public void DeleteEmployee(int id)
        {
            _empRepo.Delete(id);
        }
    }
}
