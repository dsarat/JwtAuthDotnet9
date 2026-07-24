using JwtAuthDotnet9.Entities;
using JwtAuthDotnet9.Entities.Models;

namespace JwtAuthDotnet9.Services
{
    public interface IAuthService
    {
        Task<User?> RegisterAsync(UserDto request);
        Task<TokenResponseDto?> LoginAsync(UserDto request);
        Task<TokenResponseDto?> RefreshTokensAync(RefreshTokenRequestDto request);
    }
}
