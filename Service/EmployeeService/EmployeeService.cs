using hrr.Dtos;
using hrr.Models;
using hrr.Repository.EmployeeRepo;
using hrr.Repository.DepartmentRepo;

namespace hrr.Service.EmployeeService
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepo _employeeRepo;
        private readonly IDepartmentRepo _departmentRepo;

        public EmployeeService(IEmployeeRepo employeeRepo, IDepartmentRepo departmentRepo)
        {
            _employeeRepo = employeeRepo;
            _departmentRepo = departmentRepo;
        }

        public async Task<IEnumerable<EmployeeDto>> GetAllEmployees()
        {
            var employees = await _employeeRepo.GetAllEmployees();
            return employees.Select(e => new EmployeeDto
            {
                Id = e.Id,
                FirstName = e.FirstName ?? string.Empty,
                LastName = e.LastName ?? string.Empty,
                Email = e.Email ?? string.Empty,
                Salary = e.Salary ?? 0m,
                DepartmentId = e.DepartmentId,
                DepartmentName = e.Department?.Name ?? "No Department assigned"
            });
        }

        public async Task<EmployeeDto?> GetEmployeeById(Guid id)
        {
            var employee = await _employeeRepo.GetEmployeeById(id);
            if (employee == null) return null;

            return new EmployeeDto
            {
                Id = employee.Id,
                FirstName = employee.FirstName ?? string.Empty,
                LastName = employee.LastName ?? string.Empty,
                Email = employee.Email ?? string.Empty,
                Salary = employee.Salary ?? 0m,
                DepartmentId = employee.DepartmentId,
                // CHANGED 'e' to 'employee'
                DepartmentName = employee.Department?.Name ?? "No Department assigned"
            };
        }

        public async Task<EmployeeDto> CreateEmployee(CreateEmployeeDto employeeDto)
        {
            var department = await _departmentRepo.GetDepartmentById(employeeDto.DepartmentId);
            if (department == null)
            {
                throw new KeyNotFoundException("The selected department does not exist.");
            }

            var employee = new Employee
            {
                Id = Guid.NewGuid(),
                FirstName = employeeDto.FirstName,
                LastName = employeeDto.LastName,
                Email = employeeDto.Email,
                Salary = employeeDto.Salary,
                DepartmentId = employeeDto.DepartmentId
            };

            var createdEmployee = await _employeeRepo.CreateEmployee(employee);

            return new EmployeeDto
            {
                Id = createdEmployee.Id,
                FirstName = createdEmployee.FirstName ?? string.Empty,
                LastName = createdEmployee.LastName ?? string.Empty,
                Email = createdEmployee.Email ?? string.Empty,
                Salary = createdEmployee.Salary ?? 0m,
                DepartmentId = createdEmployee.DepartmentId,
                DepartmentName = department.Name
            };
        }

        public async Task<EmployeeDto?> UpdateEmployee(Guid id, UpdateEmployeeDto employeeDto)
        {
            var existingEmployee = await _employeeRepo.GetEmployeeById(id);
            if (existingEmployee == null) return null;

            existingEmployee.FirstName = employeeDto.FirstName ?? existingEmployee.FirstName;
            existingEmployee.LastName = employeeDto.LastName ?? existingEmployee.LastName;
            existingEmployee.Email = employeeDto.Email ?? existingEmployee.Email;

            if (employeeDto.Salary.HasValue)
                existingEmployee.Salary = employeeDto.Salary.Value;

            if (employeeDto.DepartmentId.HasValue)
                existingEmployee.DepartmentId = employeeDto.DepartmentId.Value;

            await _employeeRepo.UpdateEmployee(id, existingEmployee);

            return new EmployeeDto
            {
                Id = existingEmployee.Id,
                FirstName = existingEmployee.FirstName ?? string.Empty,
                LastName = existingEmployee.LastName ?? string.Empty,
                Email = existingEmployee.Email ?? string.Empty,
                Salary = existingEmployee.Salary ?? 0m,
                DepartmentId = existingEmployee.DepartmentId,
                DepartmentName = existingEmployee.Department?.Name ?? "No Department assigned"
            };
        }

        public async Task DeleteEmployee(Guid id)
        {
            await _employeeRepo.DeleteEmployee(id);
        }
    }
}