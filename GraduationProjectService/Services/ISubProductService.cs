using GraduationProjectDomain.Entity;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GraduationProjectService.Services
{
    public interface ISubProductService
    {
        Task<List<SubProduct>> ListByMainProductAsync(int mainProductId);
        Task AddAsync(SubProduct subProduct);
        Task EditAsync(SubProduct subProduct);
    }
}