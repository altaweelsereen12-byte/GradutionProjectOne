using GraduationProjectDomain.Entity;
using GraduationProjectInfastructure.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace  GraduationProjectService.Services.AdminService
{
    public class AdminService:IAdminService
    {
        private readonly IRepository<Admin>  _adminRepository;

        public AdminService(IRepository<Admin> adminRepository)
        {
            _adminRepository = adminRepository;
        }

        public List<Admin> AdminList()
        {
            var admins = _adminRepository.List();
            return admins.ToList(); 
        }


    }
}//implementation" it actually writes the code for those functions.
// (Admins)إرجاع قائمة كل  database من 
