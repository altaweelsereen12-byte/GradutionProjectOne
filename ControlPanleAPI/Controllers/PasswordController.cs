using GraduationProjectDomain.Dtos;
using GraduationProjectDomain.Entity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Text;




namespace ControlPanleAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PasswordController : ControllerBase
    {
        private readonly HandToHandContext _context;

        public PasswordController(HandToHandContext context)
        {
            _context = context;
        }

        // 🔹 Forget Password
        [HttpPost("forget-password")]
        public IActionResult ForgetPassword([FromBody] string email)
        {
            var user = _context.Users.FirstOrDefault(u => u.Email == email);

            if (user != null)
            {
                user.VerificationCode = Guid.NewGuid().ToString();
                user.CreatedDate = DateTime.Now.AddMinutes(30);
                _context.SaveChanges();

                // لاحقًا: إرسال إيميل
            }

            return Ok("إذا الإيميل موجود سيتم إرسال رابط إعادة التعيين");
        }

        // 🔹 Change Password
        [HttpPost("change-password")]
        public IActionResult ChangePassword([FromBody] ChangepasswordDto model)
        {
            if (model.NewPassword != model.ConfirmPassword)
                return BadRequest("كلمتا المرور غير متطابقتين");

            var user = _context.Users.FirstOrDefault(u =>
                u.Email == model.Email &&
                u.VerificationCode == model.Code);

            if (user == null)
                return BadRequest("الكود غير صحيح");

            user.PasswordHash = PasswordHash(model.NewPassword);
            user.VerificationCode = null;

            _context.SaveChanges();

            return Ok("تم تغيير كلمة المرور بنجاح");





        }

        private string PasswordHash(string newPassword)
        {
            throw new NotImplementedException();
        }
    }
}
