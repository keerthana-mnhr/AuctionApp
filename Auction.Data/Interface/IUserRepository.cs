using AuctionApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace AuctionApp.Data.Interface
{
    public interface IUserRepository
    {
        Task<User?> GetUserByEmailAsync(string email);
    }
}
