using SV22T1020613.Models.Partner;

namespace SV22T1020613.DataLayers.Interfaces
{
    /// <summary>
    /// Định nghĩa các phép xử lý dữ liệu tài khoản khách hàng cho shop
    /// </summary>
    public interface ICustomerAccountRepository
    {
        bool AddCustomer(string customerName, string email, string passwordHash);
        bool EmailExists(string email);
        Customer? Authorize(string email, string passwordHash);
        Customer? GetCustomer(int customerId);
        bool UpdateCustomer(Customer data);
        bool ChangePassword(int customerId, string passwordHash);
        bool DeleteCustomer(int customerId);
        bool ResetPassword(string email, string passwordHash);
    }
}

