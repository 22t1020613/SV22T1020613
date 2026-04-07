using Dapper;
using Microsoft.Data.SqlClient;
using SV22T1020613.DataLayers.Interfaces;
using SV22T1020613.Models.Catalog;
using System.Data;

namespace SV22T1020613.DataLayers.SQLServer
{
    public class ProductReadRepository : IProductReadRepository
    {
        private readonly string connectionString;

        public ProductReadRepository(string connectionString)
        {
            this.connectionString = connectionString;
        }

        private IDbConnection OpenConnection()
        {
            IDbConnection connection = new SqlConnection(connectionString);
            connection.Open();
            return connection;
        }

        public List<Product> ListProducts()
        {
            using var connection = OpenConnection();
            string sql = "SELECT * FROM Products ORDER BY ProductName";
            return connection.Query<Product>(sql).ToList();
        }

        public Product? GetProduct(int productId)
        {
            using var connection = OpenConnection();
            string sql = "SELECT * FROM Products WHERE ProductID=@ProductID";
            return connection.QueryFirstOrDefault<Product>(sql, new { ProductID = productId });
        }
    }
}

