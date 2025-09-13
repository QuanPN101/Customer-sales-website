using SV21T1020896.DataLayers;
using SV21T1020896.DataLayers.SQLServer;
using SV21T1020896.DomainModels;

namespace _21T1020896.BusinessLayers
{
    public static class CommonDataService
    {
        private static readonly ISimpleQueryDAL<Province> provinceDB;

        private static readonly ICommonDAL<Shipper> shipperDB;

        private static readonly ICommonDAL<Customer> customerDB;

        private static readonly ICommonDAL<Category> categoryDB;

        private static readonly ICommonDAL<Supplier> supplierDB;

        private static readonly ICommonDAL<Employee> employeeDB;

        /// <summary>
        /// ctor
        /// </summary>
        static CommonDataService()
        {
            //string connectionString = @"server=LAPTOP-CMRGCIMS\SQLQUAN;user id=sa;password=pnq101;database=LiteCommerceDB;TrustServerCertificate=true";
            //customerDB = new SV21T1020896.DataLayers.SQLServer.CustomerDAL(connectionString);
            //shipperDB = new SV21T1020896.DataLayers.SQLServer.ShipperDAL(connectionString);
            //categoryDB = new SV21T1020896.DataLayers.SQLServer.CategoryDAL(connectionString);
            //supplierDB = new SV21T1020896.DataLayers.SQLServer.SupplierDAL(connectionString);
            //employeeDB = new SV21T1020896.DataLayers.SQLServer.EmployeeDAL(connectionString);
            //provinceDB = new SV21T1020896.DataLayers.SQLServer.ProvinceDAL(connectionString);
            string connectionString = Configuration.ConnectionString;

            provinceDB = new ProvinceDAL(connectionString);
            customerDB = new CustomerDAL(connectionString);
            shipperDB = new ShipperDAL(connectionString);
            categoryDB = new CategoryDAL(connectionString);
            supplierDB = new SupplierDAL(connectionString);
            employeeDB = new EmployeeDAL(connectionString);

        }

        /// <summary>
        /// Lấy danh sách customer có phân trang
        /// </summary>
        /// <param name="rowCounnt"></param>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="searchValue"></param>
        /// <returns></returns>
        public static List<Customer> ListOfCustomers(out int rowCounnt, int page = 1, int pageSize = 0, string searchValue = "")
        {
            rowCounnt = customerDB.Count(searchValue);
            return customerDB.List(page, pageSize, searchValue);
        }
        public static List<Customer> ListOfCustomers()
        {
            return customerDB.List();
        }

        /// <summary>
        /// Thêm khách hàng
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static int AddCustomer(Customer data)
        {
            return customerDB.Add(data);
        }

        /// <summary>
        /// Câp nhật thông tin khách hàng
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static bool UpdateCustomer(Customer data)
        {
            return customerDB.Update(data);
        }

        /// <summary>
        /// Lấy ra thông tin khách hàng 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public static Customer? GetCustomer(int id)
        {
            return customerDB.Get(id);
        }

        /// <summary>
        /// Xóa khách hàng
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public static bool DeleteCustomer(int id)
        {
            if (customerDB.IsUsed(id))
            {
                return false;
            }
            return customerDB.Delete(id);
        }

        /// <summary>
        /// Kiểm tra khách hàng có đang sử dụng
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public static bool IsUsedCustomer(int id)
        {
            return customerDB.IsUsed(id);
        }


        /// <summary>
        /// Lấy danh sách shipper có phân trang 
        /// </summary>
        /// <param name="rowCounnt"></param>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="searchValue"></param>
        /// <returns></returns>
        public static List<Shipper> ListOfShippers(out int rowCounnt, int page = 1, int pageSize = 0, string searchValue = "")
        {
            rowCounnt = shipperDB.Count(searchValue);
            return shipperDB.List(page, pageSize, searchValue);
        }

        public static List<Shipper> ListOfShipperName()
        {
            return shipperDB.List();
        }

        /// <summary>
        /// Lấy thông tin của shipper
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public static Shipper? GetShipper(int id)
        {
            return shipperDB.Get(id);
        }

        /// <summary>
        /// Thêm shipper 
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static int AddShipper(Shipper data)
        {
            return shipperDB.Add(data);
        }

        /// <summary>
        /// Cập nhật thông tin shipper 
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static bool UpdateShipper(Shipper data)
        {
            return shipperDB.Update(data);
        }

