using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProjectDomain
{
    public enum RoleEnum
    {
        SuperAdmin=1,
        ProductOwner=2// تاجر 
    }
    public enum OrderStatus
    {
        Pending = 1,
        Processing = 2,
        Shipped = 3,
        Delivered = 4,
        Cancelled = 5,
        ProductDeliveredWaitingServiceDone=6
    }

}
