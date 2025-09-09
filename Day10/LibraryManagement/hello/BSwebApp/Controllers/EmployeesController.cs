using Microsoft.AspNetCore.Mvc;
using Repository;
using BsModels;

namespace YourProjectNamespace.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeesController : ControllerBase
    {
        private readonly IRepoGeneric<Employee> _employeeRepository;

        public EmployeesController(IRepoGeneric<Employee> employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var emps = _employeeRepository.GetAll();
            return Ok(emps);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var emp = _employeeRepository.GetByID(id);
            if (emp == null)
                return NotFound();

            return Ok(emp);
        }

        [HttpPost]
        public IActionResult Create(Employee employee)
        {
            _employeeRepository.Create(employee);
            return CreatedAtAction(nameof(GetById), new { id = employee.EmpId }, employee);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, Employee employee)
        {
            if (id != employee.EmpId)
                return BadRequest();

            _employeeRepository.Update(employee);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var emp = _employeeRepository.GetByID(id);
            if (emp == null)
                return NotFound();

            _employeeRepository.Delete(emp);
            return NoContent();
        }
    }
}
