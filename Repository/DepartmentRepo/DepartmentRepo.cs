using hrr.Data;
using hrr.Models;
using Microsoft.EntityFrameworkCore;

namespace hrr.Repository.DepartmentRepo
{
    public class DepartmentRepo : IDepartmentRepo
    {
        private readonly AppDbContext _context;
        public DepartmentRepo(AppDbContext context) { _context = context; }

        public async Task<Department> CreateDepartment(Department department)
        {          
            await _context.Departments.AddAsync(department);
            await _context.SaveChangesAsync();
            return department;
        }

        public async Task DeleteDepartment(Guid id)
        {           
            var department = await _context.Departments.FindAsync(id);
            if (department != null)
            {
                _context.Departments.Remove(department);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Department>> GetAllDepartments()
        {            
            return await _context.Departments.ToListAsync();
        }

        public async Task<Department?> GetDepartmentById(Guid id)
        {            
            return await _context.Departments.FindAsync(id);
        }

        public async Task<Department?> UpdateDepartment(Guid id, Department department)
        {
            var existingDepartment = await _context.Departments.FindAsync(id);
            if (existingDepartment == null)
            {
                return null;
            }
            existingDepartment.Name = department.Name;           
            await _context.SaveChangesAsync();
            return existingDepartment;
        }
    }
}
