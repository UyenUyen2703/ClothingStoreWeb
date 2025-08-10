using ClothingStoreProject.AppData;
using ClothingStoreProject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClothingStoreProject.Controllers
{
    public class ProductController : Controller
    {
        private readonly AppDBContext _context;

        public ProductController(AppDBContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View();
        }

        //san pham moi theo thang
        public IActionResult Lastest()
        {
            var now = DateTime.Now;
            var productsThisMonth = _context.Products
                .Where(p => p.Date.HasValue &&
                            p.Date.Value.Month == now.Month &&
                            p.Date.Value.Year == now.Year)
                .OrderByDescending(p => p.Date)
                .ToList();

            return View(productsThisMonth);
        }

        //san pham sale off
        public IActionResult SaleOff()
        {
            var product = _context.Products.Where(p => p.Discount.HasValue && p.Discount > 0).ToList();
            return View(product);
        }

        public IActionResult Detail(int id)
        {
            Product product = (Product)this._context.Products.Find(id);

            return View(product);
        }

        public IActionResult ListProducts(int id)
        {
            List<Product> plist = this._context.Products.Where(c => c.CategoryId == id).ToList();
            return View(plist);
        }

        // GET: Products/Create
        public IActionResult Create()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product)
        {
            if (ModelState.IsValid)
            {
                if (product.Date == null)
                {
                    product.Date = DateTime.Now;
                }

                _context.Add(product);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(product);
        }

        //Admin
        // GET: Products/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();

            return View(product);
        }

        // POST: Products/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Product product)
        {
            if (id != product.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(product);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(product);
        }

        // GET: Products/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var product = await _context.Products
                .FirstOrDefaultAsync(m => m.Id == id);
            if (product == null) return NotFound();

            return View(product);
        }

        // POST: Products/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.Products.FindAsync(id);
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public IActionResult OnGetPartial() =>
        new PartialViewResult
        {
            ViewName = "_ProductPartialView",
            ViewData = ViewData,
        };

    }
}
