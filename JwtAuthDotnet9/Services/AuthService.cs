using JwtAuthDotnet9.Data;
using JwtAuthDotnet9.Entities;
using JwtAuthDotnet9.Entities.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace JwtAuthDotnet9.Services
{
    public class AuthService(UserDbContext context, IConfiguration configuration) : IAuthService
    {
       public async  Task<TokenResponseDto?> LoginAsync(UserDto request)
        {
            var user = await context.Users.FirstOrDefaultAsync(u => u.UserName == request.UserName);
            if (user is null)
            {
                return null;
            }
            if (new PasswordHasher<User>().VerifyHashedPassword(user, user.PasswordHash, request.Password) == PasswordVerificationResult.Failed)
            {
                return null;
            }
            //TokenResponseDto resonse = await CreateTokenResponse(user);
            return await CreateTokenResponse(user);
        }

        private async Task<TokenResponseDto> CreateTokenResponse(User user)
        {
            return new TokenResponseDto
            {
                AccessToken = CreateToken(user),
                RefreshToken = await GenerateAndSaveRefreshTokenAsync(user)
            };
        }

        public async  Task<User?> RegisterAsync(UserDto request)
        {
            if (await context.Users.AnyAsync(u=>u.UserName==request.UserName))
            {
                return null;
            }
            var user=new User();
            var hashedPassword = new PasswordHasher<User>().HashPassword(user, request.Password);
            user.UserName = request.UserName;
            user.PasswordHash = hashedPassword;
            context.Users.Add(user);
           await context.SaveChangesAsync();
            return user;
        }


        public async Task<TokenResponseDto?> RefreshTokensAync(RefreshTokenRequestDto request)
        {
            var user = await ValidateRefreshTokenAsync(request.UserId, request.RefreshToken);
            if (user is null)
                return null;

            return await CreateTokenResponse(user);
        }
        private async Task<User?> ValidateRefreshTokenAsync(Guid userId,string refreshToken)
        {
            var user = await context.Users.FindAsync(userId);
            if (user is null || user.RefreshToken != refreshToken
                ||user.RefreshTokenExpiryTime<=DateTime.UtcNow)
            {
                return null;
            }
            return user;
        }

        private  string GenerateRefreshToken()
        {
            var randomNumber = new byte[32];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);


        }
        private async Task<string> GenerateAndSaveRefreshTokenAsync (User user)
        {
            var refreshToken = GenerateRefreshToken();
            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
            await context.SaveChangesAsync();
            return refreshToken;
        }

        private string CreateToken(User user)
        {
            // This method generates a JWT (JSON Web Token) for the given user.
            // It creates a list of claims, which are pieces of information about the user, such as their username, ID, and role.
            var claims = new List<Claim>
            {
              new  Claim(ClaimTypes.Name, user.UserName), // Adds the user's username as a claim.
              new  Claim(ClaimTypes.NameIdentifier, user.ID.ToString()), // Adds the user's unique ID as a claim.
              new Claim(ClaimTypes.Role,user.Role) // Adds the user's role as a claim.
            };

            // Retrieves the secret key for signing the token from the configuration file.
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(configuration.GetValue<string>("Appsettings:Token")!));

            // Creates signing credentials using the secret key and the HMAC SHA512 algorithm.
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512);

            // Constructs the JWT token descriptor, which includes the issuer, audience, claims, expiration time, and signing credentials.
            var tokendesciptor = new JwtSecurityToken(
                issuer: configuration.GetValue<string>("Appsettings:Issuer"), // The token issuer (e.g., your application).
                audience: configuration.GetValue<string>("Appsettings:Audience"), // The token audience (e.g., your application clients).
                claims: claims, // The claims associated with the token.
                expires: DateTime.UtcNow.AddDays(1), // Sets the token expiration time to 1 day from now.
                signingCredentials: creds); // Includes the signing credentials for token security.

            // Serializes the token descriptor into a JWT string and returns it.
            return new JwtSecurityTokenHandler().WriteToken(tokendesciptor);
        }

       
    }
}
