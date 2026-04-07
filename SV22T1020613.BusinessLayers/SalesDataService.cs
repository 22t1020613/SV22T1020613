using SV22T1020613.DataLayers.Interfaces;
using SV22T1020613.DataLayers.SQLServer;
using SV22T1020613.Models.Common;
using SV22T1020613.Models.Sales;

namespace SV22T1020613.BusinessLayers
{
    public static class SalesDataService
    {
        private static readonly IOrderRepository orderDB;

        static SalesDataService()
        {
            orderDB = new OrderRepository(Configuration.ConnectionString);
        }

        #region Order

        public static async Task<PagedResult<OrderSearchInfo>> ListOrdersAsync(OrderSearchInput input)
        {
            if (input == null)
            {
                input = new OrderSearchInput()
                {
                    Page = 1,
                    PageSize = 10,
                    SearchValue = "",
                    Status = (OrderStatusEnum)0
                };
            }

            if (input.Page <= 0)
                input.Page = 1;

            if (input.PageSize < 0)
                input.PageSize = 10;

            input.SearchValue ??= "";

            return await orderDB.ListAsync(input);
        }

        public static async Task<PagedResult<OrderSearchInfo>> ListOrdersByCustomerAsync(int customerID, OrderSearchInput input)
        {
            if (customerID <= 0)
                return new PagedResult<OrderSearchInfo>()
                {
                    Page = 1,
                    PageSize = input?.PageSize ?? 10,
                    RowCount = 0
                };

            if (input == null)
            {
                input = new OrderSearchInput()
                {
                    Page = 1,
                    PageSize = 10,
                    SearchValue = "",
                    Status = (OrderStatusEnum)0
                };
            }

            if (input.Page <= 0)
                input.Page = 1;

            if (input.PageSize < 0)
                input.PageSize = 10;

            input.SearchValue ??= "";

            return await orderDB.ListByCustomerAsync(customerID, input);
        }

        public static async Task<OrderViewInfo?> GetOrderAsync(int orderID)
        {
            if (orderID <= 0)
                return null;

            return await orderDB.GetAsync(orderID);
        }

        public static async Task<OrderViewInfo?> GetOrderByCustomerAsync(int customerID, int orderID)
        {
            if (customerID <= 0 || orderID <= 0)
                return null;

            return await orderDB.GetByCustomerAsync(customerID, orderID);
        }

        public static async Task<int> AddOrderAsync(int customerID, string deliveryAddress, string deliveryProvince)
        {
            if (string.IsNullOrWhiteSpace(deliveryAddress))
                return 0;

            if (string.IsNullOrWhiteSpace(deliveryProvince))
                return 0;

            var order = new Order()
            {
                CustomerID = customerID == 0 ? null : customerID,
                DeliveryAddress = deliveryAddress.Trim(),
                DeliveryProvince = deliveryProvince.Trim(),
                Status = OrderStatusEnum.New,
                OrderTime = DateTime.Now
            };

            return await orderDB.AddAsync(order);
        }

        public static async Task<bool> UpdateOrderAsync(Order data)
        {
            if (data == null)
                return false;

            if (data.OrderID <= 0)
                return false;

            if (!data.CustomerID.HasValue || data.CustomerID.Value <= 0)
                return false;

            if (string.IsNullOrWhiteSpace(data.DeliveryAddress))
                return false;

            if (string.IsNullOrWhiteSpace(data.DeliveryProvince))
                return false;

            var oldOrder = await orderDB.GetAsync(data.OrderID);
            if (oldOrder == null)
                return false;

            if (oldOrder.Status != OrderStatusEnum.New)
                return false;

            data.OrderTime = oldOrder.OrderTime;
            data.AcceptTime = oldOrder.AcceptTime;
            data.ShippedTime = oldOrder.ShippedTime;
            data.FinishedTime = oldOrder.FinishedTime;
            data.EmployeeID = oldOrder.EmployeeID;
            data.ShipperID = oldOrder.ShipperID;
            data.Status = oldOrder.Status;

            return await orderDB.UpdateAsync(data);
        }

        public static async Task<bool> DeleteOrderAsync(int orderID)
        {
            await Task.CompletedTask;
            return false;
        }

        #endregion

        #region Order Status Processing

        public static async Task<bool> AcceptOrderAsync(int orderID, int employeeID)
        {
            if (orderID <= 0 || employeeID <= 0)
                return false;

            var order = await orderDB.GetAsync(orderID);
            if (order == null)
                return false;

            if (order.Status != OrderStatusEnum.New)
                return false;

            order.EmployeeID = employeeID;
            order.AcceptTime = DateTime.Now;
            order.Status = OrderStatusEnum.Accepted;

            return await orderDB.UpdateAsync(order);
        }

