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
using System.Net;
using System.Net.Mail;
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


        private readonly IConfiguration _configuration;

        public AuthService(IRepository<Admin> adminRepository, IConfiguration configuration )
        {
            _adminRepository = adminRepository;
            
            _configuration = configuration;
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
            // ضيفي هون تحقق من الباسورد باتترن 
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
                CreatedDate = DateTime.Now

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
            {new Claim(ClaimTypes.NameIdentifier, admin.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Sub, admin.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.UniqueName, admin.FirstName+" "+admin.LastName),
            new Claim(JwtRegisteredClaimNames.GivenName, ((RoleEnum)admin.RoleId).ToString())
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

        // add forget password 
        public async Task<(bool Success, string Message)> SendVerificationCode(ChangepasswordDto dto)
        {
            if (dto == null)
                return (false, "please fill all information");
            if (dto.Email == null)
                return (false, "please fill all information");
            var admain = _adminRepository.Query().FirstOrDefault(a => a.Email != null && a.Email.Trim().Equals(dto.Email.Trim()));
            if (admain == null)
                return (false, "email is not exist");
            //if(!admain.Email.Equals(dto.Email))
            try
            {
                string fromEmail = "saltaweel85@gmail.com";
                string appPassword = "ssalbfptsdcuophv"; // Use Gmail App Password if 2FA is on
                Random rnd = new Random();
                int code = rnd.Next(10000, 100000); // 5 أرقام دائمًا


                var verificationCode = code.ToString();
                admain.VerificationCode = verificationCode;
                _adminRepository.Update(admain);
                await _adminRepository.SaveAsync();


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
            if(dto.Email == null)
                return (false, "please fill your email");
            if(dto.NewPassword == null)
                return (false, "please fill all information");
            if(dto.ConfirmPassword == null)
                return (false, "please fill all information");
            if(dto.Code==null)
                return (false, "please fill all information");

            var admain = _adminRepository.Query().FirstOrDefault(e => e.Email.Trim().Equals(dto.Email.Trim()));

            if(admain == null)
                return (false, "email is not exist");
            if(admain.VerificationCode==null)
                return (false, " not receive VerificationCode ");
            if (! admain.VerificationCode.Equals(dto.Code.Trim()))
                return (false, " wrong VerificationCode ");


            if (dto.NewPassword.Trim() != dto.ConfirmPassword.Trim())
                return (false, "NewPassword not match with ConfirmPassword");
            admain.PasswordHash = HashPassword (dto.NewPassword);

            _adminRepository.Update(admain);
            await _adminRepository.SaveAsync();


            return (true, "Success");






        }
    }
}




