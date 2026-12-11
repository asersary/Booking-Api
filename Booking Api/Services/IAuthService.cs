using BookingApi.DTOs;
namespace Booking_Api.Services
{
    public interface IAuthService
    {
        Task<AuthResponseDto> Register(RegisterDto Dto);
        Task<AuthResponseDto> Login(LoginDto Dto);

    }
}