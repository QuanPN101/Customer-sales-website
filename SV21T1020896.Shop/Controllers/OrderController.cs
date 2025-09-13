using _21T1020896.BusinessLayers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV21T1020896.DomainModels;
using SV21T1020896.Shop.Models;
using System.Globalization;
using System.Reflection;

namespace SV21T1020896.Shop.Controllers
{
    [Authorize]
    public class OrderController : Controller
    {
        
        public const string CUSTOMER_ORDER_SEARCH_CONDITION = "CustomerOrderCondition";
        public const int PAGE_SIZE = 8;
        
        /// <summary>
        /// Lấy danh sách các đơn hàng lưu vào session
        /// </summary>
        /// <returns></returns>
        public IActionResult Index()
        {
            var userdata = User.GetUserData();
            int customerID = int.Parse(userdata.UserId);

            var condition = ApplicationContext.GetSessionData<CustomerOrderSearchInput>(CUSTOMER_ORDER_SEARCH_CONDITION);
            if (condition == null)
            {
                var cultureInfo = new CultureInfo("en-DB");
                condition = new CustomerOrderSearchInput()
                {
                    Page = 1,
                    PageSize = PAGE_SIZE,
                    SearchValue = "",
                    Status = 0,
                    CustomerID = customerID,
                };
            }
            return View(condition);
        }
        /// <summary>
        /// Tìm kiếm và phân trang danh sách đơn hàng
        /// </summary>
        /// <param name="condition"></param>
        /// <returns></returns>
        public IActionResult Search(CustomerOrderSearchInput condition)
        {
            var userdata = User.GetUserData();
            int customerID = int.Parse(userdata.UserId);

            int rowCount;
            var data = OrderDataService.CustomerListOrders(out rowCount, condition.Page, condition.PageSize,
                                                    condition.Status, condition.SearchValue ?? "", customerID);
            var model = new CustomerOrderSearchResult()
            {
                Page = condition.Page,
                PageSize = condition.PageSize,
                SearchValue = condition.SearchValue ?? "",
                Status = condition.Status,
                RowCount = rowCount,
                Data = data
            };
            ApplicationContext.SetSessionData(CUSTOMER_ORDER_SEARCH_CONDITION, condition);
            return View(model);
        }
        public IActionResult Details(int id = 0)
        {
            var order = OrderDataService.GetOrder(id);
            if (order == null)
            {
                return RedirectToAction("Index");
            }
            var details = OrderDataService.ListOrderDetails(id);
            var model = new OrderDetailModel()
            {
                Order = order,
                Details = details
            };

            return View(model);
        }
        
        public IActionResult ShoppingCart()
        {

            var userData = User.GetUserData();
            int customerID = int.Parse(userData.UserId);
            SCart? cart = CartDataService.GetCart(customerID); // lấy id giỏ hàng của khách hàng
            if (cart == null)
            {

                cart = new SCart()
                {
                    CustomerID = CartDataService.InitCart(customerID) // khởi tạo giỏ hàng nếu khách hàng chưa có giỏ hàng
                };
            }
            int cartCount = CartDataService.CountQuantity(customerID);
            TempData["Count"] = cartCount.ToString();

            var shoppingCart = CartDataService.ListCartItems(cart.CartID);
            if (shoppingCart == null)
            {
                shoppingCart = new List<SCartItem>();
            }
            CartItemShop model = new CartItemShop()
            {
                CartItems = shoppingCart,
                
            };

            return View(model);
        }

        
        public IActionResult AddToCart(int productid, int quantity = 1)
        {
            var userData = User.GetUserData();
            SCart? cart = CartDataService.GetCart(int.Parse(userData.UserId)); // lấy id giỏ hàng của khách hàng
            if (cart == null)
            {
                cart = new SCart()
                {
                    CartID = CartDataService.InitCart(int.Parse(userData.UserId)), // khởi tạo giỏ hàng nếu khách hàng chưa có giỏ hàng
                    CustomerID = int.Parse(userData.UserId)
                };
            }
            CartDataService.SaveCartItem(cart.CartID, productid, quantity);

            return Json(new { success = true, message = "Thêm vào giỏ hàng thành công" });
        }

        public IActionResult GetCartCount()
        {
            var userData = User.GetUserData();
            if (userData == null)
            {
                return Json(new { count = 0 });
            }

            int cartCount = CartDataService.CountQuantity(int.Parse(userData.UserId));
            return Json(new { count = cartCount });
        }

