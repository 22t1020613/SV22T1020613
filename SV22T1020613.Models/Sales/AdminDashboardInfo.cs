namespace SV22T1020613.Models.Sales
{
    public class AdminDashboardInfo
    {
        public decimal RevenueToday { get; set; }
        public int OrderCount { get; set; }
        public int CustomerCount { get; set; }
        public int ProductCount { get; set; }
        public List<DashboardTopProductItem> TopProducts { get; set; } = new List<DashboardTopProductItem>();
        public List<DashboardPendingOrderItem> PendingOrders { get; set; } = new List<DashboardPendingOrderItem>();
        public List<DashboardRevenueMonthItem> RevenueByMonths { get; set; } = new List<DashboardRevenueMonthItem>();
    }

    public class DashboardTopProductItem
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int SoldQuantity { get; set; }
    }

    public class DashboardPendingOrderItem
    {
        public int OrderID { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public DateTime OrderTime { get; set; }
        public decimal SumOfPrice { get; set; }
        public OrderStatusEnum Status { get; set; }
    }

    public class DashboardRevenueMonthItem
    {
        public string Label { get; set; } = string.Empty;
        public decimal Revenue { get; set; }
    }
}
