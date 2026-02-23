using hrr.Dtos;
using hrr.Models;
using hrr.Repository.AttendanceRepo;

namespace hrr.Service.AttendanceService
{
    public class AttendanceService : IAttendanceService
    {
        private readonly IAttendanceRepo _attendanceRepo;

        public AttendanceService(IAttendanceRepo attendanceRepo)
        {
            _attendanceRepo = attendanceRepo;
        }

        public async Task<IEnumerable<AttendanceDto>> GetAllAttendances()
        {
            var attendances = await _attendanceRepo.GetAllAttendances();
            return attendances.Select(a => new AttendanceDto
            {
                Id = a.Id,
                EmployeeId = a.EmployeeId,
                Date = (DateTime)a.Date,
                CheckInTime = (DateTime)a.CheckInTime,
                CheckOutTime = a.CheckOutTime
            });
        }

        public async Task<AttendanceDto?> GetAttendanceById(Guid id)
        {
            var attendance = await _attendanceRepo.GetAttendanceById(id);
            if (attendance == null) return null;

            return new AttendanceDto
            {
                Id = attendance.Id,
                EmployeeId = attendance.EmployeeId,
                Date = (DateTime)attendance.Date,
                CheckInTime = (DateTime)attendance.CheckInTime,
                CheckOutTime = attendance.CheckOutTime
            };
        }

        public async Task<AttendanceDto> CreateAttendance(CreateAttendanceDto attendanceDto)
        {
            var attendance = new Attendance
            {
                Id = Guid.NewGuid(),
                EmployeeId = attendanceDto.EmployeeId,
                Date = attendanceDto.Date,
                CheckInTime = attendanceDto.CheckInTime,
                CheckOutTime = attendanceDto.CheckOutTime
            };

            var createdAttendance = await _attendanceRepo.CreateAttendance(attendance);

            return new AttendanceDto
            {
                Id = createdAttendance.Id,
                EmployeeId = createdAttendance.EmployeeId,
                Date = (DateTime)createdAttendance.Date,
                CheckInTime = (DateTime)createdAttendance.CheckInTime,
                CheckOutTime = createdAttendance.CheckOutTime
            };
        }

        public async Task<AttendanceDto?> UpdateAttendance(Guid id, UpdateAttendanceDto attendanceDto)
        {
            var existingAttendance = await _attendanceRepo.GetAttendanceById(id);
            if (existingAttendance == null)
            {
                return null;
            }

            // Updating fields (Date and Times are value types, so we replace them)
            existingAttendance.Date = attendanceDto.Date;
            existingAttendance.CheckInTime = attendanceDto.CheckInTime;
            existingAttendance.CheckOutTime = attendanceDto.CheckOutTime ?? existingAttendance.CheckOutTime;

            await _attendanceRepo.UpdateAttendance(id, existingAttendance);

            return new AttendanceDto
            {
                Id = existingAttendance.Id,
                EmployeeId = existingAttendance.EmployeeId,
                Date = (DateTime)existingAttendance.Date,
                CheckInTime = (DateTime)existingAttendance.CheckInTime,
                CheckOutTime = existingAttendance.CheckOutTime
            };
        }

        public async Task DeleteAttendance(Guid id)
        {
            await _attendanceRepo.DeleteAttendance(id);
        }
    }
}