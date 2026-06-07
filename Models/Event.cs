using System.ComponentModel.DataAnnotations;

namespace EventRegistrationAPI.Models
{
    public class Event
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        public int TotalSeats { get; set; }

        public DateTime EventDate { get; set; }

        public ICollection<Registration>? Registrations { get; set; }
    }
}