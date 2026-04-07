using Microsoft.AspNetCore.Mvc.Rendering;
using SV22T1020613.BusinessLayers;
using SV22T1020613.Models.Common;
using SV22T1020613.Models.Sales;

namespace SV22T1020613.Shop
{
    public static class SelectListHelper
    {
        public static async Task<List<SelectListItem>> Provinces()
        {
            var list = new List<SelectListItem>
            {
                new SelectListItem() { Value = "", Text = "-- Tỉnh/Thành phố --" }
            };
            var result = await DictionaryDataService.ListProvincesAsync();
            foreach (var item in result)
                list.Add(new SelectListItem() { Value = item.ProvinceName, Text = item.ProvinceName });
            return list;
        }

        public static async Task<List<SelectListItem>> Categories()
        {
            var list = new List<SelectListItem>
            {
                new SelectListItem() { Value = "0", Text = "-- Tất cả loại hàng --" }
            };
            var input = new PaginationSearchInput() { Page = 1, PageSize = 10_000, SearchValue = "" };
            var result = await CatalogDataService.ListCategoriesAsync(input);
            foreach (var item in result.DataItems)
                list.Add(new SelectListItem() { Value = item.CategoryID.ToString(), Text = item.CategoryName });
            return list;
        }

        public static List<SelectListItem> OrderStatusList()
        {
            return new List<SelectListItem>
            {
                new SelectListItem() { Value = "0", Text = "-- Tất cả trạng thái --" },
                new SelectListItem() { Value = ((int)OrderStatusEnum.New).ToString(),       Text = "Chờ xác nhận" },
                new SelectListItem() { Value = ((int)OrderStatusEnum.Accepted).ToString(),  Text = "Đã xác nhận" },
                new SelectListItem() { Value = ((int)OrderStatusEnum.Shipping).ToString(),  Text = "Đang giao hàng" },
                new SelectListItem() { Value = ((int)OrderStatusEnum.Completed).ToString(), Text = "Hoàn thành" },
                new SelectListItem() { Value = ((int)OrderStatusEnum.Cancelled).ToString(), Text = "Đã hủy" },
                new SelectListItem() { Value = ((int)OrderStatusEnum.Rejected).ToString(),  Text = "Bị từ chối" },
            };
        }
    }
}