using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020613.BusinessLayers;
using SV22T1020613.Admin.Models;
using SV22T1020613.Models.Sales;
using System.Diagnostics;


namespace SV22T1020613.Admin.Controllers
{
   // [Authorize]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var dashboardData = await DashboardDataService.GetDashboardAsync();
            return View(dashboardData);
        }

        public async Task<IActionResult> Revenue(string mode = "day", string fromDate = "", string toDate = "")
        {
            mode = string.Equals(mode, "month", StringComparison.OrdinalIgnoreCase) ? "month" : "day";

            var today = DateTime.Today;
            var defaultFrom = mode == "day"
                ? today.AddDays(-29)
                : new DateTime(today.Year, today.Month, 1).AddMonths(-5);

            var from = ParseDate(fromDate) ?? defaultFrom;
            var to = ParseDate(toDate) ?? today;

            if (from > to)
            {
                (from, to) = (to, from);
            }

            var items = mode == "month"
                ? await DashboardDataService.GetRevenueByMonthAsync(from, to)
                : await DashboardDataService.GetRevenueByDayAsync(from, to);

            var model = new RevenueReportInfo
            {
                Mode = mode,
                FromDate = from,
                ToDate = to,
                Items = items
            };

            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        private DateTime? ParseDate(string dateValue)
        {
            if (string.IsNullOrWhiteSpace(dateValue))
                return null;

            if (DateTime.TryParse(dateValue, out var result))
                return result.Date;

            return null;
        }
    }
}
