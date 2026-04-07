using SV22T1020613.DataLayers.Interfaces;
using SV22T1020613.DataLayers.SQLServer;
using SV22T1020613.Models.Sales;

namespace SV22T1020613.BusinessLayers
{
    public static class DashboardDataService
    {
        private static readonly IDashboardRepository dashboardDB;

        static DashboardDataService()
        {
            dashboardDB = new DashboardRepository(Configuration.ConnectionString);
        }

        public static async Task<AdminDashboardInfo> GetDashboardAsync()
        {
            return await dashboardDB.GetDashboardAsync();
        }

        public static async Task<List<RevenueStatisticItem>> GetRevenueByDayAsync(DateTime fromDate, DateTime toDate)
        {
            return await dashboardDB.GetRevenueByDayAsync(fromDate, toDate);
        }

        public static async Task<List<RevenueStatisticItem>> GetRevenueByMonthAsync(DateTime fromDate, DateTime toDate)
        {
            return await dashboardDB.GetRevenueByMonthAsync(fromDate, toDate);
        }
    }
}
