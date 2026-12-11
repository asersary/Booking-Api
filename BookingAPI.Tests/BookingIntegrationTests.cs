using System.Net;

namespace BookingAPI.Tests
{
    public class BookingsIntegrationTests
    {
        [Fact]
        public async Task GetBookingById_WhenNotFound_ReturnsNotFound()
        {
        
            using var factory = new CustomWebApplicationFactory();
            using var client = factory.CreateClient();
            var response = await client.GetAsync("/api/Bookings/999");
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }
    }
}