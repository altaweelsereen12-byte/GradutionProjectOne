using GraduationProjectDomain;
using GraduationProjectDomain.Dtos;
using GraduationProjectDomain.Entity;
using GraduationProjectInfastructure;
using GraduationProjectInfastructure.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net;
using System.Net.Mail;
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
        private readonly IUnitOfWork _unitOfWork;

        public UserAuthService(IRepository<User> userRepository,
            IConfiguration configuration,
            IUnitOfWork unitOfWork)
        {
            _userRepository = userRepository;
            _configuration = configuration;
            _unitOfWork = unitOfWork;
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
       
            if (string.IsNullOrWhiteSpace(dto.MobileNumber))
                return (false, "Please fill mobile.");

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
            await _unitOfWork.SaveChangesAsync();

            return (true, "User registered successfully!");
        }

        public async Task<(bool Success, string Message)> UpdateUser( UserDto dto)
        {

            // 1️⃣ Basic null / validation checks
            if (dto == null)
                return (false, "Please fill all information.");

            if (string.IsNullOrWhiteSpace(dto.Username))
                return (false, "Please fill Username.");

            if (string.IsNullOrWhiteSpace(dto.Email))
                return (false, "Please fill Email.");
         
            if (string.IsNullOrWhiteSpace(dto.MobileNumber))
                return (false, "Please fill mobile number.");
            // ضيفي هون تحقق من الباسورد باتترن 
          
            // 2️⃣ Duplicate check
            var exists = await _userRepository.Any(a => a.Id != dto.Id &&
                (a.Username.ToLower().Trim() == dto.Username.ToLower().Trim() ||
                a.Email.ToLower().Trim() == dto.Email.ToLower().Trim() ||
                a.MobileNumber == dto.MobileNumber));

            if (exists)
                return (false, " Email, or Mobile number already exists.");

            var user = _userRepository.Query().FirstOrDefault(a => a.Id == dto.Id);
            if (user == null)
                return (false, "user update faild!");


            user.Email = dto.Email;
            user.MobileNumber = dto.MobileNumber;
            user.FirstName = dto.FirstName;
            user.LastName = dto.LastName;
            user.Address = dto.Address;



            _userRepository.Update(user);
            await _unitOfWork.SaveChangesAsync();

            return (true, "user updated successfully!");
        }

        // ========================= Login User =========================
        public async Task<(bool Success, string Token, string Message)> Login(string Email, string password)
        {
            if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(password))
                return (false,  null,"Username/Email and Password are required.");

            var user = await _userRepository.Query().FirstOrDefaultAsync(u =>
               
                u.Email.ToLower().Trim() == Email.ToLower().Trim()|| u.Username.Trim().Equals(Email));

            if (user == null)
                return (false,  null,"Invalid username/email or password.");

            var hashedPassword = HashPassword(password);
            if (user.PasswordHash != hashedPassword)
                return (false,  null,"Invalid username/email or password.");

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

            return (true, token,"Login successful.");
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
            {new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Name, user.Username.ToString()),
            new Claim(JwtRegisteredClaimNames.UniqueName, user.FirstName+" "+user.LastName),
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
        public async Task<(bool Success, string Message)> SendVerificationCode(ChangepasswordDto dto)
        {
            if (dto == null)
                return (false, "please fill all information");
            if (dto.Email == null)
                return (false, "please fill all information");
            var user = _userRepository.Query().FirstOrDefault(a => a.Email != null && a.Email.Trim().Equals(dto.Email.Trim()));
            if (user == null)
                return (false, "email is not exist");
            //if(!admain.Email.Equals(dto.Email))
            try
            {
                string fromEmail = "saltaweel85@gmail.com";
                string appPassword = "ssalbfptsdcuophv"; // Use Gmail App Password if 2FA is on
                Random rnd = new Random();
                int code = rnd.Next(10000, 100000); // 5 أرقام دائمًا


                var verificationCode = code.ToString();
                user.VerificationCode = verificationCode;
                _userRepository.Update(user);
                await _unitOfWork.SaveChangesAsync();


                MailMessage mail = new MailMessage();
                mail.From = new MailAddress(fromEmail);
                mail.To.Add(dto.Email);
                mail.Subject = "Email Verification";
                mail.Body = $"Your verification code is: {verificationCode}";

                SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
                smtp.Credentials = new NetworkCredential(fromEmail, appPassword);
                smtp.EnableSsl = true;

                smtp.Send(mail);
                Console.WriteLine("Verification email sent successfully!");
                return (true, "Success");

            }
            catch (Exception ex)
            {
                Console.WriteLine("Error sending email: " + ex.Message);
                return (false, ex.Message);

            }
        }




        public async Task<(bool Success, string Message)> changePassword(ChangepasswordDto dto)
        {
            if (dto == null)
                return (false, "please fill all information");
            if (dto.Email == null)
                return (false, "please fill your email");
            if (dto.NewPassword == null)
                return (false, "please fill all information");
            if (dto.ConfirmPassword == null)
                return (false, "please fill all information");
            if (dto.Code == null)
                return (false, "please fill all information");

            var user = _userRepository.Query().FirstOrDefault(e => e.Email.Trim().Equals(dto.Email.Trim()));

            if (user == null)
                return (false, "email is not exist");
            if (user.VerificationCode == null)
                return (false, " not receive VerificationCode ");
            if (!user.VerificationCode.Equals(dto.Code.Trim()))
                return (false, " wrong VerificationCode ");


            if (dto.NewPassword.Trim() != dto.ConfirmPassword.Trim())
                return (false, "NewPassword not match with ConfirmPassword");
            user.PasswordHash = HashPassword(dto.NewPassword);

            _userRepository.Update(user);
            await _unitOfWork.SaveChangesAsync();


            return (true, "Success");






        }
    }
}
