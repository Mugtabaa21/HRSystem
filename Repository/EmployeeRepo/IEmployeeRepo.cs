using hrr.Dtos;
using hrr.Models;

namespace hrr.Repository.EmployeeRepo
{
    public interface IEmployeeRepo
    {
        Task<IEnumerable<Employee>> GetAllEmployees();
        Task<Employee?> GetEmployeeById(Guid id);
        Task<Employee> CreateEmployee(Employee Employee);
        Task<Employee?> UpdateEmployee(Guid id,Employee Employee);
        Task DeleteEmployee(Guid id);
    }
}
