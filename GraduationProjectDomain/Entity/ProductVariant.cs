using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProjectDomain.Entity
{
   
        public class ProductVariant
        {
            public int Id { get; set; }

            public int ProductId { get; set; }
            public Product Product { get; set; } = null!;

            [MaxLength(100)]
            public string? SKU { get; set; }

            [Column(TypeName = "decimal(10,2)")]
            public decimal Price { get; set; }

            public int Quantity { get; set; }

            [MaxLength(100)]
            public string? Barcode { get; set; }

            [MaxLength(300)]
            public string? ImageUrl { get; set; }

            public DateTime CreatedAt { get; set; } = DateTime.UtcNow;


            public ICollection<VariantOption> VariantOptions { get; set; } = new List<VariantOption>();
        }
    

}
