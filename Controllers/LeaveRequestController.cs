using hrr.Dtos;
using hrr.Service.LeaveRequestService;
using Microsoft.AspNetCore.Mvc;

namespace hrr.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LeaveRequestController : ControllerBase
    {
        private readonly ILeaveRequestService _leaveRequestService;

        public LeaveRequestController(ILeaveRequestService leaveRequestService)
        {
            _leaveRequestService = leaveRequestService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<LeaveRequestDto>>> GetAll()
        {
            var requests = await _leaveRequestService.GetAllLeaveRequests();
            return Ok(requests);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<LeaveRequestDto>> GetById(Guid id)
        {
            var request = await _leaveRequestService.GetLeaveRequestById(id);
            if (request == null) return NotFound();
            return Ok(request);
        }

        [HttpPost]
        public async Task<ActionResult<LeaveRequestDto>> Create(CreateLeaveRequestDto leaveRequestDto)
        {
            var created = await _leaveRequestService.CreateLeaveRequest(leaveRequestDto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<LeaveRequestDto>> Update(Guid id, UpdateLeaveRequestDto leaveRequestDto)
        {
            var updated = await _leaveRequestService.UpdateLeaveRequest(id, leaveRequestDto);
            if (updated == null) return NotFound();
            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _leaveRequestService.DeleteLeaveRequest(id);
            return NoContent();
        }
    }
}