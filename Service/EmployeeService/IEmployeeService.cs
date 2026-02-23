using hrr.Dtos;

namespace hrr.Service.EmployeeService
{
    public interface IEmployeeService
    {
        Task<IEnumerable<EmployeeDto>> GetAllEmployees();
        Task<EmployeeDto?> GetEmployeeById(Guid id);
        Task<EmployeeDto> CreateEmployee(CreateEmployeeDto employeeDto);
        Task<EmployeeDto?> UpdateEmployee(Guid id, UpdateEmployeeDto employeeDto);
        Task DeleteEmployee(Guid id);
    }
}
