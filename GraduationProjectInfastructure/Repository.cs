using GraduationProjectDomain.Entity;
using GraduationProjectInfastructure.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Linq.Expressions;
namespace GraduationProjectInfastructure
{
        public class Repository<T> : IRepository<T> where T : class
        {
            protected readonly IUnitOfWork _unitOfWork;
            protected readonly HandToHandContext _context;
            private readonly DbSet<T> _dbSet;

            public Repository(IUnitOfWork unitOfWork, HandToHandContext context)
            {
                _unitOfWork = unitOfWork;
                _context = context;
                _dbSet = context.Set<T>();
            }

            public IQueryable<T> Query(bool tracking = false)
            {
                return tracking ? _dbSet.AsQueryable() : _dbSet.AsNoTracking();
            }

        public async Task AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
            await SaveAsync();
        }

        public void Add(T entity)
        {
            _dbSet.Add(entity);
            Save();
        }

        public void AddRange(IEnumerable<T> entities)
        {
            _dbSet.AddRange(entities);
            Save();
        }

        public void Update(T entity)
        {
            _dbSet.Update(entity);
            Save();
        }
        public void Update(T entity, List<object>? otherEntities = null)
        {
            _dbSet.Update(entity);
            Save();
        }

        public void Update(IEnumerable<T> entities)
        {
            _dbSet.UpdateRange(entities);
            Save();
        }

        public void Delete(T entity)
        {
            _dbSet.Remove(entity);
            Save();
        }

        public void Delete(IEnumerable<T> entities)
        {
            _dbSet.RemoveRange(entities);
            Save();
        }

        public void Delete(Expression<Func<T, bool>> predicate)
        {
            var entities = _dbSet.Where(predicate).ToList();
            _dbSet.RemoveRange(entities);
            Save();
        }

