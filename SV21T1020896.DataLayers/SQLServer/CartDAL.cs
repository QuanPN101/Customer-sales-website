using Dapper;
using SV21T1020896.DomainModels;

namespace SV21T1020896.DataLayers.SQLServer
{
    public class CartDAL : BaseDAL, ICartDAL
    {
        public CartDAL(string connectionString) : base(connectionString)
        {
        }

        public bool ClearCart(int cartID)
        {
            bool result = false;
            using (var connection = OpenConnection())
            {
                var sql = @"delete from CartItem where CartID = @CartID";
                var parameters = new 
                { 
                    CartID = cartID 
                };
                result = connection.Execute(sql: sql, param: parameters, commandType: System.Data.CommandType.Text) > 0;
                connection.Close();
            }
            return result;
        }

        public int CountQuantity(int customerID)
        {
            int id = 0;
            using (var connection = OpenConnection())
            {
                var sql = @"SELECT 
                            COALESCE(
                                (SELECT COUNT(ci.CartID)
                                 FROM Cart c
                                 LEFT JOIN CartItem ci ON c.CartID = ci.CartID
                                 WHERE c.CustomerID = @customerID
                                 GROUP BY c.CustomerID),
                                0
                            )";
                var parameters = new
                {
                    customerID = customerID
                };
                id = connection.ExecuteScalar<int>(sql: sql, param: parameters, commandType: System.Data.CommandType.Text);
                connection.Close();
            }
            return id;
        }

        public int CreateCart(int customerID)
        {
            int id = 0;
            using (var connection = OpenConnection())
            {
                var sql = @"if not exists (select * from Cart where customerID = @customerID)
                        begin
                            insert into Cart(CustomerID)
                            values          (@CustomerID)
                            select scope_identity();
                        end";
                var parameters = new
                {
                    customerID = customerID,
                };
                id = connection.ExecuteScalar<int>(sql: sql, param: parameters, commandType: System.Data.CommandType.Text);
                connection.Close();
            }
            return id;
        }

        public bool DeleteCartItem(int cartID, int productID)
        {
            bool result = false;
            using (var connection = OpenConnection())
            {
                var sql = @"delete from CartItem where CartID = @CartID and ProductID = @ProductID";
                var parameters = new
                {
                    CartID = cartID,
                    ProductID = productID
                };
                result = connection.Execute(sql: sql, param: parameters, commandType: System.Data.CommandType.Text) > 0;
                connection.Close();
            }
            return result;
        }

        public SCart? GetCart(int customerID)
        {
            SCart? cart = null;
            using (var connection = OpenConnection())
            {
                var sql = @"select * from Cart where CustomerID = @CustomerID";
                var parameters = new
                {
                    customerID = customerID,
                };
                cart = connection.QueryFirstOrDefault<SCart>(sql: sql, param: parameters, commandType: System.Data.CommandType.Text);
                connection.Close();
            }
            return cart;
        }

        public IList<SCartItem> GetCartItems(int cartID)
        {
            List<SCartItem> cartItems = new List<SCartItem>();
            using (var connection = OpenConnection())
            {
                var sql = @"select CartItemID, CartID, cartitem.productID, productname,ProductDescription, photo, unit, price as SalePrice, Quantity
                        from cartitem, products
                        where cartitem.productID = products.productid
                        and cartID = @cartID";
                var parameters = new
                {
                    cartID = cartID,
                };
                cartItems = connection.Query<SCartItem>(sql: sql, param: parameters, commandType: System.Data.CommandType.Text).ToList();
                connection.Close();
            }
            return cartItems;
        }

        public bool SaveCartItem(int cartID, int productID, int quantity)
        {
            bool result = false;
            using (var connection = OpenConnection())
            {
                var sql = @"if exists (select * from CartItem where CartID = @cartID and ProductID = @productID)
                            begin
                                update CartItem
                                set Quantity = Quantity + @Quantity
                                where CartID = @CartID and ProductID = @ProductID;
                                select 1;
                            end
                        else
                            begin
                                insert into CartItem(CartID, ProductID, Quantity)
                                values (@CartID, @ProductID, @Quantity);
                                select 1;
                            end";
                var parameters = new
                {
                    CartID = cartID,
                    ProductID = productID,
                    Quantity = quantity
                };
                result = connection.ExecuteScalar<bool>(sql: sql, param: parameters, commandType: System.Data.CommandType.Text);
                connection.Close();
            }
            return result;
        }

    }
}
