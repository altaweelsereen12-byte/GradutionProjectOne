using GraduationProjectDomain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GraduationProjectDomain.Dtos;

namespace GraduationProjectService.Services.AdminService
{
    public interface IAdminService
    {
        // 1️⃣ جلب كل الإدمنز → admin-list
        Task<List<Admin>> AdminList();
        // 2️⃣ جلب إدمن واحد بالـ Id → admin-profile
        Admin GetAdminById(int id);

        // 3️⃣ إنشاء إدمن جديد → admin-list (Add)
        Task<(bool Success, string Message)> CreateAdmin(AdminDto dto);

        // 4️⃣ تحديث بيانات إدمن → admin-profile (Save Changes)
        Task<(bool Success, string Message)> UpdateAdmin(int id, AdminDto dto); 
       
           //حذف ادمن 
           Task<bool> DeleteAdmin(int id);

    }
}//AdminList(),method
// it will give you all Admin records from the database as a List<Admin>.
