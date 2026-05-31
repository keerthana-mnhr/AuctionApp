namespace AuctionApp.Domain.DTO
{
    public class BidDto
    {
        public int BidId { get; set; }

        public decimal Amount { get; set; }

        public DateTime BidDate { get; set; }

        public int UserId { get; set; }

        public string UserName { get; set; } = string.Empty;

        public int AuctionId { get; set; }
    }
}
