using Dapper;
using Microsoft.Data.SqlClient;
using SV22T1020613.DataLayers.Interfaces;
using SV22T1020613.Models.Security;
using System.Data;

namespace SV22T1020613.DataLayers.SQLServer
{
    public class SecurityRepository : ISecurityRepository
    {
        private readonly string connectionString;

        public SecurityRepository(string connectionString)
        {
            this.connectionString = connectionString;
        }

        private IDbConnection OpenConnection()
        {
            IDbConnection connection = new SqlConnection(connectionString);
            connection.Open();
            return connection;
        }

        public async Task<UserAccount?> EmployeeAuthorizeAsync(string userName, string password)
        {
            using var connection = OpenConnection();

            var sql = @"
                SELECT TOP (1)
                    CAST(EmployeeID AS varchar(20)) AS UserId,
                    Email AS UserName,
                    FullName AS DisplayName,
                    Email,
                    Photo,
                    RoleNames
                FROM Employees
                WHERE Email = @userName
                  AND [Password] = @password
                  AND IsWorking = 1;
            ";

            return await connection.QueryFirstOrDefaultAsync<UserAccount>(sql, new { userName, password });
        }

        public async Task<UserAccount?> CustomerAuthorizeAsync(string userName, string password)
        {
            using var connection = OpenConnection();

            var sql = @"
                SELECT TOP (1)
                    CAST(CustomerID AS varchar(20)) AS UserId,
                    Email AS UserName,
                    CustomerName AS DisplayName,
                    Email,
                    '' AS Photo,
                    '' AS RoleNames
                FROM Customers
                WHERE Email = @userName
                  AND [Password] = @password
                  AND IsLocked = 0;
            ";

            return await connection.QueryFirstOrDefaultAsync<UserAccount>(sql, new { userName, password });
        }
    }
}

