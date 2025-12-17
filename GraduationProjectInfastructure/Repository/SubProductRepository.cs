using GraduationProjectDomain.Entity;
using GraduationProjectInfrastructure.Interface;
using GraduationProjectInfrastructure;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GraduationProjectInfrastructure.Repository
{
    public class SubProductRepository : ISubProductRepository
    {
        private readonly HandToHandContext _context;

        public SubProductRepository(HandToHandContext context)
        {
            _context = context;
        }

        public async Task<List<SubProduct>> ListByMainProductAsync(int mainProductId)
        {
            return await _context.SubProducts
                .Where(sp => sp.MainProductId == mainProductId)
                .ToListAsync();
        }

        public async Task AddAsync(SubProduct subProduct)
        {
            await _context.SubProducts.AddAsync(subProduct);
            await _context.SaveChangesAsync();
        }

        public async Task EditAsync(SubProduct subProduct)
        {
            _context.SubProducts.Update(subProduct);
            await _context.SaveChangesAsync();
        }
    }
}
