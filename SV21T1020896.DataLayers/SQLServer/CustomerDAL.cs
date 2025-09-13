using Dapper;
using SV21T1020896.DomainModels;

namespace SV21T1020896.DataLayers.SQLServer
{
    public class CustomerDAL : BaseDAL, ICommonDAL<Customer>
    {
        public CustomerDAL(string connectionString) : base(connectionString)
        {

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public int Add(Customer data)
        {
            int id = 0;

            using (var connection = OpenConnection())
            {
                var sql = @"IF EXISTS (SELECT * FROM Customers WHERE Email = @Email AND Phone = @Phone)
                                SELECT -3
                            ELSE IF EXISTS (SELECT * FROM Customers WHERE Email = @Email)
                                SELECT -1
                            ELSE IF EXISTS (SELECT * FROM Customers WHERE Phone = @Phone)
                                SELECT -2
                            ELSE
                            BEGIN
                                INSERT INTO Customers (CustomerName, ContactName, Province, Address, Phone, Email, IsLocked)
                                VALUES (@CustomerName, @ContactName, @Province, @Address, @Phone, @Email, @IsLocked)
                                SELECT SCOPE_IDENTITY();
                            END";
                var parameters = new 
                {
                    CustomerName = data.CustomerName ?? "",
                    ContactName = data.ContactName ?? "",
                    Province = data.Province ?? "",
                    Address = data.Address ?? "",
                    Phone = data.Phone ?? "",
                    Email = data.Email ?? "",
                    IsLocked = data.IsLocked
                };
                id = connection.ExecuteScalar<int>(sql: sql, param: parameters, commandType: System.Data.CommandType.Text);
                connection.Close();
            }

            return id;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="searchValue"></param>
        /// <returns></returns>
        public int Count(string searchValue = "")
        {
            int count = 0;
            searchValue = $"%{searchValue}%";
            using (var connection = OpenConnection())
            {
                var sql = @"
                            select count(*)
                            from Customers
                            where (CustomerName like @searchValue) or (ContactName like @searchValue)";
                var parameters = new
                {
                    searchValue
                };
                count = connection.ExecuteScalar<int>(sql: sql, param: parameters, commandType: System.Data.CommandType.Text);
                connection.Close();
            }

            return count;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public bool Delete(int id)
        {
            bool result = false;
            using (var connection = OpenConnection())
            {
                var sql = @"delete from Customers where CustomerID = @CustomerID";
                var parameters = new 
                {
                    CustomerID = id
                };
                result = connection.Execute(sql: sql, param: parameters, commandType: System.Data.CommandType.Text) > 0;
                connection.Close();
            }

            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Customer? Get(int id)
        {
            Customer? data = null;

            using (var connection = OpenConnection()) 
            {
                var sql = @"select * from Customers where CustomerID = @CustomerID";
                var parameters = new
                {
                    CustomerID = id
                };
                data = connection.QueryFirstOrDefault<Customer>(sql: sql, param: parameters, commandType: System.Data.CommandType.Text);
                connection.Close();
            }

            return data;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public bool IsUsed(int id)
        {
            bool result = false;
            using (var connection = OpenConnection())
            {
                var sql = @"if exists (select * from Orders where CustomerID = @CustomerID)
	                            select 1
                            else
	                            select 0; ";
                var parameters = new
                {
                    CustomerID = id
                };
                result = connection.ExecuteScalar<bool>(sql: sql, param: parameters, commandType: System.Data.CommandType.Text);
                connection.Close();
            }
            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="searchValue"></param>
        /// <returns></returns>
        public List<Customer> List(int page = 1, int pageSize = 0, string searchValue = "")
        {
            List<Customer> data = new List<Customer>();
            searchValue = $"%{searchValue}%";

            using (var connection = OpenConnection())
            {
                var sql = @"select *
                            from (
	                            select *,
			                            ROW_NUMBER() over (order by CustomerName) as RowNumber
	                            from Customers
	                            where (CustomerName like @searchValue ) or (ContactName like @searchValue)

	                            ) as t
                            where (@pageSize = 0)
	                            or (t.RowNumber between (@page - 1) * @pageSize + 1 and @page * @pageSize)
                            order by RowNumber";
                var parameters = new 
                {
                    page = page, //ben trai; ten cua tham so, ben phai; gia tri truyen cho tham so
                    pageSize = pageSize, 
                    searchValue = searchValue
                };
                data = connection.Query<Customer>(sql: sql, param: parameters, commandType: System.Data.CommandType.Text).ToList();
                connection.Close();
            }

            return data;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public bool Update(Customer data)
        {
            bool result = false;
            using (var connection = OpenConnection())
            {
                var sql = @"if not exists (select * from Customers where (CustomerID <> @CustomerID and Email = @Email) or (CustomerID <> @CustomerID and Phone = @Phone))
                            begin
                                update Customers
                                set CustomerName = @CustomerName,
	                                ContactName = @ContactName,
	                                Province = @Province,
	                                Address = @Address,
	                                Phone = @Phone,
	                                Email = @Email,
	                                IsLocked = @IsLocked
                                where CustomerID = @CustomerID
                            end";
                var parameters = new
                {
                    CustomerID = data.CustomerID,
                    CustomerName = data.CustomerName ?? "",
                    ContactName = data.ContactName ?? "",
                    Province = data.Province ?? "",
                    Address = data.Address ?? "",
                    Phone = data.Phone ?? "",
                    Email = data.Email ?? "",
                    IsLocked = data.IsLocked
                };
                result = connection.Execute(sql: sql, param: parameters, commandType: System.Data.CommandType.Text) > 0;
                connection.Close();
            }

            return result;
        }
    }
}
