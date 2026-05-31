using System;
using System.Collections.Generic;
using System.Text;

namespace AuctionApp.Domain.Entities
{
    public class Auction
    {
        public int AuctionId { get; set; }

        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public decimal StartingPrice { get; set;  }

        public decimal? SoldPrice { get; set; }

        public DateTime AucStratDate { get; set; }

        public DateTime AucEndDate { get; set; }

        public int UserId { get; set; }
        public User User { get; set; } = null!;

        public ICollection<Bid> Bids { get; set; }  = new List<Bid>();


    }
}
