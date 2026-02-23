using hrr.Dtos;
using hrr.Models;
using hrr.Repository.LeaveRequestRepo;

namespace hrr.Service.LeaveRequestService
{
    public class LeaveRequestService : ILeaveRequestService
    {
        private readonly ILeaveRequestRepo _leaveRepo;

        public LeaveRequestService(ILeaveRequestRepo leaveRepo)
        {
            _leaveRepo = leaveRepo;
        }

        public async Task<IEnumerable<LeaveRequestDto>> GetAllLeaveRequests()
        {
            var requests = await _leaveRepo.GetAllLeaveRequests();
            return requests.Select(r => new LeaveRequestDto
            {
                Id = r.Id,
                EmployeeId = r.EmployeeId,
                StartDate = r.StartDate,
                EndDate = r.EndDate,
                Reason = r.Reason,
                Status = r.Status
            });
        }

        public async Task<LeaveRequestDto?> GetLeaveRequestById(Guid id)
        {
            var r = await _leaveRepo.GetLeaveRequestById(id);
            if (r == null) return null;

            return new LeaveRequestDto
            {
                Id = r.Id,
                EmployeeId = r.EmployeeId,
                StartDate = r.StartDate,
                EndDate = r.EndDate,
                Reason = r.Reason,
                Status = r.Status
            };
        }

        public async Task<LeaveRequestDto> CreateLeaveRequest(CreateLeaveRequestDto dto)
        {
            var leaveRequest = new LeaveRequest
            {
                Id = Guid.NewGuid(),
                EmployeeId = dto.EmployeeId,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                Reason = dto.Reason,
                Status = dto.Status ?? "Pending" // Default status
            };

            var created = await _leaveRepo.CreateLeaveRequest(leaveRequest);

            return new LeaveRequestDto
            {
                Id = created.Id,
                EmployeeId = created.EmployeeId,
                StartDate = created.StartDate,
                EndDate = created.EndDate,
                Reason = created.Reason,
                Status = created.Status
            };
        }

        public async Task<LeaveRequestDto?> UpdateLeaveRequest(Guid id, UpdateLeaveRequestDto dto)
        {
            var existing = await _leaveRepo.GetLeaveRequestById(id);
            if (existing == null) return null;

            existing.StartDate = dto.StartDate;
            existing.EndDate = dto.EndDate;
            existing.Reason = dto.Reason ?? existing.Reason;
            existing.Status = dto.Status ?? existing.Status;

            await _leaveRepo.UpdateLeaveRequest(id, existing);

            return new LeaveRequestDto
            {
                Id = existing.Id,
                EmployeeId = existing.EmployeeId,
                StartDate = existing.StartDate,
                EndDate = existing.EndDate,
                Reason = existing.Reason,
                Status = existing.Status
            };
        }

        public async Task DeleteLeaveRequest(Guid id)
        {
            await _leaveRepo.DeleteLeaveRequest(id);
        }
    }
}