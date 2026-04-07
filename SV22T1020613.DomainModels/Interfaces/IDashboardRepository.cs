using SV22T1020613.Models.Sales;

namespace SV22T1020613.DataLayers.Interfaces
{
    /// <summary>
    /// Định nghĩa các phép xử lý dữ liệu thống kê dashboard
    /// </summary>
    public interface IDashboardRepository
    {
        Task<AdminDashboardInfo> GetDashboardAsync();
        Task<List<RevenueStatisticItem>> GetRevenueByDayAsync(DateTime fromDate, DateTime toDate);
        Task<List<RevenueStatisticItem>> GetRevenueByMonthAsync(DateTime fromDate, DateTime toDate);
    }
}

