using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProjectDomain.Dtos
{
    // مثلا بدي استخدمها لتسجيل ادمن 
    public class AdminDto
    {      
public int Id { get; set; }  // رقم فريد لكل إدمن
    
        public string? Username { get; set; }

        public string? Email { get; set; }

        public string? MobileNumber { get; set; }

        public string PasswordHash { get; set; }

        public string? FirstName { get; set; }

        public string? LastName { get; set; }

        public string? Address { get; set; }
        public bool IsUserRegister { get; set; }
            public int RoleId { get; set; }   // ★ أضفناه

    }
}
