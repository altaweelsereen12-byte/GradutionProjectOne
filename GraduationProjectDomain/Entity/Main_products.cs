using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProjectDomain.Entity
{
    public class MainProduct
    {
        public int Id { get; set; }

        public string ?Name { get; set; } = null!;

        public string? Description { get; set; } = null!;

        public DateTime CreatedDate { get; set; }
        public string ?ImageUrl { get; set; }

        public string? CreatedBy { get; set; }
        public bool IsDeleted { get; set; } = false;
        //public bool IsDonation { get; set; } = false;


        public ICollection<SubProduct>  SubProducts { get; set; } = new List<SubProduct>();


    }
}
