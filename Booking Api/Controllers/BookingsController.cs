using Microsoft.AspNetCore.Mvc;
using BookingApi.DTOs;
using Booking_Api.Services;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
namespace Booking_Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookingsController : ControllerBase
    {
        private readonly IBookingServices _bookingServices;
        public BookingsController(IBookingServices bookingServices)
        {
            _bookingServices = bookingServices;
        }
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetBookings()
        {
            var bookings = await _bookingServices.GetBookings();
            return Ok(bookings);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<BookingDto>> GetBookingById(int id)
        {
            var booking = await _bookingServices.GetBookingById(id);
            if (booking == null)
            {
                return NotFound(new { Message = $"Booking with ID {id} not found." });
            }
            return Ok(booking);
        }
        [HttpPost]
        public async Task<ActionResult<BookingDto>> CreateBooking(CreateBookingDto dto )
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (userId == null)
                {
                    return Unauthorized(new { Message = "User is not authenticated." });
                }
                var booking = await _bookingServices.CreateBooking(dto, userId);
                return CreatedAtAction(nameof(GetBookingById), new { id = booking.Id }, booking);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { Message = ex.Message });
            }
        }
        [HttpPut("{id}")]
        public async Task<ActionResult<BookingDto>> UpdateBooking(int id, UpdateBookingDto dto)
        {
            try
            {
                var booking = await _bookingServices.UpdateBooking(id, dto);
                return Ok(booking);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { Message = ex.Message });
            }
        }
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBooking(int id)
        { var deleted = await _bookingServices.DeleteBooking(id);
            if (!deleted)
            {
                return NotFound(new { Message = $"Booking with ID {id} not found." });
            }
            return NoContent();
        }
    }
}