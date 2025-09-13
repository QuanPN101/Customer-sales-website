using _21T1020896.BusinessLayers;
using LiteCommerce.Web;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV21T1020896.DomainModels;
using SV21T1020896.Web.Models;
using System.Reflection;

namespace SV21T1020896.Web.Controllers
{
    [Authorize(Roles = $"{WebUserRoles.ADMINISTRATOR},{WebUserRoles.EMPLOYEE}")]
    public class ProductController : Controller
    {
        private const int PAGE_SIZE = 40;
        private const string PRODUCT_SEARCH_CONDITION = "ProductSearchCondition";

        public IActionResult Index()
        {
            ProductSearchInput? condition = ApplicationContext.GetSessionData<ProductSearchInput>(PRODUCT_SEARCH_CONDITION);
            if (condition == null)
                condition = new ProductSearchInput()
                {
                    Page = 1,
                    PageSize = PAGE_SIZE,
                    SearchValue = "",
                    CategoryID = 0,
                    SupplierID = 0,
                    MinPrice = 0,
                    MaxPrice = 0
                };
            return View(condition);
        }
        public IActionResult Search(ProductSearchInput condition)
        {
            int rowCount;
            var data = ProductDataService.ListProducts(out rowCount, condition.Page, condition.PageSize, condition.SearchValue ?? "", condition.CategoryID, condition.SupplierID, condition.MinPrice, condition.MaxPrice);
            ProductSearchResult model = new ProductSearchResult()
            {
                Page = condition.Page,
                PageSize = condition.PageSize,
                SearchValue = condition.SearchValue ?? "",
                RowCount = rowCount,
                CategoryID = condition.CategoryID,
                SupplierID = condition.SupplierID,
                MinPrice = condition.MinPrice,
                MaxPrice = condition.MaxPrice,
                Data = data
            };

            ApplicationContext.SetSessionData(PRODUCT_SEARCH_CONDITION, condition);

            return View(model);
        }

        public IActionResult Create()
        {
            ViewBag.Title = "Bổ sung sản phẩm mới";
            var data = new Product()
            {
                ProductID = 0,
                IsSelling = false,
                Photo = "noproduct.png"
            };
            return View("Edit", data);
        }

        public IActionResult Edit(int id = 0)
        {
            ViewBag.Title = "Cập nhật thông tin sản phẩm";
            var data = ProductDataService.GetProduct(id);
            if(data == null)
            {
                return RedirectToAction("Index");
            }
            return View(data);
        }
        public IActionResult Delete(int id = 0)
        {
            if (Request.Method == "POST")
            {
                ProductDataService.DeleteProduct(id);
                return RedirectToAction("Index");
            }

            var data = ProductDataService.GetProduct(id);
            if(data == null)
            {
                return RedirectToAction("Index");
            }
            return View(data); 
        }

        [HttpPost]
        public IActionResult Save(Product data, IFormFile? _Photo)
        {
            if (_Photo != null)
            {
                string fileName = $"{DateTime.Now.Ticks}-{_Photo.FileName}";
                string filePath = Path.Combine(ApplicationContext.WebRootPath, @"images\products", fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    _Photo.CopyTo(stream);
                }
                data.Photo = fileName;
            }

            ViewBag.Title = data.ProductID == 0 ? "Bổ sung mặt hàng mới" : "Cập nhật thông tin mặt hàng";

            //kiem tra dl dau vao
            if (string.IsNullOrWhiteSpace(data.ProductName))
                ModelState.AddModelError(nameof(data.ProductName), "Tên mặt hàng không được để trống");

            //ten loai hang
            if(data.CategoryID <= 0)
            {
                ModelState.AddModelError("CategoryName", "Tên loại hàng không được để trống");
            }

            //ten nha cung cap
            if (data.SupplierID <= 0)
            {
                ModelState.AddModelError("SupplierName", "Tên nhà cung cấp không được để trống");
            }

            if (string.IsNullOrWhiteSpace(data.Unit))
                ModelState.AddModelError(nameof(data.Unit), "Đơn vị không được để trống");

            //gia hang
            if(data.Price <= 0)
            {
                ModelState.AddModelError(nameof(data.Price), "Giá mặt hàng không thể bé hơn hoặc bằng 0");
            }

            //dua vao thuoc tinh IsValid cua modelstate de biet co ton tai loi hay khong?
            if (ModelState.IsValid == false)
            {
                return View("Edit", data);
            }
            try
            {
                if (data.ProductID == 0)
                {
                    //them
                    int id = ProductDataService.AddProduct(data);
                    if (id <= 0)
                    {
                        ModelState.AddModelError(nameof(data.ProductName), "Tên mặt hàng này đã tồn tại");
                        return View("Edit", data);
                    }
                    data.ProductID = id;
                }
                else
                {
                    //cap nhat
                    bool result = ProductDataService.UpdateProduct(data);
                    if (result == false)
                    {
                        ModelState.AddModelError(nameof(data.ProductName), "Tên mặt hàng này đã tồn tại");
                        return View("Edit", data);
                    }
                }
                
                return RedirectToAction("Edit", new {id = data.ProductID});
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("Error", ex.Message);
                return View("Edit", data);
            }
        }

