using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProjectDomain.Entity
{
    public class OptionValue
    {
        public int Id { get; set; }

        [Required]
        public int OptionId { get; set; }
        public Option Option { get; set; } = null!;

        [Required, MaxLength(100)]
        public string Value { get; set; } = null!;
        public bool IsDeleted { get; set; } = false;

    }
}
