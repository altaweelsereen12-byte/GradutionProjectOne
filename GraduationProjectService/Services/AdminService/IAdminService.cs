using GraduationProjectDomain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProjectService.Services.AdminService
{
    public interface IAdminService
    {
        List<Admin> AdminList(); 
    }
}//AdminList(),method
// it will give you all Admin records from the database as a List<Admin>.
