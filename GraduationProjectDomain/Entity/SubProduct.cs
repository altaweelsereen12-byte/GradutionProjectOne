using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProjectDomain.Entity
{
    [Table("SubProducts")]  // تأكد أن هذا الاسم مطابق تمامًا لقاعدة البيانات

    public class SubProduct
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string ?Description { get; set; }
        public bool IsDeleted { get; set; }
        public int MainProductId { get; set; }
        public DateTime CreatedDate { get; set; }
        public MainProduct MainProduct { get; set; }    
        public string? CreatedBy { get; set; }
        public string ?ImageUrl { get; set; }


    }
}
