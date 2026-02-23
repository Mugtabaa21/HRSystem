using hrr.Models;

namespace hrr.Repository.DepartmentRepo
{
    public interface IDepartmentRepo
    {
        Task<IEnumerable<Department>> GetAllDepartments();
        Task<Department?> GetDepartmentById(Guid id);
        Task<Department> CreateDepartment(Department department);
        Task<Department?> UpdateDepartment(Guid id, Department department);
        Task DeleteDepartment(Guid id);        
    }
}
