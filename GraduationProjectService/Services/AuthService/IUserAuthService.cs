using GraduationProjectDomain.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace GraduationProjectService.Services.AuthService
{
    public interface IUserAuthService
    {
        Task<(bool Success, string Message)> Register(UserRegisterDto dto);
        Task<(bool Success, string Token, UserDto User, string Message)> Login(string Email, string password);
    }
}
