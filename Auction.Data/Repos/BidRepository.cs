using AuctionApp.Data.Interface;
using AuctionApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AuctionApp.Data.Repos
{
    public class BidRepository : IBidRepository
    {
        private readonly AppDbContext _context;

        public BidRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Bid?> GetBidByIdAsync(int id)
        {
            return await _context.Bids
                .Include(b => b.User)
                .Include(b => b.Auction)
                .FirstOrDefaultAsync(b => b.BidId == id);
        }

        public async Task<List<Bid>> GetBidsByAuctionIdAsync(int auctionId)
        {
            return await _context.Bids
                .Include(b => b.User)
                .Where(b => b.AuctionId == auctionId)
                .OrderByDescending(b => b.BidDate)
                .ToListAsync();
        }

        public async Task<Bid?> GetHighestBidForAuctionAsync(int auctionId)
        {
            return await _context.Bids
                .Where(b => b.AuctionId == auctionId)
                .OrderByDescending(b => b.Amount)
                .FirstOrDefaultAsync();
        }

        public async Task<Bid> CreateBidAsync(Bid bid)
        {
            _context.Bids.Add(bid);
            await _context.SaveChangesAsync();
            return await _context.Bids
                .Include(b => b.User)
                .Include(b => b.Auction)
                .FirstAsync(b => b.BidId == bid.BidId);
        }
    }
}
