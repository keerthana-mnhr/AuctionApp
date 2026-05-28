using System;
using System.Collections.Generic;
using System.Text;

namespace AuctionApp.Core.Interfaces
{
    public interface IPasswordService
    {
        string HashPassword(string password);
        bool VerifyPassword(string password, string passwordHash);

    }   
}
