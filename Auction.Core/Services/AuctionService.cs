using AuctionApp.Core.Interfaces;
using AuctionApp.Data.Interface;
using AuctionApp.Domain.DTO;
using AuctionApp.Domain.Entities;

namespace AuctionApp.Core.Services
{
    public class AuctionService : IAuctionService
    {
        private readonly IAuctionRepository _auctionRepository;

        public AuctionService(IAuctionRepository auctionRepository)
        {
            _auctionRepository = auctionRepository;
        }

        public async Task<AuctionDto?> GetAuctionByIdAsync(int id)
        {
            var auction = await _auctionRepository.GetAuctionByIdAsync(id);
            return auction == null ? null : MapToDto(auction);
        }

        public async Task<List<AuctionDto>> GetOpenAuctionsAsync()
        {
            var auctions = await _auctionRepository.GetOpenAuctionsAsync();
            return auctions.Select(MapToDto).ToList();
        }

        public async Task<List<AuctionDto>> SearchAuctionsByTitleAsync(string title)
        {
            var auctions = await _auctionRepository.SearchAuctionsByTitleAsync(title);
            return auctions.Select(MapToDto).ToList();
        }

        public async Task<AuctionDto> CreateAuctionAsync(CreateAuctionDto createAuctionDto, int userId)
        {
            var auction = new Auction
            {
                Title = createAuctionDto.Title,
                Description = createAuctionDto.Description,
                StartingPrice = createAuctionDto.StartingPrice,
                AucStratDate = createAuctionDto.StartDate,
                AucEndDate = createAuctionDto.EndDate,
                UserId = userId,
                Bids = new List<Bid>()
            };

            var createdAuction = await _auctionRepository.CreateAuctionAsync(auction);
            return MapToDto(createdAuction);
        }

        public async Task<List<AuctionDto>> GetUserAuctionsAsync(int userId)
        {
            var auctions = await _auctionRepository.GetAuctionsByUserIdAsync(userId);
            return auctions.Select(MapToDto).ToList();
        }

        private static AuctionDto MapToDto(Auction auction)
        {
            var now = DateTime.UtcNow;
            var highestBid = auction.Bids.MaxBy(b => b.Amount)?.Amount;

            return new AuctionDto
            {
                AuctionId = auction.AuctionId,
                Title = auction.Title,
                Description = auction.Description,
                StartingPrice = auction.StartingPrice,
                SoldPrice = auction.SoldPrice,
                StartDate = auction.AucStratDate,
                EndDate = auction.AucEndDate,
                UserId = auction.UserId,
                UserName = auction?.User.UserName?? string.Empty,
                IsOpen = auction.AucEndDate > now,
                HighestBid = highestBid ?? auction.StartingPrice
            };
        }
    }
}
