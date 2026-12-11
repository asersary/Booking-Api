using Booking_Api.Controllers;
using Booking_Api.Services;
using BookingApi.DTOs;
using Moq;
using Microsoft.AspNetCore.Mvc;

namespace BookingAPI.Tests
{
    public class BookingsControllerTests
    {
        [Fact]
        public async Task GetBookings_ReturnsOk()
        {
        
            var mockService = new Mock<IBookingServices>();

            var bookings = new List<BookingDto>
            {
                new BookingDto
                {
                    Id = 1,
                    CustomerName = "Test Customer",
                    Status = "pending"
                }
            };

            mockService
                .Setup(s => s.GetBookings())
                .ReturnsAsync(bookings);

            var controller = new BookingsController(mockService.Object);

        
            var result = await controller.GetBookings();

        
            var okResult = Assert.IsType<OkObjectResult>(result);

            Assert.Equal(200, okResult.StatusCode);

            var returnedBookings =
                Assert.IsAssignableFrom<IEnumerable<BookingDto>>(okResult.Value);

            Assert.Single(returnedBookings);
        }
    }
}