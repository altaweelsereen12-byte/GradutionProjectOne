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
        public List<Admin> GetAdmins()
        {
            return _adminService.AdminList();
        }
        // 2️⃣ جلب إدمن بالـ Id → مهم لصفحة admin-profile
[HttpGet("getAdmin/{id}")]
public Admin GetAdminById(int id)
{
    return _adminService.GetAdminById(id);
}
   
    // 3️⃣  إنشاء وإضافة إدمن جديد
[HttpPost("createAdmin")]
public IActionResult CreateAdmin([FromBody] AdminDto dto)
{
    var result = _adminService.CreateAdmin(dto);
    if (result == null)
        return BadRequest("Failed to create admin");

    return Ok(result);
}
    // 4️⃣ لاحقاً: تحديث بيانات الإدمن
[HttpPut("updateAdmin/{id}")]
public IActionResult UpdateAdmin(int id, [FromBody] AdminDto dto)
{
    var result = _adminService.UpdateAdmin(id, dto);
    if (result == null)
        return NotFound("Admin not found");

    return Ok(result);
}

//حذف ادمن 
[HttpDelete("deleteAdmin/{id}")] 
public IActionResult DeleteAdmin(int id)
{
    var result = _adminService.DeleteAdmin(id);
    if(!result) return NotFound("Admin not found");
    return Ok();
}






        // -------------------------------
        // 🔹 Helper: Generate JWT
        // -------------------------------






    }
}
