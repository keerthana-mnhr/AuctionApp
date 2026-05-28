using AuctionApp.Core.Interfaces;
using AuctionApp.Data;
using AuctionApp.Domain.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AuctionApp.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {

        private readonly IUserAuthService _userAuthService;
        private readonly AppDbContext _context;

        public UsersController(IUserAuthService userAuthService, AppDbContext context)
        {
            _userAuthService = userAuthService;
            _context = context;
        }

        [HttpPost("login")]
        [AllowAnonymous]

        public async Task<IActionResult> Login([FromBody] LoginRequestDto requestDto)
        {

            var result = await _userAuthService.LoginAsync(requestDto);

            if (!result.IsSuccess)
            {
                return Unauthorized(result);
            }

            return Ok(result);
        }

        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDto requestDto)
        {
            var result = await _userAuthService.RegisterAsync(requestDto);

            if (!result.IsSuccess)
            {
                return BadRequest(new { message = "Registration failed. User may already exist." });
            }

            return Ok(result);
        }

        
    }
}
