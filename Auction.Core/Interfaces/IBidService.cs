using AuctionApp.Domain.DTO;

namespace AuctionApp.Core.Interfaces
{
    public interface IBidService
    {
        Task<List<BidDto>> GetBidsByAuctionIdAsync(int auctionId);
        Task<BidDto> CreateBidAsync(int auctionId, int userId, CreateBidDto createBidDto);
    }
}
