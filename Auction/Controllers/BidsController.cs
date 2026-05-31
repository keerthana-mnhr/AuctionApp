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
    public class BidsController : ControllerBase
    {
        private readonly IBidService _bidService;

        public BidsController(IBidService bidService)
        {
            _bidService = bidService;
        }

        [HttpGet("auction/{auctionId}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetBidsByAuction(int auctionId)
        {
            var bids = await _bidService.GetBidsByAuctionIdAsync(auctionId);
            return Ok(bids);
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetBidById(int id)
        {
            var bid = await _bidService.GetBidByIdAsync(id);
            if (bid == null)
            {
                return NotFound(new { message = "Bid not found" });
            }

            return Ok(bid);
        }

        [HttpPost("auction/{auctionId}")]
        public async Task<IActionResult> CreateBid(int auctionId, [FromBody] CreateBidDto createBidDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (createBidDto.Amount <= 0)
            {
                return BadRequest(new { message = "Bid amount must be greater than 0" });
            }

            var userIdClaim = User.FindFirst("uid")?.Value;
            if (!int.TryParse(userIdClaim, out var userId))
            {
                return Unauthorized(new { message = "Invalid user ID" });
            }

            try
            {
                var bid = await _bidService.CreateBidAsync(auctionId, userId, createBidDto);
                return CreatedAtAction(nameof(GetBidById), new { id = bid.BidId }, bid);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("auction/{auctionId}/can-bid")]
        public async Task<IActionResult> CanUserBid(int auctionId)
        {
            var userIdClaim = User.FindFirst("uid")?.Value;
            if (!int.TryParse(userIdClaim, out var userId))
            {
                return Unauthorized(new { message = "Invalid user ID" });
            }

            var canBid = await _bidService.CanUserBidAsync(auctionId, userId);
            return Ok(new { canBid });
        }

        [HttpGet("auction/{auctionId}/highest-bid")]
        [AllowAnonymous]
        public async Task<IActionResult> GetHighestBid(int auctionId)
        {
            var highestBid = await _bidService.GetHighestBidAmountAsync(auctionId);
            return Ok(new { highestBid });
        }
    }
}
