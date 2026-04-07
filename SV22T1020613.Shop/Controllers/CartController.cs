using Microsoft.AspNetCore.Mvc;
using SV22T1020613.Models.Sales;
using SV22T1020613.Shop;
using SV22T1020613.BusinessLayers;
using System.Linq;
using System.Threading.Tasks;

namespace SV22T1020613.Shop.Controllers
{
    public class CartController : Controller
    {
        // XEM GIỎ HÀNG
        public IActionResult Index()
        {
            var cart = ShoppingCartHelper.GetCart(); // Trả về List<OrderDetailViewInfo>
            ViewBag.CartCount = ShoppingCartHelper.CartItemCount();
            return View(cart);
        }

        // THÊM VÀO GIỎ (AJAX POST)
        [HttpPost]
        public async Task<IActionResult> AddToCart(int productId, int quantity = 1)
        {
            if (quantity <= 0) quantity = 1;

            var product = await CatalogDataService.GetProductAsync(productId);
            if (product == null)
                return Json(new { success = false, message = "Sản phẩm không tồn tại" });

            ShoppingCartHelper.AddToCart(new OrderDetailViewInfo
            {
                ProductID = product.ProductID,
                ProductName = product.ProductName,
                Unit = product.Unit,
                Photo = product.Photo ?? "",
                SalePrice = product.Price,
                Quantity = quantity
            });

            return Json(new
            {
                success = true,
                message = $"Đã thêm \"{product.ProductName}\" vào giỏ hàng",
                cartCount = ShoppingCartHelper.CartItemCount()
            });
        }

        // CẬP NHẬT SỐ LƯỢNG
        [HttpPost]
        public IActionResult UpdateItem(int productId, int quantity)
        {
            if (quantity <= 0)
                ShoppingCartHelper.RemoveFromCart(productId);
            else
            {
                var item = ShoppingCartHelper.GetCart().Find(x => x.ProductID == productId);
                if (item != null)
                    ShoppingCartHelper.UpdateCartItem(productId, quantity, item.SalePrice);
            }

            var cart = ShoppingCartHelper.GetCart();
            decimal total = cart.Sum(x => x.TotalPrice);

            return Json(new
            {
                success = true,
                cartCount = ShoppingCartHelper.CartItemCount(),
                total = total.ToString("N0"),
                itemTotal = cart.Find(x => x.ProductID == productId)?.TotalPrice.ToString("N0") ?? "0"
            });
        }

        // XÓA 1 SẢN PHẨM
        [HttpPost]
        public IActionResult RemoveItem(int productId)
        {
            ShoppingCartHelper.RemoveFromCart(productId);
            var total = ShoppingCartHelper.GetCart().Sum(x => x.TotalPrice);
            return Json(new
            {
                success = true,
                cartCount = ShoppingCartHelper.CartItemCount(),
                total = total.ToString("N0")
            });
        }

        // XÓA TOÀN BỘ GIỎ
        [HttpPost]
        public IActionResult ClearCart()
        {
            ShoppingCartHelper.ClearCart();
            return Json(new { success = true, cartCount = 0, total = "0" });
        }

        // ĐẾM SỐ LƯỢNG GIỎ
        public IActionResult CartCount()
            => Json(new { count = ShoppingCartHelper.CartItemCount() });
    }
}