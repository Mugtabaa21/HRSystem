using hrr.Dtos;

namespace hrr.Service.LeaveRequestService
{
    public interface ILeaveRequestService
    {
        Task<IEnumerable<LeaveRequestDto>> GetAllLeaveRequests();
        Task<LeaveRequestDto?> GetLeaveRequestById(Guid id);
        Task<LeaveRequestDto> CreateLeaveRequest(CreateLeaveRequestDto leaveRequestDto);
        Task<LeaveRequestDto?> UpdateLeaveRequest(Guid id, UpdateLeaveRequestDto leaveRequestDto);
        Task DeleteLeaveRequest(Guid id);
    }
}