        public static async Task<bool> RejectOrderAsync(int orderID, int employeeID)
        {
            if (orderID <= 0 || employeeID <= 0)
                return false;

            var order = await orderDB.GetAsync(orderID);
            if (order == null)
                return false;

            if (order.Status != OrderStatusEnum.New)
                return false;

            order.EmployeeID = employeeID;
            order.FinishedTime = DateTime.Now;
            order.Status = OrderStatusEnum.Rejected;

            return await orderDB.UpdateAsync(order);
        }

        public static async Task<bool> CancelOrderAsync(int orderID)
        {
            if (orderID <= 0)
                return false;

            var order = await orderDB.GetAsync(orderID);
            if (order == null)
                return false;

            if (order.Status != OrderStatusEnum.New)
                return false;

            order.FinishedTime = DateTime.Now;
            order.Status = OrderStatusEnum.Cancelled;

            return await orderDB.UpdateAsync(order);
        }

        public static async Task<bool> ShipOrderAsync(int orderID, int shipperID)
        {
            if (orderID <= 0 || shipperID <= 0)
                return false;

            var order = await orderDB.GetAsync(orderID);
            if (order == null)
                return false;

            if (order.Status != OrderStatusEnum.Accepted)
                return false;

            order.ShipperID = shipperID;
            order.ShippedTime = DateTime.Now;
            order.Status = OrderStatusEnum.Shipping;

            return await orderDB.UpdateAsync(order);
        }

        public static async Task<bool> ConfirmReceivedAsync(int orderID, int customerID)
        {
            if (orderID <= 0 || customerID <= 0)
                return false;

            var order = await orderDB.GetAsync(orderID);
            if (order == null)
                return false;

            if (order.Status != OrderStatusEnum.Shipping)
                return false;

            if (!order.CustomerID.HasValue || order.CustomerID.Value != customerID)
                return false;

            if (order.FinishedTime.HasValue)
                return false;

            order.FinishedTime = DateTime.Now;
            order.Status = OrderStatusEnum.Completed;

            return await orderDB.UpdateAsync(order);
        }

        public static async Task<bool> CompleteOrderAsync(int orderID)
        {
            if (orderID <= 0)
                return false;

            var order = await orderDB.GetAsync(orderID);
            if (order == null)
                return false;

            if (order.Status != OrderStatusEnum.Shipping)
                return false;

            if (!order.FinishedTime.HasValue)
                order.FinishedTime = DateTime.Now;

            order.Status = OrderStatusEnum.Completed;

            return await orderDB.UpdateAsync(order);
        }

        #endregion

        #region Order Detail

        public static async Task<List<OrderDetailViewInfo>> ListDetailsAsync(int orderID)
        {
            if (orderID <= 0)
                return new List<OrderDetailViewInfo>();

            return await orderDB.ListDetailsAsync(orderID);
        }

        public static async Task<OrderDetailViewInfo?> GetDetailAsync(int orderID, int productID)
        {
            if (orderID <= 0 || productID <= 0)
                return null;

            return await orderDB.GetDetailAsync(orderID, productID);
        }

        public static async Task<bool> AddDetailAsync(OrderDetail data)
        {
            if (data == null)
                return false;

            if (data.OrderID <= 0)
                return false;

            if (data.ProductID <= 0)
                return false;

            if (data.Quantity <= 0)
                return false;

            if (data.SalePrice < 0)
                return false;

            var order = await orderDB.GetAsync(data.OrderID);
            if (order == null)
                return false;

            if (order.Status != OrderStatusEnum.New)
                return false;

            var oldDetail = await orderDB.GetDetailAsync(data.OrderID, data.ProductID);
            if (oldDetail != null)
            {
                var updateData = new OrderDetail()
                {
                    OrderID = data.OrderID,
                    ProductID = data.ProductID,
                    Quantity = oldDetail.Quantity + data.Quantity,
                    SalePrice = data.SalePrice
                };

                return await orderDB.UpdateDetailAsync(updateData);
            }

            return await orderDB.AddDetailAsync(data);
        }

        public static async Task<bool> UpdateDetailAsync(OrderDetail data)
        {
            if (data == null)
                return false;

            if (data.OrderID <= 0)
                return false;

            if (data.ProductID <= 0)
                return false;

            if (data.Quantity <= 0)
                return false;

            if (data.SalePrice < 0)
                return false;

            var order = await orderDB.GetAsync(data.OrderID);
            if (order == null)
                return false;

            if (order.Status != OrderStatusEnum.New)
                return false;

            return await orderDB.UpdateDetailAsync(data);
        }

        public static async Task<bool> DeleteDetailAsync(int orderID, int productID)
        {
            if (orderID <= 0 || productID <= 0)
                return false;

            var order = await orderDB.GetAsync(orderID);
            if (order == null)
                return false;

            if (order.Status != OrderStatusEnum.New)
                return false;

            return await orderDB.DeleteDetailAsync(orderID, productID);
        }

        #endregion
    }
}

