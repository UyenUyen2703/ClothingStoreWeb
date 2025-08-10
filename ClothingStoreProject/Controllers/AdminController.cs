using ClothingStoreProject.AppData;
using ClothingStoreProject.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;


namespace ClothingStoreProject.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly AppDBContext _context;

        public AdminController(AppDBContext context)
        {
            _context = context;
        }
        public IActionResult Dashboard(string viewType = "Product")
        {
            ViewBag.ViewType = viewType;

            if (viewType == "Category")
            {
                var categories = _context.Categories.ToList();
                return View("Dashboard", categories);
            }
            else
            {
                var products = _context.Products.Include(p => p.Category).ToList();
                return View("Dashboard", products);
            }
        }

        [HttpGet]
        public IActionResult CreateProduct()
        {
            ViewBag.CategoryList = new SelectList(_context.Categories, "Id", "Name");
            return View("ProductManager/CreateProduct");
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct(Product product, IFormFile imageFile)
        {
            if (imageFile != null && imageFile.Length > 0)
            {
                var fileName = Path.GetFileName(imageFile.FileName);

                var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "assets", "images");

                if (!Directory.Exists(uploadPath))
                {
                    Directory.CreateDirectory(uploadPath);
                }

                var filePath = Path.Combine(uploadPath, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await imageFile.CopyToAsync(stream);
                }

                product.Images = $"assets/images/{fileName}";
            }

            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return RedirectToAction("Dashboard");
        }


        // EDIT
        [HttpGet]
        public IActionResult EditProduct(int id)
        {
            var product = _context.Products.Find(id);
            if (product == null) return NotFound();
            ViewBag.Categories = _context.Categories.ToList();
            return View("ProductManager/EditProduct", product);
        }

        [HttpPost]
        public async Task<IActionResult> EditProduct(int id, Product updatedProduct, IFormFile imageFile) //IFormFile dung de tai tep len thông qua yêu cầu dữ liệu biểu mẫu (form data) dạng multipart/form-data.  
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();

            product.Name = updatedProduct.Name;
            product.Description = updatedProduct.Description;
            product.Price = updatedProduct.Price;
            product.Rating = updatedProduct.Rating;
            product.CategoryId = updatedProduct.CategoryId;

            if (imageFile != null && imageFile.Length > 0)
            {
                var fileName = Path.GetFileName(imageFile.FileName);
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await imageFile.CopyToAsync(stream);
                }

                product.Images = fileName;
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("Dashboard");
        }


        // DELETE
        [HttpPost]
        public IActionResult DeleteProduct(int id)
        {
            var product = _context.Products.Find(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                _context.SaveChanges();
            }
            return RedirectToAction("Dashboard");
        }

        [HttpGet]
        public IActionResult CreateCategory()
        {
            return View("CategoryManager/CreateCategory");
        }

        [HttpPost]
        public IActionResult CreateCategory(Category category)
        {
            if (ModelState.IsValid)
            {
                _context.Categories.Add(category);
                _context.SaveChanges();
                return RedirectToAction("Dashboard", new { viewType = "Category" });
            }
            return View("CategoryManager/CreateCategory", category);
        }

        // EDIT
        [HttpGet]
        public IActionResult EditCategory(int id)
        {
            var category = _context.Categories.Find(id);
            if (category == null) return NotFound();
            return View("CategoryManager/EditCategory", category);
        }

        [HttpPost]
        public IActionResult EditCategory(Category category)
        {
            if (ModelState.IsValid)
            {
                _context.Categories.Update(category);
                _context.SaveChanges();
                return RedirectToAction("Dashboard", new { viewType = "Category" });
            }
            return View("CategoryManager/EditCategory", category);
        }

        // DELETE
        [HttpPost]
        public IActionResult DeleteCategory(int id)
        {
            var category = _context.Categories.Find(id);
            if (category != null)
            {
                _context.Categories.Remove(category);
                _context.SaveChanges();
            }
            return RedirectToAction("Dashboard", new { viewType = "Category" });
        }


    }
}

