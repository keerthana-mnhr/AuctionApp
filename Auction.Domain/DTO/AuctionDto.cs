namespace AuctionApp.Domain.DTO
{
    public class AuctionDto
    {
        public int AuctionId { get; set; }

        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public decimal StartingPrice { get; set; }

        public decimal? SoldPrice { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public int UserId { get; set; }

        public string UserName { get; set; } = string.Empty;

        public bool IsOpen { get; set; }

        public decimal? HighestBid { get; set; }
    }
}
