using Microsoft.Data.SqlClient;

namespace SV21T1020896.DataLayers.SQLServer
{
    /// <summary>
    /// Lớp cơ sở (lớp cha ) của các lớp cài đặt các phép xử lý dữ liệu trên sql server
    /// </summary>
    public abstract class BaseDAL
    {
        /// <summary>
        /// Chuoi tham so ket noi den csdl sql server
        /// </summary>
        protected string connectionString = "";

        /// <summary>
        /// Ctor
        /// </summary>
        /// <param name="connectionString"></param>
        public BaseDAL(string connectionString)
        {
            this.connectionString = connectionString;
        }

        /// <summary>
        /// Tao va mo mot ketnoi den csdl (sql server)
        /// </summary>
        /// <returns></returns>
        protected SqlConnection OpenConnection()
        {
            SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();
            return connection;
        }
    }
}
