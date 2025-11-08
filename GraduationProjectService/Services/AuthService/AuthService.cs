using GraduationProjectDomain;
using GraduationProjectDomain.Dtos;
using GraduationProjectDomain.Entity;
using GraduationProjectInfastructure.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProjectService.Services.AuthService
{
    public class AuthService : IAuthService
    {
        private readonly IRepository<Admin> _adminRepository;
        private readonly IConfiguration  _configuration;

        public AuthService(IRepository<Admin> adminRepository)
        {
            _adminRepository = adminRepository;
        }

        public async Task<(bool Success, string Message)> Register(AdminDto dto)
        {
            // 1️⃣ Basic null / validation checks
            if (dto == null)
                return (false, "Please fill all information.");

            if (string.IsNullOrWhiteSpace(dto.Username))
                return (false, "Please fill Username.");

            if (string.IsNullOrWhiteSpace(dto.Email))
                return (false, "Please fill Email.");

            if (string.IsNullOrWhiteSpace(dto.PasswordHash))
                return (false, "Please fill Password.");

            // 2️⃣ Duplicate check
            var exists = await _adminRepository.Any(a =>
                a.Username.ToLower().Trim() == dto.Username.ToLower().Trim() ||
                a.Email.ToLower().Trim() == dto.Email.ToLower().Trim() ||
                a.MobileNumber == dto.MobileNumber);

            if (exists)
                return (false, "Username, Email, or Mobile number already exists.");

            // 3️⃣ Hash password
            var passwordHash = HashPassword(dto.PasswordHash);

            // 4️⃣ Create admin
            var admin = new Admin
            {
                Username = dto.Username,
                Email = dto.Email,
                MobileNumber = dto.MobileNumber,
                PasswordHash = passwordHash,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Address = dto.Address,
                CreatedBy = dto.IsUserRegister ? "BY_USER" : "BY_SuperAdmin",
                RoleId = dto.IsUserRegister ? (int)RoleEnum.ProductOwner : (int)RoleEnum.SuperAdmin,
                IsActive = true,
                CreatedDate=DateTime.Now

            };

            _adminRepository.Add(admin);
            await _adminRepository.SaveAsync();

            return (true, "Admin registered successfully!");
        }

        private static string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }

        public async Task<(bool Success, string Token, string Message)> Login(string usernameOrEmail, string password)
        {
            // 1️⃣ Validate input
            if (string.IsNullOrWhiteSpace(usernameOrEmail) || string.IsNullOrWhiteSpace(password))
                return (false, null, "Username/Email and Password are required.");

            // 2️⃣ Find admin by username or email
            var admin = await _adminRepository.Query().FirstOrDefaultAsync(a =>
                a.Username.ToLower().Trim() == usernameOrEmail.ToLower().Trim() ||
                a.Email.ToLower().Trim() == usernameOrEmail.ToLower().Trim());

            if (admin == null)
                return (false, null, "Invalid username/email or password.");

            // 3️⃣ Verify password
            var hashedPassword = HashPassword(password);
            if (admin.PasswordHash != hashedPassword)
                return (false, null, "Invalid username/email or password.");

            // 4️⃣ Generate JWT token
            var token = GenerateJwtToken(admin);

            return (true, token, "Login successful.");
        }

        private string GenerateJwtToken(Admin admin)
        {
            var claims = new[]
            {
            new Claim(JwtRegisteredClaimNames.Sub, admin.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.UniqueName, admin.Username),
            new Claim(ClaimTypes.Role, ((RoleEnum)admin.RoleId).ToString())
        };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(3),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

       
    }
}




