using SV21T1020896.DomainModels;

namespace SV21T1020896.DataLayers
{
    public interface ICartDAL
    {
        /// <summary>
        /// Lấy thông tin giỏ hàng của một khách hàng. Trả về null nếu đã tồn tại
        /// </summary>
        SCart? GetCart(int customerID);

        /// <summary>
        /// Tạo mới giỏ hàng cho một khách hàng.
        /// </summary>
        int CreateCart(int customerID);

        /// <summary>
        /// Lấy danh sách các mặt hàng trong giỏ hàng.
        /// </summary>
        IList<SCartItem> GetCartItems(int cartID);

        /// <summary>
        /// Thêm hoặc cập nhật một mặt hàng trong giỏ hàng:
        /// - Nếu mặt hàng chưa có trong giỏ thì thêm mới.
        /// - Nếu đã có thì cập nhật lại số lượng.
        /// </summary>
        bool SaveCartItem(int cartID, int productID, int quantity);

        /// <summary>
        /// Xóa một mặt hàng khỏi giỏ hàng.
        /// </summary>
        bool DeleteCartItem(int cartID, int productID);

        /// <summary>
        /// Xóa toàn bộ mặt hàng trong giỏ hàng.
        /// </summary>
        bool ClearCart(int cartID);

        int CountQuantity(int customerID);
    }
}
