using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProjectDomain.Entity
{ 
        public class Admin
        {
     

        public int Id { get; set; }

            public string Username { get; set; } = null!;

            public string Email { get; set; } = null!;

            public string MobileNumber { get; set; } = null!;

            public string PasswordHash { get; set; } = null!;
            public string FirstName { get; set; } = null!;
            public string LastName { get; set; } = null!;
            public string Address { get; set; } = null!;
        public string? VerificationCode { get; set; }   

            public bool IsActive { get; set; } = true;
   
            public DateTime CreatedDate { get; set; }
        
            public string? CreatedBy { get; set; }  // ? لما يكون يبقل نل 
             
            // public bool IsUserRegister { get; set; }
   
        // 🔗 Navigation property to Role (FK)

        [ForeignKey("RoleId")]
        public Role Role { get; set; } 
        public int RoleId { get; set; }        
    }

}
