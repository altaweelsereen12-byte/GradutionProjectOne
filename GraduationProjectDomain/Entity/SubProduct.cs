using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProjectDomain.Entity
{
    public class SubProduct
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsDeleted { get; set; }
        public int MainProductId { get; set; }

        public string? Name { get; set; } = null!;

        public string? Description { get; set; } = null!;

        public DateTime CreatedDate { get; set; }

        public MainProduct MainProduct { get; set; }    
        public string? CreatedBy { get; set; }

    }
}
