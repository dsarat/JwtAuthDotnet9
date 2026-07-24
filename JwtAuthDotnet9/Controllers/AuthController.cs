using JwtAuthDotnet9.Entities;
using JwtAuthDotnet9.Entities.Models;
using JwtAuthDotnet9.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography.Xml;
using System.Text;

namespace JwtAuthDotnet9.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(IAuthService authService) : ControllerBase
    {
        [HttpPost("register")]
        public async Task<ActionResult<User>> Register([FromBody] UserDto request)
        {
            var user= await authService.RegisterAsync(request);
            if (user is null)
            {
                return BadRequest("User name Already exist");
            }
            return Ok(user);


        }
        [HttpPost("login")]
        public async Task<ActionResult<TokenResponseDto>> Login(UserDto request) 
        {
            var result= await authService.LoginAsync(request);
            if (result is null) 
            {
                return BadRequest("Invalid Username  and Password"); 
            }
            return Ok(result);
        }

        [HttpPost("refresh-token")]
        public async Task<ActionResult<TokenResponseDto>> RefreshToken(RefreshTokenRequestDto request)
        {
            var result = await authService.RefreshTokensAync(request);
            if (result is null ||result.AccessToken is null ||result.RefreshToken is null)
            {
                return Unauthorized("Invalid  RefreshToken");
            }
            return Ok(result);
        }
        [Authorize]
        [HttpGet]
        public IActionResult AuthenticatedOnlyEndpoint()
        {
            return Ok("You are authenticated!");
        }
        [Authorize(Roles ="Admin")]
        [HttpGet("admin-only")]
        public IActionResult AdmindOnlyEndpoint()
        {
            return Ok("You are admin!");
        }
    }
}
