using AuctionApp.Domain.DTO;

namespace AuctionApp.Core.Interfaces
{
    public interface IAuctionService
    {
        Task<AuctionDto?> GetAuctionByIdAsync(int id);
        Task<List<AuctionDto>> GetOpenAuctionsAsync();
        Task<List<AuctionDto>> SearchAuctionsByTitleAsync(string title);
        Task<AuctionDto> CreateAuctionAsync(CreateAuctionDto createAuctionDto, int userId);
        Task<List<AuctionDto>> GetUserAuctionsAsync(int userId);
    }
}
