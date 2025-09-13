namespace SV21T1020896.DataLayers
{
    /// <summary>
    /// Định nghĩa chức năng truy vấn dư liệu
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public interface ISimpleQueryDAL<T> where T : class
    {
        /// <summary>
        /// Truy van va lay toan bo du lieu cua bang
        /// </summary>
        /// <returns></returns>
        List<T> List();
    }
}
