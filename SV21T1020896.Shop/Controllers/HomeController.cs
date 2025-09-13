using _21T1020896.BusinessLayers;
using Microsoft.AspNetCore.Mvc;
using SV21T1020896.Shop.Models;
using System.Diagnostics;

namespace SV21T1020896.Shop.Controllers
{
    public class HomeController : Controller
    {
        private const int PAGE_SIZE = 25;
        private const string PRODUCT_SEARCH_CONDITION = "ProductSearchCondition";


        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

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
            //TODO: Khi ấn phân trang không lưu section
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

        public IActionResult ProductDetails(int id = 0)
        {
            var data = ProductDataService.GetProduct(id);
            if (data == null)
            {
                return RedirectToAction("Index");
            }
            return View(data);
        }
        public IActionResult GetSearchForm()
        {
            return PartialView("~/Views/Shared/_FormSearch.cshtml");
        }
        public IActionResult IndexPhoto(int productID)
        {
            var data = ProductDataService.ListPhotos(productID);
            return View(data);
        }
        public IActionResult Indexattribute(int productId)
        {
            var data = ProductDataService.ListAttributes(productId);
            return View(data);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
