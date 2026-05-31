using AuctionApp.Domain.Entities;

namespace AuctionApp.Data.Interface
{
    public interface IBidRepository
    {
        Task<Bid?> GetBidByIdAsync(int id);
        Task<List<Bid>> GetBidsByAuctionIdAsync(int auctionId);
        Task<Bid?> GetHighestBidForAuctionAsync(int auctionId);
        Task<Bid> CreateBidAsync(Bid bid);
    }
}
