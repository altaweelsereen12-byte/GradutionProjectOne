using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProjectDomain.Entity
{
    public class Option
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = null!;
        public bool IsDeleted { get; set; } = false;

        public ICollection<OptionValue> Values { get; set; } = new List<OptionValue>();
    }
}
