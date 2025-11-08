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
    }
}
