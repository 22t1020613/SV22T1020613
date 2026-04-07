using SV22T1020613.Models.Catalog;

namespace SV22T1020613.DataLayers.Interfaces
{
    /// <summary>
    /// Định nghĩa các phép đọc dữ liệu mặt hàng đơn giản
    /// </summary>
    public interface IProductReadRepository
    {
        List<Product> ListProducts();
        Product? GetProduct(int productId);
    }
}

