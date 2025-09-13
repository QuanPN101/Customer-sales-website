using _21T1020896.BusinessLayers;
using LiteCommerce.Web;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV21T1020896.DomainModels;
using SV21T1020896.Web.Models;
using System.Globalization;

namespace SV21T1020896.Web.Controllers
{
    [Authorize(Roles = $"{WebUserRoles.ADMINISTRATOR},{WebUserRoles.EMPLOYEE}")]
    public class OrderController : Controller
    {
        public const string ORDER_SEARCH_CONDITION = "OrderSearchCondition";
        public const int PAGE_SIZE = 20;
        public const int PRODUCT_PAGE_SIZE = 5;
        public const string PRODUCT_SEARCH_CONDITION = "ProductSearchForSale";
        private const string SHOPPING_CART = "ShoppingCart";

        /// <summary>
        /// Lấy danh sách các đơn hàng lưu vào session
        /// </summary>
        /// <returns></returns>
        public IActionResult Index()
        {
            var condition = ApplicationContext.GetSessionData<OrderSearchInput>(ORDER_SEARCH_CONDITION);
            if (condition == null)
            {
                var cultureInfo = new CultureInfo("en-DB");
                condition = new OrderSearchInput()
                {
                    Page = 1,
                    PageSize = PAGE_SIZE,
                    SearchValue = "",
                    Status = 0,
                    TimeRange = $"{DateTime.Today.AddDays(-7).ToString("dd/MM/yyy", cultureInfo)} - {DateTime.Today.ToString("dd/MM/yyy", cultureInfo)}"
                };
            }
            return View(condition);
        }
        /// <summary>
        /// Tìm kiếm và phân trang danh sách đơn hàng
        /// </summary>
        /// <param name="condition"></param>
        /// <returns></returns>
        public IActionResult Search(OrderSearchInput condition)
        {
            int rowCount;
            var data = OrderDataService.ListOrders(out rowCount, condition.Page, condition.PageSize,
                                                    condition.Status, condition.FromTime, condition.ToTime, condition.SearchValue ?? "");
            var model = new OrderSearchResult()
            {
                Page = condition.Page,
                PageSize = condition.PageSize,
                SearchValue = condition.SearchValue ?? "",
                Status = condition.Status,
                TimeRange = condition.TimeRange,
                RowCount = rowCount,
                Data = data
            };
            ApplicationContext.SetSessionData(ORDER_SEARCH_CONDITION, condition);
            return View(model);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public IActionResult Create()
        {
            var condition = ApplicationContext.GetSessionData<ProductSearchInput>(PRODUCT_SEARCH_CONDITION);
            if (condition == null)
            {
                condition = new ProductSearchInput()
                {
                    Page = 1,
                    PageSize = PRODUCT_PAGE_SIZE,
                    SearchValue = "",
                };
            }
            return View(condition);
        }
        /// <summary>
        /// Tìm kiếm và phân trang danh sách sản phẩm để thêm vào giỏ hàng
        /// </summary>
        /// <param name="condition"></param>
        /// <returns></returns>
        public IActionResult SearchProduct(ProductSearchInput condition)
        {
            int rowCount;
            var data = ProductDataService.ListProducts(out rowCount, condition.Page, condition.PageSize, condition.SearchValue ?? "");
            var model = new ProductSearchResult()
            {
                Page = condition.Page,
                PageSize = condition.PageSize,
                SearchValue = condition.SearchValue ?? "",
                RowCount = rowCount,
                Data = data
            };
            ApplicationContext.SetSessionData(PRODUCT_SEARCH_CONDITION, condition);
            return View(model);
        }
        /// <summary>
        /// Chi tiết của đơn hàng có id = ?
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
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
        /// <summary>
        /// Cập nhật đơn hàng
        /// </summary>
        /// <param name="id"></param>
        /// <param name="productId"></param>
        /// <returns></returns>
        public IActionResult EditDetail(int id = 0, int productId = 0)
        {
            var data = OrderDataService.GetOrderDetail(id, productId);
            if (data == null)
            {
                return RedirectToAction("Index");
            }
            var orderDetail = new OrderDetail()
            {
                OrderID = id,
                ProductID = productId,
                ProductName = data.ProductName,
                Photo = data.Photo,
                Quantity = data.Quantity,
                SalePrice = data.SalePrice,
                Unit = data.Unit
            };

            return View(orderDetail);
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
            return RedirectToAction("Details", new {id = id});
        }
        
        public IActionResult UpdateDetail(OrderDetail data)
        {
            if (data.SalePrice < 0)
            {
                ModelState.AddModelError(nameof(data.SalePrice), "Giá mặt hàng không được để trống");
            }
            if (data.Quantity < 0)
            {
                ModelState.AddModelError(nameof(data.Quantity), "Số lượng không được để trống");
            }
            if (ModelState.IsValid == false)// !ModelState.IsValid
            {
                return View("Details", data);
            }
            try
            {
                if (data.OrderID != 0)
                {
                    OrderDataService.SaveOrderDetail(data.OrderID, data.ProductID, data.Quantity, data.SalePrice);
                    return RedirectToAction("Details", new { id = data.OrderID });
                }

                // Nếu model không hợp lệ, trả về view và giữ lại dữ liệu cũ
                return View("Details", data);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("Error", "Hệ thống tạm thời gián đoạn");
                return View("Details", data);
            }
        }

        public IActionResult Delete(int id)
        {
            bool result = OrderDataService.DeleteOrder(id);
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
                ModelState.AddModelError("Error", "Không thể xóa đơn hàng này");
                return View("Details", model);
            }
            else
            {
                return RedirectToAction("Index");
            }
        }

