using GraduationProjectDomain.Entity;
using GraduationProjectInfastructure.Interface;
//using GraduationProjectDomain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProjectInfastructure
{
    public class UnitOfWork: IUnitOfWork , System.IDisposable
    {
        private bool disposed = false;

        private readonly HandToHandContext _context;
      
        public UnitOfWork(HandToHandContext context)
        {
            _context = context;
        }
        public int SaveChanges()
{
    try
    {
        return _context.SaveChanges();
    }
    catch (Exception)
    {
        throw;
    }
}

    
        public async Task<int> SaveChangesAsync()
{
    try
    {
        return await _context.SaveChangesAsync();
    }
    catch (Exception)
    {
        throw;
    }
}

        protected virtual void Dispose(bool disposing)
        {
            if (!this.disposed)
            {
                if (disposing)
                {
                    _context.Dispose();
                }
            }
            this.disposed = true;
        }

        public void Dispose()
        {
            Dispose(true);
            System.GC.SuppressFinalize(this);
        }
    }
}
