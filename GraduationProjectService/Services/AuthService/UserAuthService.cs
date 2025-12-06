using GraduationProjectDomain;
using GraduationProjectDomain.Dtos;
using GraduationProjectDomain.Entity;
using GraduationProjectInfastructure.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProjectService.Services.AuthService
{
    public class UserAuthService : IUserAuthService
    {
        private readonly IRepository<User> _userRepository;
        private readonly IConfiguration _configuration;

        public UserAuthService(IRepository<User> userRepository, IConfiguration configuration)
        {
            _userRepository = userRepository;
            _configuration = configuration;
        }

        // ========================= Register User =========================
        public async Task<(bool Success, string Message)> Register(UserRegisterDto dto)
        {
            if (dto == null)
                return (false, "Please fill all information.");

            if (string.IsNullOrWhiteSpace(dto.Username))
                return (false, "Please fill Username.");

            if (string.IsNullOrWhiteSpace(dto.Email))
                return (false, "Please fill Email.");

            if (string.IsNullOrWhiteSpace(dto.Password))
                return (false, "Please fill Password.");

            // Duplicate check
            var exists = await _userRepository.Any(u =>
                u.Username.ToLower().Trim() == dto.Username.ToLower().Trim() ||
                u.Email.ToLower().Trim() == dto.Email.ToLower().Trim() ||
                u.MobileNumber == dto.MobileNumber);

            if (exists)
                return (false, "Username, Email, or Mobile number already exists.");

            // Hash password
            var passwordHash = HashPassword(dto.Password);

            // Create User
            var user = new User
            {
                Username = dto.Username,
                Email = dto.Email,
                MobileNumber = dto.MobileNumber,
                PasswordHash = passwordHash,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Address = dto.Address,
                CreatedBy = "BY_USER",
                //RoleId = dto.RoleId , // أو 1 كـ Default
                IsActive = true,
                CreatedDate = DateTime.Now
            };

            _userRepository.Add(user);
            await _userRepository.SaveAsync();

            return (true, "User registered successfully!");
        }

        // ========================= Login User =========================
        public async Task<(bool Success, string Token, UserDto User, string Message)> Login(string Email, string password)
        {
            if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(password))
                return (false, null, null,"Username/Email and Password are required.");

            var user = await _userRepository.Query().FirstOrDefaultAsync(u =>
               
                u.Email.ToLower().Trim() == Email.ToLower().Trim());

            if (user == null)
                return (false, null, null,"Invalid username/email or password.");

            var hashedPassword = HashPassword(password);
            if (user.PasswordHash != hashedPassword)
                return (false, null, null,"Invalid username/email or password.");

            var userDto = new UserDto
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                MobileNumber = user.MobileNumber,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Address = user.Address,
                IsActive = user.IsActive
            };

            var token = GenerateJwtToken(user);

            return (true, token,userDto,"Login successful.");
        }

        // ========================= Hash Password =========================
        private static string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }

        // ========================= Generate JWT Token =========================
        private string GenerateJwtToken(User user)
        {
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.UniqueName, user.FirstName + " " + user.LastName),
               // new Claim(JwtRegisteredClaimNames.GivenName, user.RoleId.ToString())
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
