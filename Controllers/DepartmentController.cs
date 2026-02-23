using hrr.Dtos;
using hrr.Service.DepartmentService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace hrr.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartmentService _departmentService;
        public DepartmentController(IDepartmentService departmentService)
        {
            _departmentService = departmentService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllDepartments() =>
            Ok(await _departmentService.GetAllDepartments());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetDepartmentById(Guid id)
        {
            var department = await _departmentService.GetDepartmentById(id);
            if (department == null)
            {
                return NotFound();
            }
            return Ok(department);
        }

        [HttpPost]
        public async Task<IActionResult> CreateDepartment(CreateDepartmentDto departmentDto) =>
            Ok(await _departmentService.CreateDepartment(departmentDto));

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDepartment(Guid id, UpdateDepartmentDto departmentDto)
        {
            var updatedDepartment = await _departmentService.UpdateDepartment(id, departmentDto);
            if (updatedDepartment == null)
            {
                return NotFound();
            }
            return Ok(updatedDepartment);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDepartment(Guid id)
        {
            await _departmentService.DeleteDepartment(id);
            return NoContent();
        }
    }
}
