namespace SV21T1020896.Shop.Models
{
    /// <summary>
    /// lưu giữ các thông tin đầu vào sd cho chức năng tìm kiếm và hiển thị dữ liệu dưới dạng phân trang
    /// 
    /// </summary>
    public class PaginationSearchInput
    {
        /// <summary>
        /// 
        /// </summary>
        public int Page { get; set; } = 1;
        /// <summary>
        /// 
        /// </summary>
        public int PageSize { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string SearchValue { get; set; } = "";
    }
}
