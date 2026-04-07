
using SV22T1020613.Models.Sales;

namespace SV22T1020613.Shop
{
    public static class ShoppingCartHelper
    {
        private const string CART_KEY = "ShopCart";

        public static List<OrderDetailViewInfo> GetCart()
        {
            var cart = ApplicationContext.GetSessionData<List<OrderDetailViewInfo>>(CART_KEY);
            if (cart == null)
            {
                cart = new List<OrderDetailViewInfo>();
                ApplicationContext.SetSessionData(CART_KEY, cart);
            }
            return cart;
        }

        public static int CartItemCount()
        {
            return GetCart().Sum(x => x.Quantity);
        }

        public static void AddToCart(OrderDetailViewInfo item)
        {
            var cart = GetCart();
            var existing = cart.Find(x => x.ProductID == item.ProductID);
            if (existing == null)
                cart.Add(item);
            else
            {
                existing.Quantity += item.Quantity;
                existing.SalePrice = item.SalePrice;
            }
            ApplicationContext.SetSessionData(CART_KEY, cart);
        }

        public static void UpdateCartItem(int productId, int quantity, decimal salePrice)
        {
            var cart = GetCart();
            var item = cart.Find(x => x.ProductID == productId);
            if (item != null)
            {
                item.Quantity = quantity;
                item.SalePrice = salePrice;
                ApplicationContext.SetSessionData(CART_KEY, cart);
            }
        }

        public static void RemoveFromCart(int productId)
        {
            var cart = GetCart();
            int idx = cart.FindIndex(x => x.ProductID == productId);
            if (idx >= 0)
            {
                cart.RemoveAt(idx);
                ApplicationContext.SetSessionData(CART_KEY, cart);
            }
        }

        public static void ClearCart()
        {
            ApplicationContext.SetSessionData(CART_KEY, new List<OrderDetailViewInfo>());
        }
    }
}