namespace SV21T1020896.Shop.Models
{
    public class CustomerOrderSearchInput : PaginationSearchInput
    {
        /// <summary>
        /// Trạng thái của đơn hàng cần tìm
        /// </summary>
        public int Status { get; set; } = 0;

        public int CustomerID { get; set; } = 0;
    }
}
