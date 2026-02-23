using hrr.Dtos;
using hrr.Models;

namespace hrr.Service.DepartmentService
{
    public interface IDepartmentService
    {
        Task<IEnumerable<DepartmentDto>> GetAllDepartments();
        Task<DepartmentDto?> GetDepartmentById(Guid id);
        Task<DepartmentDto> CreateDepartment(CreateDepartmentDto departmentDto);
        Task<DepartmentDto?> UpdateDepartment(Guid id, UpdateDepartmentDto departmentDto);
        Task DeleteDepartment(Guid id);
    }
}
