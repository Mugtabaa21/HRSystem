using hrr.Models;

namespace hrr.Repository.LeaveRequestRepo
{
    public interface ILeaveRequestRepo
    {
        Task<IEnumerable<LeaveRequest>> GetAllLeaveRequests();
        Task<LeaveRequest?> GetLeaveRequestById(Guid id);
        Task<LeaveRequest> CreateLeaveRequest(LeaveRequest leaveRequest);
        Task<LeaveRequest?> UpdateLeaveRequest(Guid id, LeaveRequest leaveRequest);
        Task DeleteLeaveRequest(Guid id);
    }
}