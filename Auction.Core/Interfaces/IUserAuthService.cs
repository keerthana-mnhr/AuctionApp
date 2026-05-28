using AuctionApp.Domain.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace AuctionApp.Core.Interfaces
{
    public interface IUserAuthService
    {

        Task<LoginResponseDto> LoginAsync(LoginRequestDto requestDto);
        Task<LoginResponseDto> RegisterAsync(RegisterRequestDto requestDto);
    }
}
