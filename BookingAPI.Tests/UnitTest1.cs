using Booking_Api.Data;
using Booking_Api.Entities;
using Booking_Api.Identity;
using Booking_Api.Services;
using BookingApi.DTOs;
using Microsoft.EntityFrameworkCore;

namespace BookingAPI.Tests
{
    public class UnitTest1
    {
      
        private static ApplicationDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new ApplicationDbContext(options);
        }

       
        private static async Task<Customer> AddCustomerAsync(
            ApplicationDbContext context,
            string userId = "user-1",
            string name = "Test Customer")
        {
            var user = new ApplicationUser
            {
                Id = userId,
                UserName = userId,
                Email = $"{userId}@test.com"
            };

            context.Users.Add(user);

            var customer = new Customer
            {
                Name = name,
                UserId = userId,
                User = user
            };

            context.Customers.Add(customer);

            await context.SaveChangesAsync();

            return customer;
        }

        
        [Fact]
        public async Task GetBookings_ReturnsAllBookings()
        {
        
            using var context = CreateContext();

            var customer = await AddCustomerAsync(context);

            context.Bookings.Add(new Booking
            {
                CustomerId = customer.Id,
                Customer = customer,
                BookingDate = new DateTime(2026, 12, 10),
                StartTime = new TimeSpan(10, 0, 0),
                EndTime = new TimeSpan(11, 0, 0),
                Status = "pending"
            });

            await context.SaveChangesAsync();

            var service = new BookingServices(context);

            
            var result = await service.GetBookings();

            
            Assert.Single(result);
            Assert.Equal("Test Customer", result.First().CustomerName);
        }

        
        [Fact]
        public async Task GetBookingById_ReturnsBooking_WhenBookingExists()
        {
           
            using var context = CreateContext();
            var customer = await AddCustomerAsync(context);

            var booking = new Booking
            {
                CustomerId = customer.Id,
                Customer = customer,
                BookingDate = new DateTime(2026, 12, 10),
                StartTime = new TimeSpan(10, 0, 0),
                EndTime = new TimeSpan(11, 0, 0),
                Status = "pending"
            };

            context.Bookings.Add(booking);
            await context.SaveChangesAsync();

            var service = new BookingServices(context);
            var result = await service.GetBookingById(booking.Id);

            
            Assert.NotNull(result);
            Assert.Equal(booking.Id, result.Id);
            Assert.Equal("Test Customer", result.CustomerName);
        }

        
        [Fact]
        public async Task GetBookingById_ReturnsNull_WhenBookingDoesNotExist()
        {
            
            using var context = CreateContext();
            var service = new BookingServices(context);
            var result = await service.GetBookingById(100);

            Assert.Null(result);
        }


        [Fact]
        public async Task CreateBooking_CreatesBooking_WhenDataIsValid()
        {
            
            using var context = CreateContext();

            var customer = await AddCustomerAsync(context);

            var service = new BookingServices(context);

            var dto = new CreateBookingDto
            {
                BookingDate = new DateTime(2026, 12, 10),
                StartTime = new TimeSpan(10, 0, 0),
                EndTime = new TimeSpan(11, 0, 0)
            };

        
            var result = await service.CreateBooking(dto, customer.UserId);

            
            Assert.Equal("Test Customer", result.CustomerName);
            Assert.Equal("pending", result.Status);

            var savedBooking = await context.Bookings.SingleAsync();

            Assert.Equal(result.Id, savedBooking.Id);
        }

