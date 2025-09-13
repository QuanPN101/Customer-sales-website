using Dapper;
using SV21T1020896.DomainModels;

namespace SV21T1020896.DataLayers.SQLServer
{
    public class CustomerAccountDAL : BaseDAL, IUserAccountDAL
    {
        public CustomerAccountDAL(string connectionString) : base(connectionString)
        {
        }

        public UserAccount? Authorize(string username, string password)
        {
            UserAccount? data = null;
            using (var connection = OpenConnection())
            {
                var sql = @"SELECT CustomerID AS UserID, Email AS UserName, CustomerName AS DisplayName, ContactName, Province, Address, Phone
                            FROM Customers
                            WHERE Email = @Email and Password = @Password";
                var parameters = new
                {
                    Email = username,
                    Password = password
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
                var sql = @"UPDATE Customers
                            SET Password = @NewPassword
                            WHERE Email = @UserName";
                var parameters = new
                {
                    UserName = username,
                    NewPassword = newpassword,
                };
                result = connection.Execute(sql: sql, param: parameters, commandType: System.Data.CommandType.Text) > 0;
                connection.Close();
            }
            return result;
        }
        public int RegisterCustomer(string customerName, string email, string password)
        {
            int id = 0;
            using (var connection = OpenConnection())
            {
                    var sql = @"IF EXISTS (SELECT * FROM Customers WHERE Email = @Email)
                                    SELECT -1
                                ELSE
                                BEGIN
                                    INSERT INTO Customers (CustomerName, Email, Password)
                                    VALUES (@CustomerName, @Email, @Password)
                                    SELECT SCOPE_IDENTITY();
                                END";
                var parameters = new
                {
                   CustomerName = customerName ?? "",
                   Email = email ?? "",
                   Password = password ?? ""
                };
                id = connection.ExecuteScalar<int>(sql: sql, param: parameters, commandType: System.Data.CommandType.Text);
                connection.Close();
            }

            return id;
        }
    }
}
