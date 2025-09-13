using _21T1020896.BusinessLayers;
using LiteCommerce.Web;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV21T1020896.DomainModels;
using SV21T1020896.Web.Models;

namespace SV21T1020896.Web.Controllers
{
    [Authorize(Roles = $"{WebUserRoles.ADMINISTRATOR},{WebUserRoles.EMPLOYEE}")]
    public class SupplierController : Controller
    {
        private const int PAGE_SIZE = 10;
        private const string SUPPLIER_SEARCH_CONDITION = "SupplierSearchCondition";

        public IActionResult Index()
        {
            PaginationSearchInput? condition = ApplicationContext.GetSessionData<PaginationSearchInput>(SUPPLIER_SEARCH_CONDITION);
            if (condition == null)
                condition = new PaginationSearchInput()
                {
                    Page = 1,
                    PageSize = PAGE_SIZE,
                    SearchValue = ""
                };
            return View(condition);
        }
        public IActionResult Search(PaginationSearchInput condition)
        {
            int rowCount;
            var data = CommonDataService.ListOfSuppliers(out rowCount, condition.Page, condition.PageSize, condition.SearchValue ?? "");
            SupplierSearchResult model = new SupplierSearchResult()
            {
                Page = condition.Page,
                PageSize = condition.PageSize,
                SearchValue = condition.SearchValue ?? "",
                RowCount = rowCount,
                Data = data
            };

            ApplicationContext.SetSessionData(SUPPLIER_SEARCH_CONDITION, condition);

            return View(model);
        }

        public IActionResult Create()
        {
            ViewBag.Title = "Bổ sung nhà cung cấp mới";
            var data = new Supplier()
            {
                SupplierID = 0
            };
            return View(data);
        }

        public IActionResult Edit(int id = 0)
        {
            ViewBag.Title = "Cập nhật thông tin nhà cung cấp";
            var data = CommonDataService.GetSupplier(id);
            if(data == null)
            {
                return RedirectToAction("Index");
            }

            return View("Create", data);
        }

        public IActionResult Delete(int id = 0)
        {
            if(Request.Method == "POST")
            {
                CommonDataService.DeleteSupplier(id);
                return RedirectToAction("Index");
            }
            var data = CommonDataService.GetSupplier(id);
            if(data == null)
            {
                return RedirectToAction("Index");
            }
            return View(data);
        }

        public IActionResult Save(Supplier data)
        {
            ViewBag.Title = data.SupplierID == 0 ? "Bổ sung nhà cung cấp mới" : "Cập nhật thông tin Nhà cung cấp";

            //kiem tra dl dau vao
            if (string.IsNullOrWhiteSpace(data.SupplierName))
                ModelState.AddModelError(nameof(data.SupplierName), "Tên nhà cung cấp không được để trống");
            if (string.IsNullOrWhiteSpace(data.ContactName))
                ModelState.AddModelError(nameof(data.ContactName), "Liên hệ không được để trống");
            if (string.IsNullOrWhiteSpace(data.Phone))
                ModelState.AddModelError(nameof(data.Phone), "Số điện thoại không được để trống");
            if (string.IsNullOrWhiteSpace(data.Email))
                ModelState.AddModelError(nameof(data.Email), "Email không được để trống");
            if (string.IsNullOrWhiteSpace(data.Address))
                ModelState.AddModelError(nameof(data.Address), "Địa chỉ không được để trống");
            if (string.IsNullOrEmpty(data.Provice))
                ModelState.AddModelError(nameof(data.Provice), "Tỉnh thành không được để trống");

            //dua vao thuoc tinh IsValid cua modelstate de biet co ton tai loi hay khong?
            if (ModelState.IsValid == false)
            {
                return View("Create", data);
            }
            try
            {
                if (data.SupplierID == 0)
                {
                    //them
                    int id = CommonDataService.AddSupplier(data);
                    if (id == -1)
                    {
                        ModelState.AddModelError(nameof(data.Email), "Email đã tồn tại");
                        return View("Create", data);
                    }
                    else if (id == -2)
                    {
                        ModelState.AddModelError(nameof(data.Phone), "Số điện thoại đã tồn tại");
                        return View("Create", data);
                    }
                    else if (id == -3)
                    {
                        ModelState.AddModelError(nameof(data.Email), "Email đã tồn tại");
                        ModelState.AddModelError(nameof(data.Phone), "Số điện thoại đã tồn tại");
                        return View("Create", data);
                    }
                }
                else
                {
                    //cap nhat
                    bool result = CommonDataService.UpdateSupplier(data);
                    if (result == false)
                    {
                        ModelState.AddModelError(nameof(data.Email), "Số điện thoại hoặc Email đã tồn tại");
                        ModelState.AddModelError(nameof(data.Phone), "Số điện thoại hoặc Email đã tồn tại");
                        return View("Create", data);
                    }
                }

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("Error", ex.Message);
                return View("Create", data);
            }
        }

    }
}
