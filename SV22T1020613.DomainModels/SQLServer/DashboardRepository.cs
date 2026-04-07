using Dapper;
using Microsoft.Data.SqlClient;
using SV22T1020613.DataLayers.Interfaces;
using SV22T1020613.Models.Sales;
using System.Data;

namespace SV22T1020613.DataLayers.SQLServer
{
    public class DashboardRepository : IDashboardRepository
    {
        private readonly string connectionString;

        public DashboardRepository(string connectionString)
        {
            this.connectionString = connectionString;
        }

        private IDbConnection OpenConnection()
        {
            IDbConnection connection = new SqlConnection(connectionString);
            connection.Open();
            return connection;
        }

        public async Task<AdminDashboardInfo> GetDashboardAsync()
        {
            using var connection = OpenConnection();

            var dashboard = new AdminDashboardInfo();

            var summarySql = @"
SELECT ISNULL(SUM(d.Quantity * d.SalePrice), 0)
FROM Orders o
LEFT JOIN OrderDetails d ON o.OrderID = d.OrderID
WHERE CAST(o.OrderTime AS date) = CAST(GETDATE() AS date)
  AND o.Status NOT IN (-1, -2);

SELECT COUNT(*) FROM Orders;
SELECT COUNT(*) FROM Customers;
SELECT COUNT(*) FROM Products;";

            using (var multi = await connection.QueryMultipleAsync(summarySql))
            {
                dashboard.RevenueToday = multi.ReadFirstOrDefault<decimal>();
                dashboard.OrderCount = multi.ReadFirstOrDefault<int>();
                dashboard.CustomerCount = multi.ReadFirstOrDefault<int>();
                dashboard.ProductCount = multi.ReadFirstOrDefault<int>();
            }

            var topProductsSql = @"
SELECT TOP 4
    p.ProductID,
    p.ProductName,
    SUM(d.Quantity) AS SoldQuantity
FROM OrderDetails d
INNER JOIN Products p ON d.ProductID = p.ProductID
INNER JOIN Orders o ON d.OrderID = o.OrderID
WHERE o.Status NOT IN (-1, -2)
GROUP BY p.ProductID, p.ProductName
ORDER BY SUM(d.Quantity) DESC, p.ProductName ASC;";

            dashboard.TopProducts = (await connection.QueryAsync<DashboardTopProductItem>(topProductsSql)).ToList();

            var pendingOrdersSql = @"
SELECT TOP 3
    o.OrderID,
    ISNULL(c.CustomerName, N'Khach le') AS CustomerName,
    o.OrderTime,
    ISNULL(SUM(d.Quantity * d.SalePrice), 0) AS SumOfPrice,
    o.Status
FROM Orders o
LEFT JOIN Customers c ON o.CustomerID = c.CustomerID
LEFT JOIN OrderDetails d ON o.OrderID = d.OrderID
WHERE o.Status IN (1, 2)
GROUP BY o.OrderID, c.CustomerName, o.OrderTime, o.Status
ORDER BY o.OrderTime DESC;";

            dashboard.PendingOrders = (await connection.QueryAsync<DashboardPendingOrderItem>(pendingOrdersSql)).ToList();

            var monthlyRevenueSql = @"
WITH LastMonths AS
(
    SELECT 0 AS n
    UNION ALL SELECT 1
    UNION ALL SELECT 2
    UNION ALL SELECT 3
    UNION ALL SELECT 4
    UNION ALL SELECT 5
)
SELECT
    FORMAT(DATEADD(MONTH, -lm.n, GETDATE()), N'M/yyyy') AS Label,
    ISNULL(SUM(d.Quantity * d.SalePrice), 0) AS Revenue,
    lm.n
FROM LastMonths lm
LEFT JOIN Orders o
    ON YEAR(o.OrderTime) = YEAR(DATEADD(MONTH, -lm.n, GETDATE()))
   AND MONTH(o.OrderTime) = MONTH(DATEADD(MONTH, -lm.n, GETDATE()))
   AND o.Status NOT IN (-1, -2)
LEFT JOIN OrderDetails d ON o.OrderID = d.OrderID
GROUP BY lm.n
ORDER BY lm.n DESC;";

            dashboard.RevenueByMonths = (await connection.QueryAsync<DashboardRevenueMonthItem>(monthlyRevenueSql)).ToList();

            return dashboard;
        }

        public async Task<List<RevenueStatisticItem>> GetRevenueByDayAsync(DateTime fromDate, DateTime toDate)
        {
            using var connection = OpenConnection();

            var sql = @"
;WITH Days AS
(
    SELECT CAST(@fromDate AS date) AS DateValue
    UNION ALL
    SELECT DATEADD(DAY, 1, DateValue)
    FROM Days
    WHERE DateValue < CAST(@toDate AS date)
)
SELECT
    d.DateValue,
    FORMAT(d.DateValue, 'dd/MM/yyyy') AS Label,
    ISNULL(SUM(od.Quantity * od.SalePrice), 0) AS Revenue,
    COUNT(DISTINCT o.OrderID) AS OrderCount
FROM Days d
LEFT JOIN Orders o
    ON CAST(o.OrderTime AS date) = d.DateValue
   AND o.Status NOT IN (-1, -2)
LEFT JOIN OrderDetails od ON o.OrderID = od.OrderID
GROUP BY d.DateValue
ORDER BY d.DateValue
OPTION (MAXRECURSION 4000);";

            return (await connection.QueryAsync<RevenueStatisticItem>(sql, new
            {
                fromDate = fromDate.Date,
                toDate = toDate.Date
            })).ToList();
        }

        public async Task<List<RevenueStatisticItem>> GetRevenueByMonthAsync(DateTime fromDate, DateTime toDate)
        {
            using var connection = OpenConnection();

            var fromMonth = new DateTime(fromDate.Year, fromDate.Month, 1);
            var toMonth = new DateTime(toDate.Year, toDate.Month, 1);

            var sql = @"
;WITH Months AS
(
    SELECT CAST(@fromMonth AS date) AS MonthValue
    UNION ALL
    SELECT DATEADD(MONTH, 1, MonthValue)
    FROM Months
    WHERE MonthValue < CAST(@toMonth AS date)
)
SELECT
    m.MonthValue AS DateValue,
    FORMAT(m.MonthValue, 'MM/yyyy') AS Label,
    ISNULL(SUM(od.Quantity * od.SalePrice), 0) AS Revenue,
    COUNT(DISTINCT o.OrderID) AS OrderCount
FROM Months m
LEFT JOIN Orders o
    ON YEAR(o.OrderTime) = YEAR(m.MonthValue)
   AND MONTH(o.OrderTime) = MONTH(m.MonthValue)
   AND o.Status NOT IN (-1, -2)
LEFT JOIN OrderDetails od ON o.OrderID = od.OrderID
GROUP BY m.MonthValue
ORDER BY m.MonthValue
OPTION (MAXRECURSION 4000);";

            return (await connection.QueryAsync<RevenueStatisticItem>(sql, new
            {
                fromMonth,
                toMonth
            })).ToList();
        }
    }
}

