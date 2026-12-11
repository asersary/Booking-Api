using BookingApi.DTOs;
namespace Booking_Api.Services
{
    public interface IBookingServices 
    {
       public Task<IEnumerable<BookingDto>> GetBookings();
        public Task<BookingDto?> GetBookingById(int id);
        public Task<BookingDto> CreateBooking(CreateBookingDto booking, string userId);
        public Task<BookingDto> UpdateBooking(int id, UpdateBookingDto booking);
        public Task<bool> DeleteBooking(int id);
    }
}