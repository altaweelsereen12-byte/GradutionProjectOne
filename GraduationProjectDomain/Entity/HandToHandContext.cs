using Microsoft.EntityFrameworkCore;
using System.Configuration;


namespace GraduationProjectDomain.Entity
{
    public class HandToHandContext : DbContext
    {
        public HandToHandContext(DbContextOptions<HandToHandContext> options) : base(options)
        { }

        public virtual DbSet<Admin>  Admins { get; set; }
        public virtual DbSet<Role>   Roles { get; set; }
   
        public virtual DbSet<User>   Users { get; set; }

        public virtual DbSet<MainProduct> MainProducts { get; set; }
        public virtual DbSet<SubProduct> SubProductS { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
        }
    }
}

