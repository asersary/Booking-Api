using Microsoft.AspNetCore.Identity;
using Booking_Api.Identity;
using BookingApi.DTOs;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
namespace Booking_Api.Services
{
    public class AuthService : IAuthService
    {  private readonly UserManager<ApplicationUser> _userManager;
        private readonly IConfiguration _configuration;
        private async Task<(string Token, DateTime Expiration)> GenerateJwtToken(ApplicationUser user)
        { var jwtsettings = _configuration.GetSection("Jwt");
          var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtsettings["Key"]!));
          var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
          var expiration = DateTime.UtcNow.AddHours(1);
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Name, user.UserName??""),
                new Claim(ClaimTypes.Email, user.Email??"")
            };
            var roles = await _userManager.GetRolesAsync(user);
            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var token = new JwtSecurityToken(
                issuer: jwtsettings["Issuer"],
                audience: jwtsettings["Audience"],
                claims: claims,
                expires: expiration,
                signingCredentials: credentials
            );
            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);
            return (tokenString, expiration);
        }
        public AuthService(UserManager<ApplicationUser> userManager , IConfiguration configuration)
        {
            _userManager = userManager;
            _configuration = configuration;
        }
        public async Task<AuthResponseDto> Register(RegisterDto Dto)
        {
            var user = new ApplicationUser
            {
                UserName = Dto.UserName,
                Email = Dto.Email
            };

            var result = await _userManager.CreateAsync(user, Dto.Password);

            if (!result.Succeeded)
            {  var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new Exception($"User registration failed: {errors}");
            }

            var TokenResult = await GenerateJwtToken(user);
            return new AuthResponseDto { Token = TokenResult.Token, Expiration = TokenResult.Expiration };
        }

        public async Task<AuthResponseDto> Login(LoginDto Dto)
        {
            var user = await _userManager.FindByEmailAsync(Dto.Email);

            if (user == null || !await _userManager.CheckPasswordAsync(user, Dto.Password))
            {
                throw new Exception("Invalid email or password");
            }

            var TokenResult = await GenerateJwtToken(user);
            return new AuthResponseDto { Token = TokenResult.Token, Expiration = TokenResult.Expiration };
        }
    }
}