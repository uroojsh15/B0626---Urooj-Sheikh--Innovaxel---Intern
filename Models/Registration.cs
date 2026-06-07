namespace EventRegistrationAPI.Models
{
    public class Registration
    {
        public int Id { get; set; }

        public string UserName { get; set; }

        public int EventId { get; set; }

        public Event? Event { get; set; }

        public DateTime RegisteredAt { get; set; }

        public bool IsCancelled { get; set; }
    }
}