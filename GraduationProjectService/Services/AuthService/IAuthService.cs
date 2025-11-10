using GraduationProjectDomain.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProjectService.Services.AuthService
{
    public interface IAuthService
    {
        Task<(bool Success, string Message)> Register(AdminDto dto);
        Task<(bool Success, string Message)> SendVerificationCode(ChangepasswordDto dto);
        Task<(bool Success, string Message)> changePassword(ChangepasswordDto dto);
        Task<(bool Success, string Token, string Message)> Login(string usernameOrEmail, string password);
    }
}
