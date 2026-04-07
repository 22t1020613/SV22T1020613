using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using SV22T1020613.Models.Sales;

namespace SV22T1020613.Shop.Models
{
    public class PlaceOrderViewModel
    {
        // ===== CUSTOMER INFO =====
        public int CustomerID { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập họ tên")]
        public string CustomerName { get; set; } = "";

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        public string Phone { get; set; } = "";

        // ===== DELIVERY INFO =====
        [Required(ErrorMessage = "Vui lòng nhập địa chỉ giao hàng")]
        public string DeliveryAddress { get; set; } = "";

        [Required(ErrorMessage = "Vui lòng chọn tỉnh/thành")]
        public string DeliveryProvince { get; set; } = "";

        // ✅ FIX Ở ĐÂY (QUAN TRỌNG)
        public List<OrderDetailViewInfo> CartItems { get; set; } = new List<OrderDetailViewInfo>();

        public decimal TotalPrice { get; set; }
    }
}