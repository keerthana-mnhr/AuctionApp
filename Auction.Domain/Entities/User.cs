using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace AuctionApp.Domain.Entities
{
    public class User
    {
        public int UserId { get; set; }

        public string UserName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;

        public ICollection<Auction> Auctions { get; set; } = new List<Auction>();

        public ICollection<Bid> Bids { get; set; } = new List<Bid>();
    }
}
