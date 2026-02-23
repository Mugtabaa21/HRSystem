using hrr.Dtos;
using hrr.Models;
using hrr.Repository.DepartmentRepo;

namespace hrr.Service.DepartmentService
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IDepartmentRepo _departmentRepo;

        public DepartmentService(IDepartmentRepo departmentRepo)
        {
            _departmentRepo = departmentRepo;
        }

        public async Task<IEnumerable<DepartmentDto>> GetAllDepartments()
        {
            var departments = await _departmentRepo.GetAllDepartments();
            return departments.Select(d => new DepartmentDto
            {
                Id = d.Id,
                Name = d.Name
            });
        }

        public async Task<DepartmentDto?> GetDepartmentById(Guid id)
        {
            var department = await _departmentRepo.GetDepartmentById(id);
            if (department == null)
            {
                return null;
            }

            return new DepartmentDto
            {
                Id = department.Id,
                Name = department.Name
            };
        }

        public async Task<DepartmentDto> CreateDepartment(CreateDepartmentDto departmentDto)
        {
            var department = new Department
            {
                Id = Guid.NewGuid(),
                Name = departmentDto.Name
            };

            var createdDepartment = await _departmentRepo.CreateDepartment(department);

            return new DepartmentDto
            {
                Id = createdDepartment.Id,
                Name = createdDepartment.Name
            };
        }

        public async Task<DepartmentDto?> UpdateDepartment(Guid id, UpdateDepartmentDto departmentDto)
        {
            var existingDepartment = await _departmentRepo.GetDepartmentById(id);
            if (existingDepartment == null)
            {
                return null;
            }

            existingDepartment.Name = departmentDto.Name ?? existingDepartment.Name;

            await _departmentRepo.UpdateDepartment(id, existingDepartment);

            return new DepartmentDto
            {
                Id = existingDepartment.Id,
                Name = existingDepartment.Name
            };
        }

        public async Task DeleteDepartment(Guid id)
        {
            await _departmentRepo.DeleteDepartment(id);
        }
    }
}