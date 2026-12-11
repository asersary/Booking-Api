namespace Booking_Api.Entities
{
    public class Booking
    {
        public int Id { get; set; }
        public DateTime BookingDate { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public string Status { get; set; } = "pending";
        public int CustomerId { get; set; }
        public Customer Customer { get; set; } = null!;
    }
    
}  