namespace SV22T1020613.Models.Sales
{
    public class RevenueStatisticItem
    {
        public DateTime DateValue { get; set; }
        public string Label { get; set; } = string.Empty;
        public decimal Revenue { get; set; }
        public int OrderCount { get; set; }
    }

    public class RevenueReportInfo
    {
        public string Mode { get; set; } = "day";
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public List<RevenueStatisticItem> Items { get; set; } = new List<RevenueStatisticItem>();
        public decimal TotalRevenue => Items.Sum(x => x.Revenue);
    }
}
