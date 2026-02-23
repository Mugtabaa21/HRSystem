using hrr.Dtos;

namespace hrr.Service.AttendanceService
{
    public interface IAttendanceService
    {
        Task<IEnumerable<AttendanceDto>> GetAllAttendances();
        Task<AttendanceDto?> GetAttendanceById(Guid id);
        Task<AttendanceDto> CreateAttendance(CreateAttendanceDto attendanceDto);
        Task<AttendanceDto?> UpdateAttendance(Guid id, UpdateAttendanceDto attendanceDto);
        Task DeleteAttendance(Guid id);
    }
}