using SV22T1020613.DataLayers.Interfaces;
using SV22T1020613.DataLayers.SQLServer;
using SV22T1020613.Models.Catalog;

namespace SV22T1020613.BusinessLayers
{
    public static class ProductDataService
    {
        private static readonly IProductReadRepository productReadDB;

        static ProductDataService()
        {
            productReadDB = new ProductReadRepository(Configuration.ConnectionString);
        }

        public static List<Product> ListProducts()
        {
            return productReadDB.ListProducts();
        }

        public static Product? GetProduct(int productId)
        {
            return productReadDB.GetProduct(productId);
        }
    }
}
