using SV22T1020613.DataLayers.Interfaces;
using SV22T1020613.DataLayers.SQLServer;
using SV22T1020613.Models.Security;

namespace SV22T1020613.BusinessLayers
{
    public static class SecurityDataService
    {
        private static readonly ISecurityRepository securityDB;

        static SecurityDataService()
        {
            securityDB = new SecurityRepository(Configuration.ConnectionString);
        }

        /// <summary>
        /// Xác thực nhân viên dựa trên Email (username) và mật khẩu đã hash (MD5).
        /// Lấy RoleNames từ bảng Employees để phục vụ phân quyền.
        /// </summary>
        public static async Task<UserAccount?> EmployeeAuthorizeAsync(string userName, string password)
        {
            return await securityDB.EmployeeAuthorizeAsync(userName, password);
        }

        /// <summary>
        /// Xác thực khách hàng
        /// </summary>
        public static async Task<UserAccount?> CustomerAuthorizeAsync(string userName, string password)
        {
            return await securityDB.CustomerAuthorizeAsync(userName, password);
        }
    }
}
