using ClothingStoreProject.AppData;
using ClothingStoreProject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClothingStoreProject.Components
{
    public class CategoryViewComponent : ViewComponent
    {
        private readonly AppDBContext _context;
        public CategoryViewComponent(AppDBContext _context)
        {
            this._context = _context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            List<Category> categories = await this._context.Categories.ToListAsync();
            return View(categories);
        }
    }
}
