using BookingApi.DTOs;
namespace Booking_Api.Services
{
    public interface IBookingServices 
    {
        Task<List<BookingDto>> GetBookings();
        Task<BookingDto?> GetBookingById(int id);
        Task<BookingDto> CreateBooking(CreateBookingDto booking);
        Task<BookingDto> UpdateBooking(int id, UpdateBookingDto booking);
        Task<bool> DeleteBooking(int id);

    }
}