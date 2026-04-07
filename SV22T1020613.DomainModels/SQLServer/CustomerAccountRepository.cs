using Dapper;
using Microsoft.Data.SqlClient;
using SV22T1020613.DataLayers.Interfaces;
using SV22T1020613.Models.Partner;
using System.Data;

namespace SV22T1020613.DataLayers.SQLServer
{
    public class CustomerAccountRepository : ICustomerAccountRepository
    {
        private readonly string connectionString;

        public CustomerAccountRepository(string connectionString)
        {
            this.connectionString = connectionString;
        }

        private IDbConnection OpenConnection()
        {
            IDbConnection connection = new SqlConnection(connectionString);
            connection.Open();
            return connection;
        }

        public bool AddCustomer(string customerName, string email, string passwordHash)
        {
            using var connection = OpenConnection();
            string sql = @"
                INSERT INTO Customers
                (CustomerName, ContactName, Province, Address, Phone, Email, Password, IsLocked)
                VALUES (@CustomerName, @CustomerName, N'Hà Nội', '', '', @Email, @Password, 0)";

            int rows = connection.Execute(sql, new
            {
                CustomerName = customerName,
                Email = email,
                Password = passwordHash
            });

            return rows > 0;
        }

        public bool EmailExists(string email)
        {
            using var connection = OpenConnection();
            string sql = "SELECT COUNT(*) FROM Customers WHERE Email = @Email";
            int count = connection.ExecuteScalar<int>(sql, new { Email = email });
            return count > 0;
        }

        public Customer? Authorize(string email, string passwordHash)
        {
            using var connection = OpenConnection();
            string sql = @"SELECT * FROM Customers WHERE Email=@Email AND Password=@Password AND IsLocked=0";
            return connection.QueryFirstOrDefault<Customer>(sql, new { Email = email, Password = passwordHash });
        }

        public Customer? GetCustomer(int customerId)
        {
            using var connection = OpenConnection();
            string sql = "SELECT * FROM Customers WHERE CustomerID=@CustomerID";
            return connection.QueryFirstOrDefault<Customer>(sql, new { CustomerID = customerId });
        }

        public bool UpdateCustomer(Customer data)
        {
            using var connection = OpenConnection();
            string sql = @"
                UPDATE Customers
                SET CustomerName=@CustomerName, ContactName=@ContactName, Address=@Address, Phone=@Phone
                WHERE CustomerID=@CustomerID";
            int rows = connection.Execute(sql, data);
            return rows > 0;
        }

        public bool ChangePassword(int customerId, string passwordHash)
        {
            using var connection = OpenConnection();
            string sql = "UPDATE Customers SET Password=@Password WHERE CustomerID=@CustomerID";
            int rows = connection.Execute(sql, new { CustomerID = customerId, Password = passwordHash });
            return rows > 0;
        }

        public bool DeleteCustomer(int customerId)
        {
            using var connection = OpenConnection();
            string sql = "DELETE FROM Customers WHERE CustomerID=@CustomerID";
            int rows = connection.Execute(sql, new { CustomerID = customerId });
            return rows > 0;
        }

        public bool ResetPassword(string email, string passwordHash)
        {
            using var connection = OpenConnection();
            string sql = "UPDATE Customers SET Password=@Password WHERE Email=@Email";
            int rows = connection.Execute(sql, new { Email = email, Password = passwordHash });
            return rows > 0;
        }
    }
}

