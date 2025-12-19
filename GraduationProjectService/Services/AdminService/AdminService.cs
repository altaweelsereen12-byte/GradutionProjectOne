using GraduationProjectDomain.Entity;
using GraduationProjectInfastructure.Interface;
using GraduationProjectDomain.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace  GraduationProjectService.Services.AdminService
{     
    public class AdminService:IAdminService
    {
        private readonly IRepository<Admin> _adminRepository;

        private readonly IUnitOfWork _unitOfWork;

        public AdminService(IUnitOfWork unitOfWork ,IRepository<Admin> adminRepository)
        {
            _unitOfWork = unitOfWork;
            _adminRepository = adminRepository;
        }
        // 1️⃣ إرجاع قائمة الإدمنز
        public List<Admin> AdminList()
        {  var admins = _adminRepository.List();
            return  admins.ToList(); 
        }
        // 2️⃣ جلب إدمن بالـ Id → admin-profile
        public Admin GetAdminById(int id)
        {  var admins = _adminRepository.List();
            return admins.FirstOrDefault(a => a.Id == id);
        }

        // 3️⃣ إنشاء إدمن جديد → admin-list
        public Admin CreateAdmin(AdminDto dto)
        {
            var newAdmin = new Admin
            {
                Username = dto.Username,
                Email = dto.Email,
                MobileNumber = dto.MobileNumber,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Address = dto.Address,
                PasswordHash = dto.PasswordHash
              //  IsUserRegister = dto.IsUserRegister
            };
            _adminRepository.Add(newAdmin);
            _unitOfWork.SaveChanges();
            return newAdmin;
        }

        // 4️⃣ تحديث بيانات الإدمن → admin-profile
        public Admin UpdateAdmin(int id, AdminDto dto)
        {
            var admin = _adminRepository.List().FirstOrDefault(a => a.Id == id);
            if (admin == null) return null;

            admin.Username = dto.Username;
            admin.Email = dto.Email;
            admin.MobileNumber = dto.MobileNumber;
            admin.FirstName = dto.FirstName;
            admin.LastName = dto.LastName;
            admin.Address = dto.Address;
            if (!string.IsNullOrEmpty(dto.PasswordHash))
                admin.PasswordHash = dto.PasswordHash;

            _adminRepository.Update(admin);
            _unitOfWork.SaveChanges();

            return admin;
        }
                // 5️⃣ حذف إدمن
         public bool DeleteAdmin(int id)
         {
    var admin = _adminRepository.List().FirstOrDefault(a => a.Id == id);
    if(admin == null) return false;

    _adminRepository.Delete(admin);
    _unitOfWork.SaveChanges();
    return true;
                    }



    }

    }
//implementation" it actually writes the code for those functions.
// (Admins)إرجاع قائمة كل  database من 
