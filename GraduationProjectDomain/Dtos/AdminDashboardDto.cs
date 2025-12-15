using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProjectDomain.Dtos
{
    public class AdminDashboardDto
    {
        public int TodayOrderedProductsCount { get; set; }

        public int PendingOrders { get; set; }
        public int ProcessingOrders { get; set; }
        public int ShippedOrders { get; set; }
        public int DeliveredOrders { get; set; }
        public int CancelledOrders { get; set; }

        public int TotalOrdersToday { get; set; }
    }

    public class AdminDashboardExtendedDto
    {
        public int UsersToday { get; set; }
        public int AdminsCount { get; set; }

        public List<MonthlySalesDto> MonthlySales { get; set; } = new();
        public List<TopProductDto> TopProducts { get; set; } = new();
    }

    public class MonthlySalesDto
    {
        public int Day { get; set; }
        public decimal TotalSales { get; set; }
    }

    public class TopProductDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = null!;
        public int TotalQuantity { get; set; }
    }

}
