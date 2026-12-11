using Booking_Api.Identity;
namespace Booking_Api.Entities
{  public class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
        public string  UserId { get; set; } = string.Empty;
        public ApplicationUser User { get; set; } = null!;
    }
} 