using SV22T1020613.Models.Security;

namespace SV22T1020613.DataLayers.Interfaces
{
    /// <summary>
    /// Định nghĩa các phép xác thực tài khoản cho Admin/Shop
    /// </summary>
    public interface ISecurityRepository
    {
        Task<UserAccount?> EmployeeAuthorizeAsync(string userName, string password);
        Task<UserAccount?> CustomerAuthorizeAsync(string userName, string password);
    }
}

