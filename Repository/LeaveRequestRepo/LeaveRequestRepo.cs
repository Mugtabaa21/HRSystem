using hrr.Data;
using hrr.Models;
using Microsoft.EntityFrameworkCore;

namespace hrr.Repository.LeaveRequestRepo
{
    public class LeaveRequestRepo : ILeaveRequestRepo
    {
        private readonly AppDbContext _context;
        public LeaveRequestRepo(AppDbContext context) { _context = context; }

        public async Task<IEnumerable<LeaveRequest>> GetAllLeaveRequests() =>
            await _context.LeaveRequests.ToListAsync();

        public async Task<LeaveRequest?> GetLeaveRequestById(Guid id) =>
            await _context.LeaveRequests.FindAsync(id);

        public async Task<LeaveRequest> CreateLeaveRequest(LeaveRequest leaveRequest)
        {
            await _context.LeaveRequests.AddAsync(leaveRequest);
            await _context.SaveChangesAsync();
            return leaveRequest;
        }

        public async Task<LeaveRequest?> UpdateLeaveRequest(Guid id, LeaveRequest leaveRequest)
        {
            await _context.SaveChangesAsync();
            return leaveRequest;
        }

        public async Task DeleteLeaveRequest(Guid id)
        {
            var leaveRequest = await _context.LeaveRequests.FindAsync(id);
            if (leaveRequest != null)
            {
                _context.LeaveRequests.Remove(leaveRequest);
                await _context.SaveChangesAsync();
            }
        }
    }
}