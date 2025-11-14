using GraduationProjectDomain.Dtos;
using GraduationProjectDomain.Entity;
using System.Collections.Generic;


using System.Threading.Tasks;

namespace GraduationProjectService.Services.UserService
{
    public interface IUserService
    {
        Task RegisterAsync(UserRegisterDto dto);
        Task<string> LoginAsync(UserLoginDto dto);
        Task ChangePasswordAsync(ChangepasswordDto dto);
    }
}