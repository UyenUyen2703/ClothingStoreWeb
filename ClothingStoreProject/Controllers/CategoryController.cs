using ClothingStoreProject.AppData;
using ClothingStoreProject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClothingStoreProject.Controllers
{
    public class CategoryController : Controller
    {
        private readonly AppDBContext _context;

        public CategoryController(AppDBContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            List<Product> productList = _context.Products.ToList();
            ViewBag.CategoryName = "Tất cả sản phẩm";
            ViewBag.CurrentCategoryId = null;
            return View("Index", productList);
        }
        public IActionResult Category(int id)
        {
            Category category = (Category)this._context.Categories.Find(id);
            var products = _context?.Products
            .Where(p => p.CategoryId == id)
            .ToList();

            ViewBag.CategoryName = category?.Name;
            ViewBag.CurrentCategoryId = id;
            return View("Index",products); // Trả về View với danh sách sản phẩm
        }
    }
}