        /// <summary>
        /// Xóa shipper 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public static bool DeleteShipper(int id)
        {
            return shipperDB.Delete(id);
        }

        /// <summary>
        /// Kiểm tra shipper có đang tồn tại đơn hàng hay không
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public static bool IsUsedShipper(int id)
        {
            return shipperDB.IsUsed(id);
        }
        
        public static List<Category> ListOfCategoryName()
        {
            return categoryDB.List();
        }

        /// <summary>
        /// Lấy danh sách loại hàng có phân trang 
        /// </summary>
        /// <param name="rowCounnt"></param>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="searchValue"></param>
        /// <returns></returns>
        public static List<Category> ListOfCategories(out int rowCounnt, int page = 1, int pageSize = 0, string searchValue = "")
        {
            rowCounnt = categoryDB.Count(searchValue);
            return categoryDB.List(page, pageSize, searchValue);
        }

        /// <summary>
        /// Lấy thông tin loại hàng 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public static Category? GetCategory(int id) 
        { 
            return categoryDB.Get(id); 
        }

        /// <summary>
        /// Thêm loại hàng 
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static int AddCategory(Category data)
        {
            return categoryDB.Add(data);
        }

        /// <summary>
        /// Cập nhật thông tin loại hàng 
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static bool UpdateCategory(Category data)
        {
            return categoryDB.Update(data);
        }

        /// <summary>
        /// Xóa thông tin loại hàng 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public static bool DeleteCategory(int id)
        {
            return categoryDB.Delete(id);
        }

        public static bool IsUsedCategory(int id)
        {
            return categoryDB.IsUsed(id);
        }


        public static List<Supplier> ListOfSupplierName()
        {
            return supplierDB.List();
        }

        /// <summary>
        /// Lấy danh sách nhà cung cấp có phân trang 
        /// </summary>
        /// <param name="rowCounnt"></param>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="searchValue"></param>
        /// <returns></returns>
        public static List<Supplier> ListOfSuppliers(out int rowCounnt, int page = 1, int pageSize = 0, string searchValue = "")
        {
            rowCounnt = supplierDB.Count(searchValue);
            return supplierDB.List(page, pageSize, searchValue);
        }

        /// <summary>
        /// Lấy thông tin nahf cung cấp 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public static Supplier? GetSupplier(int id)
        {
                return supplierDB.Get(id);
        }

        /// <summary>
        /// Thêm nhà cung cấp 
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static int AddSupplier(Supplier data)
        {
            return supplierDB.Add(data);
        }

        /// <summary>
        /// Cập nhật thông tin nhà cung cấp 
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static bool UpdateSupplier(Supplier data)
        {
            return supplierDB.Update(data);
        }
        
        /// <summary>
        /// Xóa nhà cung cấp 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public static bool DeleteSupplier(int id)
        {
            return supplierDB.Delete(id);
        }

        public static bool IsUsedSupplier(int id)
        {
            return supplierDB.IsUsed(id);
        }


        /// <summary>
        /// Lấy danh sach nhân viên 
        /// </summary>
        /// <param name="rowCounnt"></param>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="searchValue"></param>
        /// <returns></returns>
        public static List<Employee> ListOfEmployees(out int rowCounnt, int page = 1, int pageSize = 0, string searchValue = "")
        {
            rowCounnt = employeeDB.Count(searchValue);
            return employeeDB.List(page, pageSize, searchValue);
        }

        /// <summary>
        /// Lấy thông tin nhân viên 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public static Employee? GetEmployee(int id)
        {
            return employeeDB.Get(id);
        }

        /// <summary>
        /// Thêm nhân viên 
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static int AddEmployee(Employee data) { return employeeDB.Add(data); }

        /// <summary>
        /// Cập nhật thông tin nhân viên 
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static bool UpdateEmployee(Employee data) { return employeeDB.Update(data); }

        /// <summary>
        /// Xóa nhân viên 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public static bool DeleteEmployee(int id) { return employeeDB.Delete(id); }
        /// <summary>
        /// Kiểm tra nhân viên có tồn tại đơn hàng không
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public static bool IsUsedEmployees(int id) { return employeeDB.IsUsed(id); }
        

        /// <summary>
        /// Lấy danh sách cách tỉnh thành 
        /// </summary>
        /// <returns></returns>
        public static List<Province> ListOfProvinces()
        {
            return provinceDB.List();
        }
        public static List<Employee> ListEmployees()
        {
            return employeeDB.List();
        }
        
    }
}
