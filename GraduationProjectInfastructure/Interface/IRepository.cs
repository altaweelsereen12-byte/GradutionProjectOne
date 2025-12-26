using System.Linq.Expressions;

namespace GraduationProjectInfastructure.Interface
{
    public interface IRepository<T> where T : class
    {
        // Query base
        IQueryable<T> Query(bool tracking = false);

        // Create
        void Add(T entity);
        Task AddAsync(T entity);
        void AddRange(IEnumerable<T> entities);

        // Update
        void Update(T entity);
        void Update(IEnumerable<T> entities);

        // Delete
        void Delete(T entity);
        void Delete(IEnumerable<T> entities);
        void Delete(Expression<Func<T, bool>> predicate);

        // Tracking
        void Attach(T entity);
        void Attach(List<T> entities);
        void ClearLocal();
        Task<bool> Any(Expression<Func<T, bool>> predicate);

    }
}
