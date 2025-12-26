namespace BookingSystem.Core.Models
{
    public class Booking
    {
        public int Id { get; set; }
        public string RoomId { get; set; }
        public DateTime Start { get; set; }
        public DateTime End { get; set; }

    }
}
