using EventBookingSystem.Entities.Enums;

namespace EventBookingSystem.Entities
{
    public class Event : BaseEntity
    {
        public required string Title { get; set; }
        public required string Description { get; set; }
        public required string Venue { get; set; }
        public required DateTime StartsAt { get; set; }
        public Guid CategoryId { get; set; }
        public Category Category { get; set; } = null!;
        public Guid OrganizerId { get; set; }
        public User Organizer { get; set; } = null!;
        public EventStatus Status { get; set; } = EventStatus.Active;

        public ICollection<TicketType> TicketTypes { get; set; } = [];
    }
}
