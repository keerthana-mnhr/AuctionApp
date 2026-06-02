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
                return CreatedAtAction(nameof(CreateBid), new { id = bid.BidId }, bid);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

       
    }
}
