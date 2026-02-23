using hrr.Dtos;
using hrr.Service.EmployeeService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace hrr.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;
        public EmployeeController(IEmployeeService employeeService) { _employeeService = employeeService; }

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _employeeService.GetAllEmployees());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var emp = await _employeeService.GetEmployeeById(id);
            return emp == null ? NotFound() : Ok(emp);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateEmployeeDto dto) => Ok(await _employeeService.CreateEmployee(dto));

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, UpdateEmployeeDto dto)
        {
            var updated = await _employeeService.UpdateEmployee(id, dto);
            return updated == null ? NotFound() : Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _employeeService.DeleteEmployee(id);
            return NoContent();
        }
    }
}