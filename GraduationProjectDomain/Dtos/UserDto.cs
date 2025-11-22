using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProjectDomain.Dtos
{
    //   using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProjectDomain.Dtos
{
    // مثلا بدي استخدمها لتسجيل user 
    public class UserDto 
    {  public int Id { get; set; }  // مهم يرجع للموبايل/الويب
 

        public string? Username { get; set; }

        public string? Email { get; set; }

        public string? MobileNumber { get; set; }

        

        public string? FirstName { get; set; }

        public string? LastName { get; set; }

        public string? Address { get; set; }
       public bool IsActive { get; set; }
    }
}
 
    public class UserDto
    {
        public int Id { get; set; }  // مهم يرجع للموبايل/الويب


        public string? Username { get; set; }

        public string? Email { get; set; }

        public string? MobileNumber { get; set; }



        public string? FirstName { get; set; }

        public string? LastName { get; set; }

        public string? Address { get; set; }
        public bool IsActive { get; set; }
    }
}
