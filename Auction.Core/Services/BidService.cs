using AuctionApp.Core.Interfaces;
using AuctionApp.Data.Interface;
using AuctionApp.Domain.DTO;
using AuctionApp.Domain.Entities;

namespace AuctionApp.Core.Services
{
    public class BidService : IBidService
    {
        private readonly IBidRepository _bidRepository;
        private readonly IAuctionRepository _auctionRepository;

        public BidService(IBidRepository bidRepository, IAuctionRepository auctionRepository)
        {
            _bidRepository = bidRepository;
            _auctionRepository = auctionRepository;
        }

        public async Task<BidDto?> GetBidByIdAsync(int id)
        {
            var bid = await _bidRepository.GetBidByIdAsync(id);
            return bid == null ? null : MapToDto(bid);
        }

        public async Task<List<BidDto>> GetBidsByAuctionIdAsync(int auctionId)
        {
            var bids = await _bidRepository.GetBidsByAuctionIdAsync(auctionId);
            return bids.Select(MapToDto).ToList();
        }

        public async Task<BidDto> CreateBidAsync(int auctionId, int userId, CreateBidDto createBidDto)
        {
            var auction = await _auctionRepository.GetAuctionByIdAsync(auctionId);
            if (auction == null)
            {
                throw new InvalidOperationException("Auction not found");
            }

            if (auction.UserId == userId)
            {
                throw new InvalidOperationException("You cannot bid on your own auction");
            }

            var now = DateTime.UtcNow;
            if (auction.AucEndDate <= now)
            {
                throw new InvalidOperationException("This auction has ended");
            }

            var highestBid = await _bidRepository.GetHighestBidForAuctionAsync(auctionId);
            var minimumBidAmount = highestBid?.Amount ?? auction.StartingPrice;

            if (createBidDto.Amount <= minimumBidAmount)
            {
                throw new InvalidOperationException($"Bid amount must be higher than {minimumBidAmount}");
            }

            var bid = new Bid
            {
                Amount = createBidDto.Amount,
                BidDate = DateTime.UtcNow,
                UserId = userId,
                AuctionId = auctionId
            };

            var createdBid = await _bidRepository.CreateBidAsync(bid);
            return MapToDto(createdBid);
        }

        public async Task<bool> CanUserBidAsync(int auctionId, int userId)
        {
            var auction = await _auctionRepository.GetAuctionByIdAsync(auctionId);
            if (auction == null)
            {
                return false;
            }

            // User cannot bid if they created the auction
            if (auction.UserId == userId)
            {
                return false;
            }

            // User can only bid if auction is open
            var now = DateTime.UtcNow;
            return auction.AucEndDate > now;
        }

        public async Task<decimal?> GetHighestBidAmountAsync(int auctionId)
        {
            var highestBid = await _bidRepository.GetHighestBidForAuctionAsync(auctionId);
            return highestBid?.Amount;
        }

        private static BidDto MapToDto(Bid bid)
        {
            return new BidDto
            {
                BidId = bid.BidId,
                Amount = bid.Amount,
                BidDate = bid.BidDate,
                UserId = bid.UserId,
                UserName = bid.User.UserName,
                AuctionId = bid.AuctionId
            };
        }
    }
}
