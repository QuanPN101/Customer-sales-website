using SV21T1020896.DataLayers;
using SV21T1020896.DataLayers.SQLServer;
using SV21T1020896.DomainModels;

namespace _21T1020896.BusinessLayers
{
    public static class CartDataService
    {
        private static readonly ICartDAL cartDB;
        static CartDataService()
        {
            cartDB = new CartDAL(Configuration.ConnectionString);
        }

        public static bool ClearCart(int cartID)
        {
            return cartDB.ClearCart(cartID);
        }

        public static SCart? GetCart(int customerID)
        {
            return cartDB.GetCart(customerID);
        }

        /// <summary>
        /// Khởi tạo một giỏ hàng mới cho khách hàng
        /// </summary>
        public static int InitCart(int customerID)
        {
            return cartDB.CreateCart(customerID);
        }

        public static List<SCartItem> ListCartItems(int cartID)
        {
            return cartDB.GetCartItems(cartID).ToList();
        }

        public static bool SaveCartItem(int cartID, int productID, int quantity)
        {
            return cartDB.SaveCartItem(cartID, productID, quantity);
        }

        public static bool DeleteCartItem(int cartID, int productID)
        {
            return cartDB.DeleteCartItem(cartID, productID);
        }

        public static int CountQuantity(int customerID)
        {
            return cartDB.CountQuantity(customerID);
        }

    }
}
