using AuctionApp.Domain.Entities;

namespace AuctionApp.Data.Interface
{
    public interface IAuctionRepository
    {
        Task<Auction?> GetAuctionByIdAsync(int id);
        Task<List<Auction>> GetOpenAuctionsAsync();
        Task<List<Auction>> SearchAuctionsByTitleAsync(string title);
        Task<Auction> CreateAuctionAsync(Auction auction);
        Task<List<Auction>> GetAuctionsByUserIdAsync(int userId);
    }
}
