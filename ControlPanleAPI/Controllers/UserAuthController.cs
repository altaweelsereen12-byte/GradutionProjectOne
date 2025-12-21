using GraduationProjectDomain.Dtos;

using GraduationProjectService.Services.AuthService;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;

namespace ControlPanleAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserAuthController : ControllerBase
    {
        private readonly IUserAuthService _userAuthService;

        public UserAuthController(IUserAuthService userAuthService)
        {
            _userAuthService = userAuthService;
        }

        // ========================= Register User =========================
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] UserRegisterDto dto)
        {
            var (success, message) = await _userAuthService.Register(dto);

            return Ok(new { message = message, success = success }); // HTTP 200

        }
   
        // ========================= Register User =========================
        [HttpPost("updateProfile")]
        public async Task<IActionResult> updateProfile([FromBody] UserDto dto)
        {
            int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            dto.Id = userId;
            var (success, message) = await _userAuthService.UpdateUser(dto);

            return Ok(new { message = message, success = success }); // HTTP 200

        }

        // ========================= Login User =========================
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] UserLoginDto dto)
        {
            var (success, token, message) = await _userAuthService.Login(dto.UserName, dto.Password);
            if (!success)
                return BadRequest(new { message }); // HTTP 400

            return Ok(new { token = token, message = message, success = success }); // HTTP 200
            

        }

        [HttpPost]
        [Route("SendVerificationCode")]
        public async Task<ActionResult<(bool Success, string Message)>> SendVerificationCode([FromBody] ChangepasswordDto dto)
        {
            var (success, message) = await _userAuthService.SendVerificationCode(dto);
            return Ok(new { message = message, success = success }); // HTTP 200



        }
        [HttpPost]
        [Route("changePassword")]
        public async Task<ActionResult<(bool Success, string Message)>> changePassword([FromBody] ChangepasswordDto dto)
        {
            var (success, message) = await _userAuthService.changePassword(dto);
            return Ok(new { message = message, success = success });

        }
    }
}