        private List<CartItem> GetShoppingCart()
        {
            var shoppingCart = ApplicationContext.GetSessionData<List<CartItem>>(SHOPPING_CART);
            if (shoppingCart == null)
            {
                shoppingCart = new List<CartItem>();
                ApplicationContext.SetSessionData(SHOPPING_CART, shoppingCart);
            }
            return shoppingCart;
        }
        /// <summary>
        /// Thêm sản phẩm vào giỏ hàng
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public IActionResult AddToCart(CartItem item)
        {
            if (item.SalePrice < 0 || item.Quantity <= 0)
                return Json("Giá bán và số lượng không hợp lệ");

            var shoppingCart = GetShoppingCart();
            var existsProduct = shoppingCart.FirstOrDefault(m => m.ProductID == item.ProductID);
            if (existsProduct == null)
            {
                shoppingCart.Add(item);
            }
            else
            {
                existsProduct.Quantity += item.Quantity;
                existsProduct.SalePrice = item.SalePrice;
            }
            ApplicationContext.SetSessionData(SHOPPING_CART, shoppingCart);
            return Json("");
        }
        /// <summary>
        /// Xóa toàn bộ sản phẩm trong giỏ hàng
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public IActionResult RemoveFromCart(int id = 0)
        {
            var shoppingCart = GetShoppingCart();
            int index = shoppingCart.FindIndex(m => m.ProductID == id);
            if (index >= 0)
            {
                shoppingCart.RemoveAt(index);
            }
            ApplicationContext.SetSessionData(SHOPPING_CART, shoppingCart);
            return Json("");
        }
        /// <summary>
        /// Xóa toàn bộ sả phẩm trong giỏ hàng
        /// </summary>
        /// <returns></returns>
        public IActionResult ClearCart()
        {
            var shoppingCart = GetShoppingCart();
            shoppingCart.Clear();
            ApplicationContext.SetSessionData(SHOPPING_CART, shoppingCart);
            return Json("");
        }
        /// <summary>
        /// Lấy danh sách tất cả sản phảm trong giỏ hàng
        /// </summary>
        /// <returns></returns>
        public IActionResult ShoppingCart()
        {
            return View(GetShoppingCart());
        }
        /// <summary>
        /// Lập đơn hàng 
        /// </summary>
        /// <param name="customerID"></param>
        /// <param name="deliveryProvince"></param>
        /// <param name="deliveryAddress"></param>
        /// <returns></returns>
        public IActionResult Init(int customerID = 0, string deliveryProvince = "", string deliveryAddress = "")
        {
            var shoppingCart = GetShoppingCart();
            if (shoppingCart.Count == 0)
            {
                return Json("Giỏ hàng trống. Vui lòng chọn mặt hàng cần bán");
            }
            if (customerID == 0 || string.IsNullOrWhiteSpace(deliveryProvince) || string.IsNullOrWhiteSpace(deliveryAddress))
            {
                return Json("Vui lòng nhập đầy đủ thông tin khách hàng và nơi giao hàng");
            }
            //
            var userdata = User.GetUserData();
            int employeeID = 0;
            if(userdata != null)
            {
                employeeID = int.Parse(userdata.UserId);
            }

            List<OrderDetail> orderDetails = new List<OrderDetail>();
            foreach (var item in shoppingCart)
            {
                orderDetails.Add(new OrderDetail()
                {
                    ProductID = item.ProductID,
                    Quantity = item.Quantity,
                    SalePrice = item.SalePrice,
                });
            }
            int orderID = OrderDataService.InitOrder(employeeID, customerID, deliveryProvince, deliveryAddress, orderDetails);
            ClearCart();
            return Json(orderID);
        }
        /// <summary>
        /// Duyệt đơn hàng
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public IActionResult Accept(int id = 0)
        {
            bool result = OrderDataService.AcceptOrder(id);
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
                ModelState.AddModelError("Error", "Đơn hàng này đã được duyệt");
                return View("Details", model);
            }
            else
            {
                return RedirectToAction("Index");
            }
        }
        /// <summary>
        /// Xác nhận hoàn tất đơn hàng
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public IActionResult Finish(int id = 0)
        {
            bool result = OrderDataService.FinishOrder(id);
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
        /// <summary>
        /// Từ chối đơn hàng
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public IActionResult Reject(int id = 0)
        {
            bool result = OrderDataService.RejectOrder(id);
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
                ModelState.AddModelError("Error", "Đơn hàng này đã bị từ chối");
                return View("Details", model);
            }
            else
            {
                return RedirectToAction("Index");
            }
        }

        /// <summary>
        /// Chuyển giao hàng
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public IActionResult Shipping(int id = 0)
        {
            if (id <= 0)
            {
                return RedirectToAction("Index");
            }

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

        [HttpPost]
        public IActionResult Shipping(int id, int shipperID)
        {
            if (id <= 0 || shipperID <= 0)
            {
                return RedirectToAction("Details", new { id = id });
            }
            OrderDataService.ShipOrder(id, shipperID);
            return RedirectToAction("Details", new { id = id });
        }
    }
}
