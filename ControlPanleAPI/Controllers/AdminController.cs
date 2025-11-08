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


        // -------------------------------
        // 🔹 Helper: Generate JWT
        // -------------------------------






    }
}
