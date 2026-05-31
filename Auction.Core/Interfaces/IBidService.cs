using AuctionApp.Domain.DTO;

namespace AuctionApp.Core.Interfaces
{
    public interface IBidService
    {
        Task<BidDto?> GetBidByIdAsync(int id);
        Task<List<BidDto>> GetBidsByAuctionIdAsync(int auctionId);
        Task<BidDto> CreateBidAsync(int auctionId, int userId, CreateBidDto createBidDto);
        Task<bool> CanUserBidAsync(int auctionId, int userId);
        Task<decimal?> GetHighestBidAmountAsync(int auctionId);
    }
}
