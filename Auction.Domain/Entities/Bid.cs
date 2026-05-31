using System;
using System.Collections.Generic;
using System.Text;

namespace AuctionApp.Domain.Entities
{
    public class Bid
    {
        public int BidId { get; set; }
        public decimal Amount { get; set; }

        public DateTime BidDate { get; set; }

        public int UserId { get; set; }
        public User User { get; set; } = null!;

        public int AuctionId { get; set; }
        public Auction Auction { get; set; } = null!;
    }
}
