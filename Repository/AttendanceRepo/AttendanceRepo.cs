using hrr.Data;
using hrr.Models;
using Microsoft.EntityFrameworkCore;

namespace hrr.Repository.AttendanceRepo
{
    public class AttendanceRepo : IAttendanceRepo
    {
        private readonly AppDbContext _context;

        public AttendanceRepo(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Attendance>> GetAllAttendances()
        {
            return await _context.Attendances.ToListAsync();
        }

        public async Task<Attendance?> GetAttendanceById(Guid id)
        {
            return await _context.Attendances.FindAsync(id);
        }

        public async Task<Attendance> CreateAttendance(Attendance attendance)
        {
            await _context.Attendances.AddAsync(attendance);
            await _context.SaveChangesAsync();
            return attendance;
        }

        public async Task<Attendance?> UpdateAttendance(Guid id, Attendance attendance)
        { 
            await _context.SaveChangesAsync();
            return attendance;
        }

        public async Task DeleteAttendance(Guid id)
        {
            var attendance = await _context.Attendances.FindAsync(id);
            if (attendance != null)
            {
                _context.Attendances.Remove(attendance);
                await _context.SaveChangesAsync();
            }
        }
    }
}