        public IActionResult Photo(int id = 0, string method = "", int photoId = 0)
        {
            switch (method)
            {
                case "add":
                    ViewBag.Title = "Bổ sung ảnh cho mặt hàng";
                    var data = new ProductPhoto
                    {
                        ProductID = id,
                        PhotoID = photoId,
                        IsHidden = true,
                        Photo = "noproduct.png"
                    };
                    return View(data);
                case "edit":
                    ViewBag.Title = "Thay đổi ảnh của mặt hàng";
                    var data_edit = ProductDataService.GetPhoto(photoId);
                    if (data_edit == null)
                    {
                        return RedirectToAction("Edit");
                    }
                    return View(data_edit);
                case "delete":
                    ProductDataService.DeletePhoto(photoId);
                    return RedirectToAction("Edit", new { id = id });
                default:
                    return RedirectToAction("Index");
            }
        }

        public IActionResult IndexPhoto(int productID)
        {
            var data = ProductDataService.ListPhotos(productID);
            return View(data);
        }

        [HttpPost]
        public IActionResult SavePhoto(ProductPhoto data, IFormFile? _Photo)
        {

            if (_Photo != null)
            {
                string fileName = $"{DateTime.Now.Ticks}-{_Photo.FileName}";
                string filePath = Path.Combine(ApplicationContext.WebRootPath, @"images\products", fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    _Photo.CopyTo(stream);
                }
                data.Photo = fileName;
            }


            if (string.IsNullOrWhiteSpace(data.Description))
            {
                ModelState.AddModelError(nameof(data.Description), "Vui lòng nhập mô tả ảnh");
            }

            if (data.DisplayOrder <= 0)
            {
                ModelState.AddModelError(nameof(data.DisplayOrder), "Vui lòng nhập thứ tự hiển thị ảnh");
            }

            //dua vao thuoc tinh IsValid cua modelstate de biet co ton tai loi hay khong?
            if (ModelState.IsValid == false)
            {
                return View("Photo", data);
            }
            try
            {
                if (data.PhotoID == 0)
                {
                    //them
                    ProductDataService.AddPhoto(data);
                }
                else
                {
                    //cap nhat
                    ProductDataService.UpdatePhoto(data);
                }

                return RedirectToAction("Edit", new { id = data.ProductID });
            }
            catch (Exception ex) 
            {
                ModelState.AddModelError("Error", ex.Message);
                return View("Photo", data);
            }
        }



        public IActionResult Indexattribute(int productId)
        {
            var data = ProductDataService.ListAttributes(productId);
            return View(data);
        }

        [HttpPost]
        public IActionResult SaveAttribute(ProductAttribute data)
        {
            ViewBag.Title = data.AttributeID == 0 ? "Bổ sung thuộc tính cho mặt hàng" : "Cập nhật thuộc tính cho mặt hàng";
            if (string.IsNullOrWhiteSpace(data.AttributeName))
            {
                ModelState.AddModelError(nameof(data.AttributeName), "Vui lòng nhập tên thuộc tính của mặt hàng");
            }
            if (string.IsNullOrWhiteSpace(data.AttributeValue))
            {
                ModelState.AddModelError(nameof(data.AttributeValue), "Vui lòng nhập giá trị của mặt hàng");
            }
            if (data.DisplayOrder <= 0)
            {
                ModelState.AddModelError(nameof(data.DisplayOrder), "Vui lòng nhập thứ tự hiển thị thuộc tính");
            }
            if (ModelState.IsValid == false)
            {
                return View("Attribute", data);
            }
            try
            {
                if (data.AttributeID == 0)
                {
                    //them
                    int id = (int)ProductDataService.AddAttribute(data);
                    if(id == -1)
                    {
                        ModelState.AddModelError(nameof(data.AttributeName), "Tên thuộc tính đã tồn tại");
                        return View("Attribute", data);
                    }
                }
                else
                {
                    bool result = ProductDataService.UpdateAttribute(data);
                    if (result == false)
                    {
                        ModelState.AddModelError(nameof(data.AttributeName), "Tên thuộc tính đã tồn tại");
                        return View("Attribute", data);
                    }
                }

                return RedirectToAction("Edit", new { id = data.ProductID });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("Error", ex.Message);
                return View("Attribute", data);
            }
        }

        public IActionResult Attribute(int id = 0, string method = "", int attributeId = 0)
        {
            switch (method)
            {
                case "add":
                    ViewBag.Title = "Bổ sung thuộc tính cho mặt hàng";
                    var data = new ProductAttribute
                    {
                        ProductID = id,
                        AttributeID = attributeId
                    };
                    return View(data);
                case "edit":
                    ViewBag.Title = "Thay đổi thuộc tính cho mặt hàng";
                    var data_edit = ProductDataService.GetAttribute(attributeId);
                    if (data_edit == null)
                    {
                        return RedirectToAction("Edit");
                    }
                    return View(data_edit);
                case "delete":
                    ProductDataService.DeleteAttribute(attributeId);
                    return RedirectToAction("Edit", new { id = id });
                default:
                    return RedirectToAction("Index");
            }
        }
    }
}
