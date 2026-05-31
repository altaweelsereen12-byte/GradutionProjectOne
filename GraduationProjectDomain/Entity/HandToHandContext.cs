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
        public virtual DbSet<Product> Products { get; set; }
        public virtual DbSet<VariantOption> VariantOptions { get; set; }
        public virtual DbSet<ProductVariant> ProductVariants { get; set; }
        public virtual DbSet<ProductOptionValue> ProductOptionValues { get; set; }
        public virtual DbSet<OptionValue> OptionValues { get; set; }
        public virtual DbSet<Option> Options { get; set; }
        public virtual DbSet<SubProduct> SubProducts { get; set; }
        public virtual DbSet<ProductImage>  ProductImages { get; set; }
        public virtual DbSet<Order>  Orders { get; set; }
        public virtual DbSet<OrderItem>   OrderItems { get; set; }
        public virtual DbSet<CartItem>    CartItems { get; set; }
        public virtual DbSet<Cart>    Carts { get; set; }
        public virtual DbSet<ProductComment> ProductComments { get; set; }
        public virtual DbSet<CommentReply> CommentReplies { get; set; }
        public virtual DbSet<CommentReaction> CommentReactions { get; set; }
        public virtual DbSet<ProductRating> ProductRatings { get; set; }
        public virtual DbSet<UserFavorite> UserFavorites { get; set; }
        public virtual DbSet<ServiceOffering> ServiceOfferings { get; set; }
        public virtual DbSet<ServiceRequest> ServiceRequests { get; set; }
        public DbSet<ServiceComment> ServiceComments { get; set; }
        public DbSet<ServiceCommentReaction> ServiceCommentReactions { get; set; }
        public DbSet<ServiceRating> ServiceRatings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        { 
            modelBuilder.Entity<MainProduct>() .HasQueryFilter(p => !p.IsDeleted);
            modelBuilder.Entity<SubProduct>() .HasQueryFilter(p => !p.IsDeleted);
            modelBuilder.Entity<Option>() .HasQueryFilter(p => !p.IsDeleted);
            modelBuilder.Entity<OptionValue>() .HasQueryFilter(p => !p.IsDeleted);
        }
    }
}

