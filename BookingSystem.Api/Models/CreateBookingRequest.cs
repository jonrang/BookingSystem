namespace BookingSystem.Api.Models
{
    public class CreateBookingRequest
    {
        public string RoomId { get; set; }
        public DateTime Start { get; set; }
        public DateTime End { get; set; }

    }
}
