using GraduationProjectDomain;
using GraduationProjectDomain.Dtos;
using GraduationProjectDomain.Entity;
using GraduationProjectInfastructure.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProjectService.Services.AdminService
{
    public class AdminService : IAdminService
    {
        private readonly IRepository<Admin> _adminRepository;

        private readonly IUnitOfWork _unitOfWork;

        public AdminService(IUnitOfWork unitOfWork, IRepository<Admin> adminRepository)
        {
            _unitOfWork = unitOfWork;
            _adminRepository = adminRepository;
        }
        // 1️⃣ إرجاع قائمة الإدمنز
        public List<Admin> AdminList()
        {
            var admins = _adminRepository.Query();
            return admins.ToList();
        }
        // 2️⃣ جلب إدمن بالـ Id → admin-profile
        public Admin GetAdminById(int id)
        {
            var admins = _adminRepository.List();
            return admins.FirstOrDefault(a => a.Id == id);
        }

        // 3️⃣ إنشاء إدمن جديد → admin-list
        public async Task<(bool Success, string Message)> CreateAdmin(AdminDto dto)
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
            using var sha256 = System.Security.Cryptography.SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }

        public async Task<(bool Success, string Message)> UpdateAdmin(int id, AdminDto dto)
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
            var exists = await _adminRepository.Any(a =>a.Id!=id&&
                a.Username.ToLower().Trim() == dto.Username.ToLower().Trim() ||
                a.Email.ToLower().Trim() == dto.Email.ToLower().Trim() ||
                a.MobileNumber == dto.MobileNumber);

            if (exists)
                return (false, "Username, Email, or Mobile number already exists.");

            var admin = _adminRepository.List().FirstOrDefault(a => a.Id == id);
            if (admin == null)
                return (false, "Admin registered faild!");
            

            admin.Username = dto.Username;
            admin.Email = dto.Email;
            admin.MobileNumber = dto.MobileNumber;
            admin.FirstName = dto.FirstName;
            admin.LastName = dto.LastName;
            admin.Address = dto.Address;

            var passwordHash = HashPassword(dto.PasswordHash);

            if (!string.IsNullOrEmpty(dto.PasswordHash))
                admin.PasswordHash = passwordHash;

            _adminRepository.Update(admin);
            await _adminRepository.SaveAsync();
            _unitOfWork.SaveChanges();

            return (true, "Admin registered successfully!");
        }
        // 5️⃣ حذف إدمن
        public async Task<bool> DeleteAdmin(int id)
        {
            var admin = _adminRepository.List().FirstOrDefault(a => a.Id == id);
            if (admin == null) return false;
            admin.IsActive = false;
            _adminRepository.Add(admin);
            await _adminRepository.SaveAsync();
            _unitOfWork.SaveChanges();
            return true;
        }



     }

}
//implementation" it actually writes the code for those functions.
// (Admins)إرجاع قائمة كل  database من 
