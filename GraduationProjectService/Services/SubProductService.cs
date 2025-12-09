using GraduationProjectDomain.Entity;
using GraduationProjectInfrastructure.Interface;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GraduationProjectService.Services
{
    public class SubProductService : ISubProductService
    {
        private readonly ISubProductRepository _subProductRepository;

        public SubProductService(ISubProductRepository subProductRepository)
        {
            _subProductRepository = subProductRepository;
        }

        public async Task<List<SubProduct>> ListByMainProductAsync(int mainProductId)
        {
            return await _subProductRepository.ListByMainProductAsync(mainProductId);
        }

        public async Task AddAsync(SubProduct subProduct)
        {
            await _subProductRepository.AddAsync(subProduct);
        }

        public async Task EditAsync(SubProduct subProduct)
        {
            await _subProductRepository.EditAsync(subProduct);
        }
    }
}