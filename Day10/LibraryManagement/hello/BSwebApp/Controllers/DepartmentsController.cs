using Microsoft.AspNetCore.Mvc;
using Repository;
using BsModels;

namespace YourProjectNamespace.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DepartmentsController : ControllerBase
    {
        private readonly IRepoGeneric<Department> _departmentRepository;

        public DepartmentsController(IRepoGeneric<Department> departmentRepository)
        {
            _departmentRepository = departmentRepository;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var depts = _departmentRepository.GetAll();
            return Ok(depts);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var dept = _departmentRepository.GetByID(id);
            if (dept == null)
                return NotFound();

            return Ok(dept);
        }

        [HttpPost]
        public IActionResult Create(Department department)
        {
            _departmentRepository.Create(department);
            return CreatedAtAction(nameof(GetById), new { id = department.DeptId }, department);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, Department department)
        {
            if (id != department.DeptId)
                return BadRequest();

            _departmentRepository.Update(department);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var dept = _departmentRepository.GetByID(id);
            if (dept == null)
                return NotFound();

            _departmentRepository.Delete(dept);
            return NoContent();
        }
    }
}
