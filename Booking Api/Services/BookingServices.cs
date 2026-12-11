using Booking_Api.Data;
using BookingApi.DTOs;
using Booking_Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace Booking_Api.Services
{
    public class BookingServices : IBookingServices
    {
        private readonly ApplicationDbContext _context;

        public BookingServices(ApplicationDbContext context)
        {
            _context = context;
        } 

        public async Task<IEnumerable<BookingDto>> GetBookings()
        {
            var bookings = await _context.Bookings 
                .Select(b => new BookingDto
                {
                    Id = b.Id,
                    CustomerName = b.Customer.Name,
                    BookingDate = b.BookingDate,
                    StartTime = b.StartTime,
                    EndTime = b.EndTime,
                    Status = b.Status
                })
                .ToListAsync();

            return bookings;
        }

        public async Task<BookingDto?> GetBookingById(int id)
        {
            var booking = await _context.Bookings
                .Where(b => b.Id == id)
                .Select(b => new BookingDto
                {
                    Id = b.Id,
                    CustomerName = b.Customer.Name,
                    BookingDate = b.BookingDate,
                    StartTime = b.StartTime,
                    EndTime = b.EndTime,
                    Status = b.Status
                })
                .FirstOrDefaultAsync();

            return booking;
        }

        public async Task<BookingDto> CreateBooking(CreateBookingDto dto , string userId)
        {   var customer = await _context.Customers.FirstOrDefaultAsync(c => c.UserId == userId);
            if (customer == null) 
            {
                throw new KeyNotFoundException(
                    $"Customer with ID {userId} does not exist."
                );
            }
            var hasConflict = await _context.Bookings.AnyAsync(b =>
                b.BookingDate == dto.BookingDate!.Value &&
                b.StartTime < dto.EndTime!.Value &&
                b.EndTime > dto.StartTime!.Value
            );

            if (hasConflict)
            {
                throw new InvalidOperationException(
                    "This time slot is already booked."
                );
            }

            var booking = new Booking
            {   CustomerId = customer.Id,
                BookingDate = dto.BookingDate ?? DateTime.Now,
                StartTime = dto.StartTime ?? TimeSpan.Zero,
                EndTime = dto.EndTime ?? TimeSpan.Zero,
                Status = "pending"
            };

            _context.Bookings.Add(booking);

            await _context.SaveChangesAsync();

            var response = new BookingDto
            {
                Id = booking.Id,
                CustomerName = customer.Name, 
                BookingDate = booking.BookingDate,
                StartTime = booking.StartTime,
                EndTime = booking.EndTime,
                Status = booking.Status
            };

            return response;
        }
        public async Task<BookingDto> UpdateBooking(int id, UpdateBookingDto dto)
{
    var booking = await _context.Bookings
        .FirstOrDefaultAsync(b => b.Id == id);

    if (booking == null)
    {
        throw new KeyNotFoundException(
            $"Booking with ID {id} not found."
        );
    }

    var customer = await _context.Customers
        .FirstOrDefaultAsync(c => c.Id == dto.CustomerId);

    if (customer == null)
    {
        throw new KeyNotFoundException(
            $"Customer with ID {dto.CustomerId} does not exist."
        );
    }

    var hasConflict = await _context.Bookings.AnyAsync(b =>
        b.Id != id &&
        b.BookingDate == dto.BookingDate!.Value &&
        b.StartTime < dto.EndTime!.Value &&
        b.EndTime > dto.StartTime!.Value
    );

    if (hasConflict)
    {
        throw new InvalidOperationException(
            "This time slot is already booked."
        );
    }

    booking.CustomerId = dto.CustomerId;
    booking.BookingDate = dto.BookingDate!.Value;
    booking.StartTime = dto.StartTime!.Value;
    booking.EndTime = dto.EndTime!.Value;

    await _context.SaveChangesAsync();

    return new BookingDto
    {
        Id = booking.Id,
        CustomerName = customer.Name,
        BookingDate = booking.BookingDate,
        StartTime = booking.StartTime,
        EndTime = booking.EndTime,
        Status = booking.Status
    };
}
        public async Task<bool> DeleteBooking(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking == null)
            {
                return false;
            }

            _context.Bookings.Remove(booking);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}