using hrr.Dtos;
using hrr.Service.AttendanceService;
using Microsoft.AspNetCore.Mvc;

namespace hrr.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AttendanceController : ControllerBase
    {
        private readonly IAttendanceService _attendanceService;

        public AttendanceController(IAttendanceService attendanceService)
        {
            _attendanceService = attendanceService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AttendanceDto>>> GetAll()
        {
            var attendances = await _attendanceService.GetAllAttendances();
            return Ok(attendances);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AttendanceDto>> GetById(Guid id)
        {
            var attendance = await _attendanceService.GetAttendanceById(id);
            if (attendance == null) return NotFound();
            return Ok(attendance);
        }

        [HttpPost]
        public async Task<ActionResult<AttendanceDto>> Create(CreateAttendanceDto attendanceDto)
        {
            var created = await _attendanceService.CreateAttendance(attendanceDto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<AttendanceDto>> Update(Guid id, UpdateAttendanceDto attendanceDto)
        {
            var updated = await _attendanceService.UpdateAttendance(id, attendanceDto);
            if (updated == null) return NotFound();
            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _attendanceService.DeleteAttendance(id);
            return NoContent();
        }
    }
}