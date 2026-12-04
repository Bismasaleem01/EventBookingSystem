namespace EventBookingSystem.Entities
{
    public class Seat : BaseEntity
    {
        public Guid TicketTypeId { get; set; }
        public TicketType TicketType { get; set; } = null!;
        public required string Row { get; set; }
        public required int Number { get; set; }
    }
}
