using EventRegistrationAPI.Data;
using EventRegistrationAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventRegistrationAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegistrationsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public RegistrationsController(AppDbContext context)
        {
            _context = context;
        }
        [HttpPost]
        public async Task<IActionResult> Register(string userName, int eventId)
        {
            var evnt = await _context.Events
                .Include(e => e.Registrations)
                .FirstOrDefaultAsync(e => e.Id == eventId);

            if (evnt == null)
                return NotFound("Event not found.");

            var activeRegistrations = evnt.Registrations
                .Count(r => !r.IsCancelled);

            if (activeRegistrations >= evnt.TotalSeats)
                return BadRequest("Event is full.");

            var alreadyRegistered = await _context.Registrations
                .AnyAsync(r => r.EventId == eventId
                            && r.UserName == userName
                            && !r.IsCancelled);

            if (alreadyRegistered)
                return BadRequest("User already registered for this event.");

            var registration = new Registration
            {
                UserName = userName,
                EventId = eventId,
                RegisteredAt = DateTime.Now,
                IsCancelled = false
            };

            _context.Registrations.Add(registration);
            await _context.SaveChangesAsync();

            return Ok(registration);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> CancelRegistration(int id)
        {
            var reg = await _context.Registrations.FindAsync(id);

            if (reg == null)
                return NotFound("Registration not found.");

            if (reg.IsCancelled)
                return BadRequest("Already cancelled.");

            reg.IsCancelled = true;

            await _context.SaveChangesAsync();

            return Ok("Registration cancelled successfully.");
        }
    }
}
