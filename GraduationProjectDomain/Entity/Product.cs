using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProjectDomain.Entity
{

    public class Product
    {
        public int Id { get; set; }

        [Required]
        public int AdminId { get; set; }
        public Admin Admin { get; set; } = null!;

        [Required, MaxLength(200)]
        public string Name { get; set; } = null!;

        public string? Description { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal BasePrice { get; set; }
        public SubProduct SubProduct { get; set; }
        public int SubProductId { get; set; }
        public bool IsDeleted { get; set; }=false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Concurrency token

        public ICollection<ProductOptionValue> ProductOptionValues { get; set; } = new List<ProductOptionValue>();
        public ICollection<ProductVariant> Variants { get; set; } = new List<ProductVariant>();
        public ICollection<ProductImage> ProductImages { get; set; } = new List<ProductImage>();
    }
}
