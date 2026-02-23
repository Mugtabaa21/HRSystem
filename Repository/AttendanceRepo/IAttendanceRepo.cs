using hrr.Models;

namespace hrr.Repository.AttendanceRepo
{
    public interface IAttendanceRepo
    {
        Task<IEnumerable<Attendance>> GetAllAttendances();
        Task<Attendance?> GetAttendanceById(Guid id);
        Task<Attendance> CreateAttendance(Attendance attendance);
        Task<Attendance?> UpdateAttendance(Guid id, Attendance attendance);
        Task DeleteAttendance(Guid id);
    }
}
