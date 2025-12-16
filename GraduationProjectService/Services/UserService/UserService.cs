

using GraduationProjectDomain.Dtos;
using GraduationProjectDomain.Entity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
namespace GraduationProjectService.Services.UserService
{
    public class UserService : IUserService
    {
        private readonly HandToHandContext _context;
        private readonly IPasswordHasher<User> _passwordHasher;

        public UserService(HandToHandContext context, IPasswordHasher<User> passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }

        // REGISTER
        public async Task RegisterAsync(UserRegisterDto dto)
        {
            var exists = await _context.Users.AnyAsync(u => u.Email == dto.Email);
            if (exists)
                throw new Exception("Email already exists");

            var user = new User
            {
                Username = dto.Username,
                Email = dto.Email,
                MobileNumber = dto.MobileNumber,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Address = dto.Address
            };

            user.PasswordHash = _passwordHasher.HashPassword(user, dto.Password);

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
        }

        // LOGIN
        public async Task<string> LoginAsync(UserLoginDto dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.UserName);

            if (user == null)
                throw new Exception("Invalid email or password");

            var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);

            if (result == PasswordVerificationResult.Failed)
                throw new Exception("Invalid email or password");

            return "Login successful";
        }

        // RESET PASSWORD USING EMAIL + CODE
        public async Task ChangePasswordAsync(ChangepasswordDto dto)
        {
            // Example: code check (you can change logic)
            if (dto.Code != "1234")
                throw new Exception("Invalid code");

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (user == null)
                throw new Exception("User not found");

            user.PasswordHash = _passwordHasher.HashPassword(user, dto.NewPassword);

            await _context.SaveChangesAsync();
        }
    }
}