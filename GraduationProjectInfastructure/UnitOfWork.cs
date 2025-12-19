using GraduationProjectDomain.Entity;
using GraduationProjectInfastructure.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProjectInfastructure
{
    public class UnitOfWork: IUnitOfWork   //, System.IDisposable
    {
       // private bool disposed = false;

        private readonly HandToHandContext _context;
      
        public UnitOfWork(HandToHandContext context)
        {
            _context = context;
        }
        /* public void Save()
         {
             try
             {
                 _context.SaveChanges();

             }
             catch (Exception ex)
             {

                 throw;
             }
         }*/

        /*public async Task SaveChangesAsync()
        {
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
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
        }*/
        public int SaveChanges()
        {
            return _context.SaveChanges();
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

    }
}
