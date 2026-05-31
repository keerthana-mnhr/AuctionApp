using AuctionApp.Core.Interfaces;
using AuctionApp.Domain.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AuctionApp.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AuctionsController : ControllerBase
    {
        private readonly IAuctionService _auctionService;

        public AuctionsController(IAuctionService auctionService)
        {
            _auctionService = auctionService;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetOpenAuctions()
        {
            var auctions = await _auctionService.GetOpenAuctionsAsync();
            return Ok(auctions);
        }

        [HttpGet("search")]
        [AllowAnonymous]
        public async Task<IActionResult> SearchAuctions([FromQuery] string title)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                return BadRequest(new { message = "Title cannot be empty" });
            }

            var auctions = await _auctionService.SearchAuctionsByTitleAsync(title);
            return Ok(auctions);
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetAuctionById(int id)
        {
            var auction = await _auctionService.GetAuctionByIdAsync(id);
            if (auction == null)
            {
                return NotFound(new { message = "Auction not found" });
            }

            return Ok(auction);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAuction([FromBody] CreateAuctionDto createAuctionDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (createAuctionDto.EndDate <= createAuctionDto.StartDate)
            {
                return BadRequest(new { message = "End date must be after start date" });
            }

            var userIdClaim = User.FindFirst("uid")?.Value;
            if (!int.TryParse(userIdClaim, out var userId))
            {
                return Unauthorized(new { message = "Invalid user ID" });
            }

            var auction = await _auctionService.CreateAuctionAsync(createAuctionDto, userId);
            return CreatedAtAction(nameof(GetAuctionById), new { id = auction.AuctionId }, auction);
        }

        [HttpGet("user/my-auctions")]
        public async Task<IActionResult> GetMyAuctions()
        {
            var userIdClaim = User.FindFirst("uid")?.Value;
            if (!int.TryParse(userIdClaim, out var userId))
            {
                return Unauthorized(new { message = "Invalid user ID" });
            }

            var auctions = await _auctionService.GetUserAuctionsAsync(userId);
            return Ok(auctions);
        }
    }
}
