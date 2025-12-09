using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProjectDomain.Entity
{
    public class VariantOption
    {
        public int Id { get; set; }

        public int VariantId { get; set; }
        public ProductVariant Variant { get; set; } = null!;

        public int OptionValueId { get; set; }
        public OptionValue OptionValue { get; set; } = null!;
    }
}
