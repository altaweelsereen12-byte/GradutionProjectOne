using GraduationProjectDomain.Entity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProjectInfastructure.Interface
{
    public interface IUnitOfWork //: System.IDisposable
    {
           int SaveChanges();                // للمزامنة العادية
        Task<int> SaveChangesAsync();     // للعمليات Asynchronous

    }
}
