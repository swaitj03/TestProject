using Microsoft.AspNetCore.Mvc;
using TestProject.Models;

namespace TestProject.Controllers
{
    [ApiController]
    [Route("api/calendar")]
    public class CalendarApiController : ControllerBase
    {
        private static readonly List<CalendarEvent> _events = new List<CalendarEvent>
        {
            new CalendarEvent { Id = 1, Date = DateTime.Today, Description = "Sample event", Intensity = 5 }
        };
        private static int _nextId = 2;

        [HttpGet("events")]
        public ActionResult<IEnumerable<CalendarEvent>> GetEvents([FromQuery] int? year, [FromQuery] int? month)
        {
            var q = _events.AsEnumerable();
            if (year.HasValue && month.HasValue)
            {
                q = q.Where(e => e.Date.Year == year.Value && e.Date.Month == month.Value);
            }
            return Ok(q.OrderBy(e => e.Date));
        }

        [HttpPost("events")]
        public ActionResult<CalendarEvent> Create([FromBody] CalendarEvent dto)
        {
            if (dto == null) return BadRequest();
            dto.Id = _nextId++;
            _events.Add(dto);
            return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
        }

        [HttpGet("events/{id}")]
        public ActionResult<CalendarEvent> GetById(int id)
        {
            var ev = _events.FirstOrDefault(e => e.Id == id);
            if (ev == null) return NotFound();
            return Ok(ev);
        }

        [HttpPut("events/{id}")]
        public ActionResult Update(int id, [FromBody] CalendarEvent dto)
        {
            var ev = _events.FirstOrDefault(e => e.Id == id);
            if (ev == null) return NotFound();
            ev.Date = dto.Date;
            ev.Description = dto.Description;
            ev.Intensity = dto.Intensity;
            return NoContent();
        }

        [HttpDelete("events/{id}")]
        public ActionResult Delete(int id)
        {
            var ev = _events.FirstOrDefault(e => e.Id == id);
            if (ev == null) return NotFound();
            _events.Remove(ev);
            return NoContent();
        }
    }
}
