using GraduationProjectDomain.Dtos;
using GraduationProjectDomain.Entity;
using GraduationProjectService.Services.AuthService;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Linq;
using Org.BouncyCastle.Crypto.Generators;

namespace ControlPanleAPI.Controllers
{
    [Route("api/[controller]/")]
    public class LoginController : Controller
    {
        private readonly IAuthService _authService;
        public LoginController(IAuthService authService) 
        {
        _authService = authService; 
        }

           

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] AdminDto admin)
        {
            var (success, message) = await _authService.Register(admin);

            return Ok(new {  message = message, success = success }); // HTTP 200

        }
        [HttpPost]
        [Route("login")]
        public async Task<IActionResult> login([FromBody] loginDto login)
        {
            var (success, token,message) =await _authService.Login(login.Username,login.PasswordHash);
            if (!success)
                return BadRequest(new { message }); // HTTP 400

            return Ok(new { token= token,message = message,success=success }); // HTTP 200
        }





        [HttpPost]
        [Route("SendVerificationCode")]
        public async Task<ActionResult<(bool Success, string Message)>> SendVerificationCode([FromBody] ChangepasswordDto dto)
        {
            var (success, message) = await _authService.SendVerificationCode(dto);
            return Ok(new {  message = message, success = success }); // HTTP 200

            
           
        }
        [HttpPost]
        [Route("changePassword")]
        public async Task<ActionResult<(bool Success, string Message)>> changePassword([FromBody] ChangepasswordDto dto)
        {
            var (success, message) = await _authService.changePassword(dto);
            return Ok(new { message = message, success = success });             
           
        }
    }
}