        [Fact]
        public async Task CreateBooking_ThrowsException_WhenCustomerDoesNotExist()
        {
            using var context = CreateContext();

            var service = new BookingServices(context);

            var dto = new CreateBookingDto
            {
                BookingDate = new DateTime(2026, 12, 10),
                StartTime = new TimeSpan(10, 0, 0),
                EndTime = new TimeSpan(11, 0, 0)
            };

            await Assert.ThrowsAsync<KeyNotFoundException>(
                () => service.CreateBooking(dto, "unknown-user")
            );
        }

    
        [Fact]
        public async Task CreateBooking_ThrowsException_WhenTimeSlotIsBooked()
        {
            
            using var context = CreateContext();

            var customer = await AddCustomerAsync(context);

            context.Bookings.Add(new Booking
            {
                CustomerId = customer.Id,
                Customer = customer,
                BookingDate = new DateTime(2026, 12, 10),
                StartTime = new TimeSpan(10, 0, 0),
                EndTime = new TimeSpan(11, 0, 0)
            });

            await context.SaveChangesAsync();

            var service = new BookingServices(context);

            var dto = new CreateBookingDto
            {
                BookingDate = new DateTime(2026, 12, 10),
                StartTime = new TimeSpan(10, 30, 0),
                EndTime = new TimeSpan(11, 30, 0)
            };

        
            await Assert.ThrowsAsync<InvalidOperationException>(
                () => service.CreateBooking(dto, customer.UserId)
            );
        }

    
        [Fact]
        public async Task UpdateBooking_UpdatesBooking_WhenDataIsValid()
        {
            using var context = CreateContext();

            var customer = await AddCustomerAsync(context);

            var booking = new Booking
            {
                CustomerId = customer.Id,
                Customer = customer,
                BookingDate = new DateTime(2026, 12, 10),
                StartTime = new TimeSpan(10, 0, 0),
                EndTime = new TimeSpan(11, 0, 0)
            };

            context.Bookings.Add(booking);
            await context.SaveChangesAsync();

            var service = new BookingServices(context);

            var dto = new UpdateBookingDto
            {
                CustomerId = customer.Id,
                BookingDate = new DateTime(2026, 12, 10),
                StartTime = new TimeSpan(12, 0, 0),
                EndTime = new TimeSpan(13, 0, 0)
            };

        
            var result = await service.UpdateBooking(booking.Id, dto);

            Assert.Equal(new TimeSpan(12, 0, 0), result.StartTime);
            Assert.Equal(new TimeSpan(13, 0, 0), result.EndTime);

            var updatedBooking = await context.Bookings.FindAsync(booking.Id);

            Assert.Equal(new TimeSpan(12, 0, 0), updatedBooking!.StartTime);
        }

        [Fact]
        public async Task UpdateBooking_ThrowsException_WhenBookingDoesNotExist()
        {
            using var context = CreateContext();

            var service = new BookingServices(context);

            var dto = new UpdateBookingDto
            {
                CustomerId = 1,
                BookingDate = new DateTime(2026, 12, 10),
                StartTime = new TimeSpan(12, 0, 0),
                EndTime = new TimeSpan(13, 0, 0)
            };

            await Assert.ThrowsAsync<KeyNotFoundException>(
                () => service.UpdateBooking(100, dto)
            );
        }

      
        [Fact]
        public async Task DeleteBooking_ReturnsTrue_WhenBookingExists()
        {
          
            using var context = CreateContext();

            var customer = await AddCustomerAsync(context);

            var booking = new Booking
            {
                CustomerId = customer.Id,
                Customer = customer,
                BookingDate = new DateTime(2026, 12, 10),
                StartTime = new TimeSpan(10, 0, 0),
                EndTime = new TimeSpan(11, 0, 0)
            };

            context.Bookings.Add(booking);
            await context.SaveChangesAsync();

            var service = new BookingServices(context);
            var result = await service.DeleteBooking(booking.Id);
            Assert.True(result);

            var deletedBooking = await context.Bookings.FindAsync(booking.Id);

            Assert.Null(deletedBooking);
        }

        [Fact]
        public async Task DeleteBooking_ReturnsFalse_WhenBookingDoesNotExist()
        {
           
            using var context = CreateContext();
            var service = new BookingServices(context);
            var result = await service.DeleteBooking(100);

            Assert.False(result);
        }
    }
}