        public IActionResult ClearCart()
        {
            var userData = User.GetUserData();
            int customerID = int.Parse(userData.UserId);
            SCart? cart = CartDataService.GetCart(customerID);

            if (cart == null)
            {
                cart = new SCart()
                {
                    CustomerID = CartDataService.InitCart(customerID) // khởi tạo giỏ hàng nếu khách hàng chưa có giỏ hàng
                };
            }

            var shoppingCart = CartDataService.ClearCart(cart.CartID);
            if (shoppingCart == false)
            {
                return Json("Xoa thất bại");
            }

            return RedirectToAction("ShoppingCart", "Order");
        }
        public IActionResult RemoveFromCart(int productID)
        {

            var userData = User.GetUserData();
            int customerID = int.Parse(userData.UserId);
            SCart? cart = CartDataService.GetCart(customerID);

            if (cart == null)
            {
                cart = new SCart()
                {
                    CustomerID = CartDataService.InitCart(customerID) // khởi tạo giỏ hàng nếu khách hàng chưa có giỏ hàng
                };
            }

            var shoppingCart = CartDataService.DeleteCartItem(cart.CartID, productID);

            if (shoppingCart == false)
            {
                return Json(productID);
            }

            return RedirectToAction("ShoppingCart", "Order");
        }

        public IActionResult Init(string deliveryProvince = "", string deliveryAddress = "")
        {
            var userData = User.GetUserData();
            int customerID = int.Parse(userData.UserId);

            SCart? cart = CartDataService.GetCart(customerID);

            if (cart == null)
            {
                cart = new SCart()
                {
                    CustomerID = CartDataService.InitCart(customerID) // khởi tạo giỏ hàng nếu khách hàng chưa có giỏ hàng
                };
            }
            //lay ds mat hang trong gio
            List<SCartItem> sCartItems = CartDataService.ListCartItems(cart.CartID);

            if(sCartItems.Count == 0)
            {
                return Json("Giỏ hàng trống.");
            }
            if (string.IsNullOrWhiteSpace(deliveryProvince) || string.IsNullOrWhiteSpace(deliveryAddress))
            {
                return Json("Vui lòng nhập đầy đủ thông tin giao hàng");
            }

            List<OrderDetail> orderDetails = new List<OrderDetail>();
            foreach (var item in sCartItems)
            {
                orderDetails.Add(new OrderDetail()
                {
                    ProductID = item.ProductID,
                    Quantity = item.Quantity,
                    SalePrice = item.SalePrice
                });
            }
            //var dataEmployee = CommonDataService.ListEmployees();
            //Thay id nhan vien 
            int orderID = OrderDataService.InitOrder(1, customerID, deliveryProvince, deliveryAddress, orderDetails);
            ClearCart();

            return Json(orderID);
        }

        public IActionResult IndexProduct(int orderID)
        {
            var order = OrderDataService.GetOrder(orderID);
            if (order == null)
            {
                return Json(orderID);
            }
            var details = OrderDataService.ListOrderDetails(orderID);
            var model = new OrderDetailModel()
            {
                Order = order,
                Details = details
            };

            return View(model);
        }

        public IActionResult MinusQuantity(int productid, int quantity)
        {
            quantity = quantity - 1;
            var userData = User.GetUserData();
            SCart? cart = CartDataService.GetCart(int.Parse(userData.UserId)); // lấy id giỏ hàng của khách hàng
            if (cart == null)
            {
                cart = new SCart()
                {
                    CartID = CartDataService.InitCart(int.Parse(userData.UserId)), // khởi tạo giỏ hàng nếu khách hàng chưa có giỏ hàng
                    CustomerID = int.Parse(userData.UserId)
                };
            }
            CartDataService.SaveCartItem(cart.CartID, productid, quantity);

            return Json(new { success = true, message = "Thêm vào giỏ hàng thành công" });
        }
        
        /// <summary>
        /// Xóa sản phẩm trong giỏ hàng ở trang details
        /// </summary>
        /// <param name="id"></param>
        /// <param name="productId"></param>
        /// <returns></returns>
        public IActionResult DeleteDetail(int id = 0, int productId = 0)
        {
            OrderDataService.DeleteOrderDetail(id, productId);
            return RedirectToAction("Details", new { id = id });
        }
        /// <summary>
        /// Hủy đơn hàng
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public IActionResult Cancel(int id = 0)
        {
            bool result = OrderDataService.CancelOrder(id);
            if (!result)
            {
                var order = OrderDataService.GetOrder(id);
                if (order == null)
                {
                    return RedirectToAction("Index");
                }
                var details = OrderDataService.ListOrderDetails(id);
                var model = new OrderDetailModel()
                {
                    Order = order,
                    Details = details
                };
                ModelState.AddModelError("Error", "Đơn hàng này đã bị hủy");
                return View("Details", model);
            }
            else
            {
                return RedirectToAction("Index");
            }
        }

    }
}