        public void Save()
        {
            _context.SaveChanges();
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
        public void Attach(T entity) => _dbSet.Attach(entity);

            public void Attach(List<T> entities) => _dbSet.AttachRange(entities);

            public void ClearLocal()
            {
                foreach (var entry in _context.ChangeTracker.Entries<T>())
                    entry.State = EntityState.Detached;
            }

            public async Task<IEnumerable<T>> ListAsync(Expression<Func<T, bool>>? predicate = null)
            {
                if (predicate == null)
                    return await _dbSet.AsNoTracking().ToListAsync();
                return await _dbSet.AsNoTracking().Where(predicate).ToListAsync();
            }

            public IEnumerable<T> List(Expression<Func<T, bool>>? predicate = null)
            {
                return predicate == null ? _dbSet.AsNoTracking().ToList() : _dbSet.AsNoTracking().Where(predicate).ToList();
            }

            public async Task<IEnumerable<T>> ListWithTraking(Expression<Func<T, bool>>? predicate = null, bool tracking = false)
            {
                var query = Query(tracking);
                if (predicate != null)
                    query = query.Where(predicate);
                return await query.ToListAsync();
            }

            public async Task<IEnumerable<T>> List(Expression<Func<T, bool>>? predicate = null, params Expression<Func<T, object>>[] includeProperties)
            {
                var query = _dbSet.AsNoTracking().AsQueryable();
                foreach (var include in includeProperties)
                    query = query.Include(include);
                if (predicate != null)
                    query = query.Where(predicate);
                return await query.ToListAsync();
            }

            public async Task<IEnumerable<T>> List(Expression<Func<T, bool>>? predicate = null, params string[] includeProperties)
            {
                var query = _dbSet.AsNoTracking().AsQueryable();
                foreach (var include in includeProperties)
                    query = query.Include(include);
                if (predicate != null)
                    query = query.Where(predicate);
                return await query.ToListAsync();
            }

            public IQueryable<T> ListAsIQueryable(Expression<Func<T, bool>>? predicate = null, params string[] includeProperties)
            {
                var query = _dbSet.AsNoTracking().AsQueryable();
                foreach (var include in includeProperties)
                    query = query.Include(include);
                if (predicate != null)
                    query = query.Where(predicate);
                return query;
            }

            public async Task<bool> Any(Expression<Func<T, bool>> predicate) => await _dbSet.AnyAsync(predicate);

            public async Task<T> GetBy(Expression<Func<T, bool>> predicate, bool withTracking = false, params Expression<Func<T, object>>[] includeProperties)
            {
                var query = Query(withTracking);
                foreach (var include in includeProperties)
                    query = query.Include(include);
                return await query.FirstOrDefaultAsync(predicate);
            }

            public async Task<T> GetBy(Expression<Func<T, bool>> predicate, Func<IQueryable<T>, IOrderedQueryable<T>> orderBy, bool withTracking = false, params Expression<Func<T, object>>[] includeProperties)
            {
                var query = Query(withTracking);
                foreach (var include in includeProperties)
                    query = query.Include(include);
                query = orderBy(query);
                return await query.FirstOrDefaultAsync(predicate);
            }

            public T GetById(int id, bool withTracking = false, params Expression<Func<T, object>>[] includeProperties)
            {
                var query = Query(withTracking);
                foreach (var include in includeProperties)
                    query = query.Include(include);
                return query.FirstOrDefault(e => EF.Property<int>(e, "Id") == id)!;
            }

            public T GetById(int id, bool withTracking = false, string[]? includeProperties = null)
            {
                var query = Query(withTracking);
                if (includeProperties != null)
                    foreach (var include in includeProperties)
                        query = query.Include(include);
                return query.FirstOrDefault(e => EF.Property<int>(e, "Id") == id)!;
            }

            public T GetById(Guid id, bool withTracking = false, string[]? includeProperties = null)
            {
                var query = Query(withTracking);
                if (includeProperties != null)
                    foreach (var include in includeProperties)
                        query = query.Include(include);
                return query.FirstOrDefault(e => EF.Property<Guid>(e, "Id") == id)!;
            }

            public async Task<T> GetByIdAsync(Guid id, bool withTracking = false, string[]? includeProperties = null)
            {
                var query = Query(withTracking);
                if (includeProperties != null)
                    foreach (var include in includeProperties)
                        query = query.Include(include);
                return await query.FirstOrDefaultAsync(e => EF.Property<Guid>(e, "Id") == id)!;
            }

            public async Task<T> GetByIdAsync(int id, bool withTracking = false, string[]? includeProperties = null)
            {
                var query = Query(withTracking);
                if (includeProperties != null)
                    foreach (var include in includeProperties)
                        query = query.Include(include);
                return await query.FirstOrDefaultAsync(e => EF.Property<int>(e, "Id") == id)!;
            }

            public async Task LoadEntities(Expression<Func<T, bool>>? predicate = null, params string[] includeProperties)
            {
                var query = _dbSet.AsQueryable();
                if (predicate != null)
                    query = query.Where(predicate);
                foreach (var include in includeProperties)
                    query = query.Include(include);
                await query.ToListAsync();
            }

            public Func<IQueryable<T>, IOrderedQueryable<T>> GetOrderBy(string orderColumn, string orderType)
            {
                return query =>
                {
                    var param = Expression.Parameter(typeof(T), "x");
                    var property = Expression.Property(param, orderColumn);
                    var lambda = Expression.Lambda(property, param);

                    string methodName = orderType.ToLower() == "desc" ? "OrderByDescending" : "OrderBy";
                    var method = typeof(Queryable).GetMethods().First(
                        m => m.Name == methodName && m.GetParameters().Length == 2);
                    var genericMethod = method.MakeGenericMethod(typeof(T), property.Type);
                    return (IOrderedQueryable<T>)genericMethod.Invoke(null, new object[] { query, lambda })!;
                };
            }

            public int Max(System.Linq.Expressions.Expression<Func<T, bool>> predicateWhere, Expression<Func<T, int>> predicateMax)
            {
                return _dbSet.Where(predicateWhere).Max(predicateMax);
            }

            public async Task<decimal> MaxValue(Expression<Func<T, bool>> predicateWhere, Expression<Func<T, decimal>> predicateMax)
            {
                return await _dbSet.Where(predicateWhere).MaxAsync(predicateMax);
            }

            public async Task<bool> CanConnectAsync()
            {
                try
                {
                    return await _context.Database.CanConnectAsync();
                }
                catch
                {
                    return false;
                }
            }
        }
    }




