using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProjectDomain.Dtos
{
    public class loginDto

    {
        public string? Username { get; set; } = null;
        public required string PasswordHash { get; set; } = null;






    }

}
