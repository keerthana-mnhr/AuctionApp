using System;
using System.Collections.Generic;
using System.Text;

namespace AuctionApp.Domain.DTO
{
    public class LoginResponseDto
    {
        public int UserId { get; set; }

        public string UserName { get; set; } = string.Empty;

        public string Token { get; set; } = string.Empty;

        public bool IsSuccess { get; set; }

        public string Email { get; set; } = string.Empty;
    }
}
