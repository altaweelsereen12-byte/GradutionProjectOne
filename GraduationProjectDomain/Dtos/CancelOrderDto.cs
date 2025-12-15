using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProjectDomain.Dtos
{
    public class CancelOrderDto
    {
        public long OrderId { get; set; }
        public string Reason { get; set; }
    }
}
