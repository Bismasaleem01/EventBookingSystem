using EventBookingSystem.Entities.Enums;
using Microsoft.EntityFrameworkCore;

namespace EventBookingSystem.Entities
{
    public class Booking : BaseEntity
    {
        public Guid UserId { get; set; }
        public User User { get; set; } = null!;
        public Guid EventId { get; set; }
        public Event Event { get; set; } = null!;

        [Precision(10, 2)]
        public required decimal TotalPrice { get; set; }
        public BookingStatus Status { get; set; } = BookingStatus.Confirmed;
        public ICollection<BookingSeat> BookingSeats { get; set; } = [];
    }
}
