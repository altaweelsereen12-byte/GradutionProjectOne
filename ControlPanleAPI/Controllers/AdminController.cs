using GraduationProjectDomain.Dtos;
using GraduationProjectDomain.Entity; 
using GraduationProjectService.Services.AdminService;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Org.BouncyCastle.Crypto.Generators;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ControlPanleAPI.Controllers
{
    [Route("api/[controller]/")]
    //[ApiController]
    public class AdminController : Controller
    {
        private readonly IAdminService _adminService;

        public AdminController(IAdminService adminService)
        {

            _adminService = adminService;

        }
        [HttpGet]
        [Route("listAdmins")]
        public async  Task<List<Admin>> GetAdmins()
        {
            return await _adminService.AdminList();
        }
        // 2️⃣ جلب إدمن بالـ Id → مهم لصفحة admin-profile
        [HttpGet("getAdmin/{id}")]
        public Admin GetAdminById(int id)
        {
            return _adminService.GetAdminById(id);
        }

        // 3️⃣  إنشاء وإضافة إدمن جديد
        [HttpPost("createAdmin")]
        public async Task<IActionResult> CreateAdminAsync([FromBody] AdminDto dto)
        {
            var (success, message) = await _adminService.CreateAdmin(dto);
            return Ok(new { message = message, success = success }); // HTTP 200

        }
        // 4️⃣ لاحقاً: تحديث بيانات الإدمن
        [HttpPut("updateAdmin/{id}")]
        public async Task<IActionResult> UpdateAdminAsync(int id, [FromBody] AdminDto dto)
        {
            var (success, message) = await _adminService.UpdateAdmin(id, dto);
            return Ok(new { message = message, success = success }); // HTTP 200

        }

        //حذف ادمن 
        [HttpDelete("deleteAdmin/{id}")]
        public async Task<IActionResult> DeleteAdminAsync(int id)
        {
            var result = await _adminService.DeleteAdmin(id);
            if (!result) return NotFound("Admin not found");
            return Ok();
        }






        // -------------------------------
        // 🔹 Helper: Generate JWT
        // -------------------------------






    }
}
