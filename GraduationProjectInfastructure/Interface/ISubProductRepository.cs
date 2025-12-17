using GraduationProjectDomain.Entity;
using GraduationProjectInfrastructure;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
namespace GraduationProjectInfrastructure.Interface
{
    public interface ISubProductRepository
    {
        Task<List<SubProduct>> ListByMainProductAsync(int mainProductId);
        Task AddAsync(SubProduct subProduct);
        Task EditAsync(SubProduct subProduct);
    }
}
