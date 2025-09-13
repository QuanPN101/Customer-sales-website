using Dapper;
using SV21T1020896.DomainModels;

namespace SV21T1020896.DataLayers.SQLServer
{
    public class EmployeeAccountDAL : BaseDAL, IUserAccountDAL
    {
        public EmployeeAccountDAL(string connectionString) : base(connectionString)
        {
        }

        public UserAccount? Authorize(string username, string password)
        {
            UserAccount? data = null;
            using (var connection = OpenConnection())
            {
                var sql = @"SELECT EmployeeID AS UserID, Email AS UserName, FullName AS DisplayName, Photo, RoleNames
                            FROM Employees
                            WHERE Email = @Email and Password = @Password";
                var parameters = new
                {
                    Email = username ?? "",
                    Password = password ?? ""
                };
                data = connection.QueryFirstOrDefault<UserAccount>(sql: sql, param: parameters, commandType: System.Data.CommandType.Text);
                connection.Close();
            }
            return data;
        }

        public bool ChangePassword(string username, string newpassword)
        {
            bool result = false;
            using (var connection = OpenConnection())
            {
                var sql = @"UPDATE Employees
                            SET Password = @NewPassword
                            WHERE Email = @UserName";
                var parameters = new
                {
                    UserName = username ?? "",
                    NewPassword = newpassword ?? "",
                };
                result = connection.Execute(sql: sql, param: parameters, commandType: System.Data.CommandType.Text) > 0;
                connection.Close();
            }
            return result;
        }

        public int RegisterCustomer(string customername, string email, string password)
        {
            throw new NotImplementedException();
        }
    }
}
