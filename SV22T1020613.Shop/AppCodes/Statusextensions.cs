using Microsoft.AspNetCore.Mvc.Rendering;
using SV22T1020613.Models.Sales;

namespace SV22T1020613.Shop
{
    /// <summary>
    /// Extension method cho OrderStatusEnum để lấy mô tả trạng thái
    /// </summary>
    public static class OrderStatusExtensions
    {
        public static string GetDisplayName(this OrderStatusEnum status) => status switch
        {
            OrderStatusEnum.New => "Chờ xác nhận",
            OrderStatusEnum.Accepted => "Đã xác nhận",
            OrderStatusEnum.Shipping => "Đang giao hàng",
            OrderStatusEnum.Completed => "Hoàn thành",
            OrderStatusEnum.Cancelled => "Đã hủy",
            OrderStatusEnum.Rejected => "Bị từ chối",
            _ => "Không xác định"
        };

        public static string GetBadgeClass(this OrderStatusEnum status) => status switch
        {
            OrderStatusEnum.New => "warning",
            OrderStatusEnum.Accepted => "info",
            OrderStatusEnum.Shipping => "primary",
            OrderStatusEnum.Completed => "success",
            OrderStatusEnum.Cancelled => "secondary",
            OrderStatusEnum.Rejected => "danger",
            _ => "light"
        };
    }
}