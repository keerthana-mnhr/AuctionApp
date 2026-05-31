using AuctionApp.Data.Interface;
using AuctionApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AuctionApp.Data.Repos
{
    public class AuctionRepository : IAuctionRepository
    {
        private readonly AppDbContext _context;

        public AuctionRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Auction?> GetAuctionByIdAsync(int id)
        {
            return await _context.Auctions
                .Include(a => a.User)
                .Include(a => a.Bids)
                    .ThenInclude(b => b.User)
                .FirstOrDefaultAsync(a => a.AuctionId == id);
        }

        public async Task<List<Auction>> GetOpenAuctionsAsync()
        {
            var now = DateTime.UtcNow;
            return await _context.Auctions
                .Include(a => a.User)
                .Include(a => a.Bids)
                .Where(a => a.AucEndDate > now)
                .OrderByDescending(a => a.AucStratDate)
                .ToListAsync();
        }

        public async Task<List<Auction>> SearchAuctionsByTitleAsync(string title)
        {
            var now = DateTime.UtcNow;
            return await _context.Auctions
                .Include(a => a.User)
                .Include(a => a.Bids)
                .Where(a => a.AucEndDate > now && a.Title.Contains(title))
                .OrderByDescending(a => a.AucStratDate)
                .ToListAsync();
        }

        public async Task<Auction> CreateAuctionAsync(Auction auction)
        {
            _context.Auctions.Add(auction);
            await _context.SaveChangesAsync();
            return await _context.Auctions
                .Include(a => a.User)
                .Include(a => a.Bids)
                .FirstAsync(a => a.AuctionId == auction.AuctionId);
        }

        public async Task<List<Auction>> GetAuctionsByUserIdAsync(int userId)
        {
            return await _context.Auctions
                .Include(a => a.User)
                .Include(a => a.Bids)
                    .ThenInclude(b => b.User)
                .Where(a => a.UserId == userId)
                .OrderByDescending(a => a.AucStratDate)
                .ToListAsync();
        }
    }
}
