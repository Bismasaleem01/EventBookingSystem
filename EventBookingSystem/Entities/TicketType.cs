using Microsoft.EntityFrameworkCore;

namespace EventBookingSystem.Entities
{
    public class TicketType : BaseEntity
    {
        public Guid EventId { get; set; }
        public Event Event { get; set; } = null!;
        public required string Name { get; set; }

        [Precision(10, 2)]
        public required decimal Price { get; set; }
        public ICollection<Seat> Seats { get; set; } = [];
    }


}
