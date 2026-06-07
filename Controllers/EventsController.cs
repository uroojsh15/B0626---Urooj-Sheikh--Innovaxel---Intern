using EventRegistrationAPI.Data;
using EventRegistrationAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventRegistrationAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public EventsController(AppDbContext context)
        {
            _context = context;
        }
        [HttpPost]
        public async Task<IActionResult> CreateEvent(Event newEvent)
        {
            if (newEvent.TotalSeats <= 0)
                return BadRequest("Seats must be greater than 0.");

            if (newEvent.EventDate <= DateTime.Now)
                return BadRequest("Event date must be in the future.");

            var exists = await _context.Events
                .AnyAsync(e => e.Name == newEvent.Name);

            if (exists)
                return BadRequest("Event name must be unique.");

            _context.Events.Add(newEvent);
            await _context.SaveChangesAsync();

            return Ok(newEvent);
        }
        [HttpGet]
        public async Task<IActionResult> GetEvents(bool upcomingOnly = true)
        {
            var events = await _context.Events
                .Include(e => e.Registrations)
                .ToListAsync();

            var result = events.Select(e => new
            {
                e.Id,
                e.Name,
                e.EventDate,
                e.TotalSeats,

                TotalRegistrations = e.Registrations.Count(r => !r.IsCancelled),

                AvailableSeats = e.TotalSeats - e.Registrations.Count(r => !r.IsCancelled)
            });

            if (upcomingOnly)
            {
                result = result.Where(e => e.EventDate > DateTime.Now);
            }

            return Ok(result);
        }
    }
}

