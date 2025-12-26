using GraduationProjectDomain.Entity;
using GraduationProjectInfastructure.Interface;

namespace GraduationProjectInfastructure
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly HandToHandContext _context;

        public UnitOfWork(HandToHandContext context)
        {
            _context = context;
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public int SaveChanges()
        {
            return _context.SaveChanges();
        }
    }
}
