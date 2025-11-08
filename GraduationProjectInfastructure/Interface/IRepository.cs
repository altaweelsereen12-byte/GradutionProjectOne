using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProjectInfastructure.Interface
{

    public interface IRepository<T> where T : class
    {
        IQueryable<T> Query(bool tracking = false);
        void Add(T entity);
        Task AddAsync(T entity);
        void AddRange(IEnumerable<T> entities);

        // Update
        void Update(T entity);
        void Update(IEnumerable<T> entities);
        void Update(T entity, List<object>? otherEntities = null);

        // Delete
        void Delete(T entity);
        void Delete(IEnumerable<T> entities);
        void Delete(Expression<Func<T, bool>> predicate);

        // Attach / Tracking
        void Attach(T entity);
        void Attach(List<T> entities);
        void ClearLocal();

        // Save changes
        void Save();
        Task SaveAsync();

        // Read / Query
        Task<IEnumerable<T>> ListAsync(Expression<Func<T, bool>>? predicate = null);
        IEnumerable<T> List(Expression<Func<T, bool>>? predicate = null);
        Task<IEnumerable<T>> ListWithTraking(Expression<Func<T, bool>>? predicate = null, bool tracking = false);

        Task<IEnumerable<T>> List(Expression<Func<T, bool>>? predicate = null, params Expression<Func<T, object>>[] includeProperties);
        Task<IEnumerable<T>> List(Expression<Func<T, bool>>? predicate = null, params string[] includeProperties);

        IQueryable<T> ListAsIQueryable(Expression<Func<T, bool>>? predicate = null, params string[] includeProperties);

        Task<bool> Any(Expression<Func<T, bool>> predicate);

        Task<T> GetBy(Expression<Func<T, bool>> predicate, bool withTracking = false, params Expression<Func<T, object>>[] includeProperties);
        Task<T> GetBy(Expression<Func<T, bool>> predicate, Func<IQueryable<T>, IOrderedQueryable<T>> orderBy, bool withTracking = false, params Expression<Func<T, object>>[] includeProperties);

        T GetById(int id, bool withTracking = false, params Expression<Func<T, object>>[] includeProperties);
        T GetById(int id, bool withTracking = false, string[]? includeProperties = null);

        T GetById(Guid id, bool withTracking = false, string[]? includeProperties = null);
        Task<T> GetByIdAsync(Guid id, bool withTracking = false, string[]? includeProperties = null);
        Task<T> GetByIdAsync(int id, bool withTracking = false, string[]? includeProperties = null);

        Task LoadEntities(Expression<Func<T, bool>>? predicate = null, params string[] includeProperties);

        Func<IQueryable<T>, IOrderedQueryable<T>> GetOrderBy(string orderColumn, string orderType);

        int Max(Expression<Func<T, bool>> predicateWhere, Expression<Func<T, int>> predicateMax);
        Task<decimal> MaxValue(Expression<Func<T, bool>> predicateWhere, Expression<Func<T, decimal>> predicateMax);

        Task<bool> CanConnectAsync();

    }
}


  

