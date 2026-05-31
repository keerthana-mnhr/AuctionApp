using System;
using System.Collections.Generic;
using System.Text;

namespace AuctionApp.Domain.DTO
{
    public class CreateAuctionDto
    {
        public required string Title { get; set; }

        public string? Description { get; set; }

        public decimal StartingPrice { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }
    }
}
