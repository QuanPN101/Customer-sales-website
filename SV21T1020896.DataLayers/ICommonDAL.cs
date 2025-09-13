namespace SV21T1020896.DataLayers
{
    /// <summary>
    /// Định nghĩa các phép dữ liệu thường dùng trên bảng
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public interface ICommonDAL<T> where T : class
    {
        /// <summary>
        /// Tìm kiếm và lấy danh sach các dữ liệu (kiểu T) có phân trang
        /// </summary>
        /// <param name="page">Trang caanf hien thi</param>
        /// <param name="pageSize">Số dòng được hiển thị trên mỗi trang (bằng 0 nếu ko phân trang)</param>
        /// <param name="searchValue">Giá trị cần tìm kiếm (chuỗi rỗng nếu lấy toàn bộ dư liệu)</param>
        /// <returns></returns>
        List<T> List(int page = 1, int pageSize = 0, string searchValue = "");

        /// <summary>
        /// Đếm số lượng dòng dữ liệu kiếm được
        /// </summary>
        /// <param name="searchValue">giá trị cần tìm kiếm (chuỗi rỗng nếu đếm trên toàn bộ dữ liệu)</param>
        /// <returns></returns>
        int Count(string searchValue = "");

        /// <summary>
        /// Lấy một bản ghi dữ liệu /id (trả về null nuế dữ liệu không tồn tại)
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        T? Get(int id);

        /// <summary>
        /// Bổ sung một bản ghi dữ liệu vào CSDL. Hàm trả về ID của dữ liệu vừa bổ sung (nếu có)
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        int Add(T data);

        /// <summary>
        /// Cập nhật bản ghi dữ liệu 
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        bool Update(T data);

        /// <summary>
        /// Xóa 1 bản ghi dữ liệu dựa vào 1 giá trị của khóa chính/id 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        bool Delete(int id);

        /// <summary>
        /// Kiểm tra dữ liệu có khóa chính/id hiện đang có tham chiếu ở bảng khác hay không 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        bool IsUsed(int id);
    }
}
