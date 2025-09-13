using SV21T1020896.DataLayers;
using SV21T1020896.DomainModels;

namespace _21T1020896.BusinessLayers
{
    public static class UserAccountService
    {
        private static readonly IUserAccountDAL employeeAccountDB;
        private static readonly IUserAccountDAL customerAccountDB;

        static UserAccountService()
        {
            string connectionString = Configuration.ConnectionString;
            employeeAccountDB = new SV21T1020896.DataLayers.SQLServer.EmployeeAccountDAL(connectionString);
            customerAccountDB = new SV21T1020896.DataLayers.SQLServer.CustomerAccountDAL(connectionString);
            
        }

        public static UserAccount? Authorize(UserTypes userTypes, string username, string password)
        {
            if (userTypes == UserTypes.Employee)
                return employeeAccountDB.Authorize(username, password);
            else
                return customerAccountDB.Authorize(username, password);
        }

        public static bool ChangedPassword(string username, string newpassword)
        {
            return employeeAccountDB.ChangePassword(username, newpassword);
        }
        public static bool ChangedPasswordCustomer(string username, string newpassword)
        {
            return customerAccountDB.ChangePassword(username, newpassword);
        }
        public static int RegisterCustomer(string customerName, string email, string password)
        {
            return customerAccountDB.RegisterCustomer(customerName, email, password);
        }
    }

    public enum UserTypes 
    {
        Employee, Customer
    }

}
