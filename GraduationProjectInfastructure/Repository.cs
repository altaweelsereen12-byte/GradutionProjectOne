using GraduationProjectDomain.Entity;
using GraduationProjectInfastructure.Interface;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GraduationProjectInfastructure
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly HandToHandContext _context;
        protected readonly DbSet<T> _dbSet;

        public Repository(HandToHandContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        // Query
        public IQueryable<T> Query(bool tracking = false)
        {
            return tracking ? _dbSet : _dbSet.AsNoTracking();
        }

        // Create
        public void Add(T entity) => _dbSet.Add(entity);

        public async Task AddAsync(T entity) => await _dbSet.AddAsync(entity);

        public void AddRange(IEnumerable<T> entities) => _dbSet.AddRange(entities);

        // Update
        public void Update(T entity) => _dbSet.Update(entity);

        public void Update(IEnumerable<T> entities) => _dbSet.UpdateRange(entities);

        // Delete
        public void Delete(T entity) => _dbSet.Remove(entity);

        public void Delete(IEnumerable<T> entities) => _dbSet.RemoveRange(entities);

        public void Delete(Expression<Func<T, bool>> predicate)
        {
            var entities = _dbSet.Where(predicate).ToList();
            _dbSet.RemoveRange(entities);
        }

        // Tracking
        public void Attach(T entity) => _dbSet.Attach(entity);

        public void Attach(List<T> entities) => _dbSet.AttachRange(entities);

        public void ClearLocal()
        {
            foreach (var entry in _context.ChangeTracker.Entries<T>())
                entry.State = EntityState.Detached;
        }

        // Any
        public async Task<bool> Any(Expression<Func<T, bool>> predicate)
        {
            return await _dbSet.AsNoTracking().AnyAsync(predicate);
        }
    }
}
