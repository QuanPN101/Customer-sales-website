namespace _21T1020896.BusinessLayers
{
    public static class Configuration
    {
        private static string connectionString = "";

        /// <summary>
        /// Khoi tao cau hinh cho bussinesslayer
        /// </summary>
        /// <param name="connectionString"></param>
        public static void Initialize(string connectionString)
        {
            Configuration.connectionString = connectionString;
        }

        public static string ConnectionString
        {
            get
            {
                return connectionString;
            }
        }
    }
}
