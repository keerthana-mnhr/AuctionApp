using AuctionApp.Core.Interfaces;
using AuctionApp.Data;
using AuctionApp.Data.Interface;
using AuctionApp.Domain.DTO;
using AuctionApp.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace AuctionApp.Core.Services
{
    public class UserAuthService : IUserAuthService
    {

        private readonly IUserRepository _userRepo;
        private readonly IConfiguration _configuration;
        private readonly AppDbContext _context;
        private readonly IPasswordService _passwordService;
        public UserAuthService(IUserRepository userRepo, IConfiguration configuration, AppDbContext context, IPasswordService passwordService)
        {
            _userRepo = userRepo;
            _configuration = configuration;
            _context = context;
            _passwordService = passwordService;
        }

        public async Task<LoginResponseDto> LoginAsync(LoginRequestDto requestDto)
        {
            var user = await _userRepo.GetUserByEmailAsync(requestDto.Email);

            if (user == null)
            {
                return new LoginResponseDto
                {
                    IsSuccess = false
                };
            }

            var isValid = _passwordService.VerifyPassword(requestDto.Password, user.Password);

            if (!isValid)
            {
                return new LoginResponseDto
                {
                    IsSuccess = false
                };
            }

            var token = GenerateJwtToken(
     
            user.UserName,
            user.Email
        );

            return new LoginResponseDto
            {
                IsSuccess = true,
                UserName = user.UserName,
                Email = user.Email,
                Token = token
            };

        }

        public async Task<LoginResponseDto> RegisterAsync(RegisterRequestDto requestDto)
        {
            // Check if user already exists
            var existingUser = await _userRepo.GetUserByEmailAsync(requestDto.Email);
            if (existingUser != null)
            {
                return new LoginResponseDto
                {
                    IsSuccess = false
                };
            }

            // Hash password
            var hashedPassword = _passwordService.HashPassword(requestDto.Password);

            // Create new user
            var newUser = new User
            {
                UserName = requestDto.UserName,
                Email = requestDto.Email,
                Password = hashedPassword
            };

            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();

            // Generate token
            var token = GenerateJwtToken(newUser.UserName, newUser.Email);

            return new LoginResponseDto
            {
                IsSuccess = true,
                UserName = newUser.UserName,
                Email = newUser.Email,
                Token = token
            };
        }

        private string GenerateJwtToken( string name, string email)
        {
            var jwtSection = _configuration.GetSection("Jwt");
            var jwtKey = jwtSection["Key"] ?? "ReplaceWithASecureKey";
            var jwtIssuer = jwtSection["Issuer"] ?? "AuctionApp";
            var jwtAudience = jwtSection["Audience"] ?? "AuctionAppAudience";

            if (string.IsNullOrWhiteSpace(jwtKey))
                throw new Exception("JWT Key is missing in configuration.");

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, email),
                
                new Claim("name", name),
                new Claim("email", email)
            };


            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: jwtIssuer,
                audience: jwtAudience,
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
