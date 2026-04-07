using SV22T1020613.DataLayers.Interfaces;
using SV22T1020613.DataLayers.SQLServer;
using SV22T1020613.Models;
using SV22T1020613.Models.Partner;
using System.Security.Cryptography;
using System.Text;

namespace SV22T1020613.BusinessLayers
{
    public static class CustomerDataService
    {
        private static readonly ICustomerAccountRepository customerAccountDB;

        static CustomerDataService()
        {
            customerAccountDB = new CustomerAccountRepository(Configuration.ConnectionString);
        }

        private static string ToMD5(string input)
        {
            using MD5 md5 = MD5.Create();
            byte[] bytes = md5.ComputeHash(Encoding.UTF8.GetBytes(input));
            StringBuilder builder = new();
            foreach (byte b in bytes)
                builder.Append(b.ToString("x2"));
            return builder.ToString();
        }

        public static bool AddCustomer(string customerName, string email, string password)
        {
            return customerAccountDB.AddCustomer(customerName, email, ToMD5(password));
        }

        public static bool EmailExists(string email)
        {
            return customerAccountDB.EmailExists(email);
        }

        public static Customer? Authorize(string email, string password)
        {
            return customerAccountDB.Authorize(email, ToMD5(password));
        }

        public static Customer? GetCustomer(int customerId)
        {
            return customerAccountDB.GetCustomer(customerId);
        }

        public static bool UpdateCustomer(Customer data)
        {
            return customerAccountDB.UpdateCustomer(data);
        }

        public static bool ChangePassword(int customerId, string newPassword)
        {
            return customerAccountDB.ChangePassword(customerId, ToMD5(newPassword));
        }

        public static bool DeleteCustomer(int customerId)
        {
            return customerAccountDB.DeleteCustomer(customerId);
        }

        public static bool ResetPassword(string email, string newPassword)
        {
            return customerAccountDB.ResetPassword(email, ToMD5(newPassword));
        }
    }
}
