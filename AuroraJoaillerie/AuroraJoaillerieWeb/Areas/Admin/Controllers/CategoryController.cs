using AuroraJoaillerieWeb.Data;
using AuroraJoaillerieWeb.Entities;
using AuroraJoaillerieWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;

namespace AuroraJoaillerieWeb.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CategoryController : Controller
    {
        private readonly AppDbContext _context;
        public CategoryController(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var model = await _context.Categories.AsNoTracking().Select(x => new CategoryViewModels
            {
                CategoryId = x.CategoryId,
                CategoryName = x.CategoryName,
                IsActive = x.IsActive,
                Products = x.Products
            }).ToListAsync();
            return View(model);
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromForm] CategoryCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var category = new Category()
            {
                CategoryName = model.CategoryName,
                IsActive = model.IsActive,
            };
            await _context.Categories.AddAsync(category);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Kategori başarıyla eklendi.";
            return RedirectToAction("index", "category", new { area = "admin" });
        }
        [HttpGet]
        public async Task<IActionResult> Update(int? id)
        {
            if (id is null)
            {
                return BadRequest("Id yok.");
            }
            var model = await _context.Categories.AsNoTracking().Select(x => new CategoryCreateViewModel
            {
                CategoryId = x.CategoryId,
                CategoryName = x.CategoryName,
                IsActive = x.IsActive,
            }).FirstOrDefaultAsync(x => x.CategoryId == id);
            if (model == null)
            {
                return BadRequest($"{id} numaralı kategori bulunamadı.");
            }
            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> Update(CategoryCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            if (model is null)
            {
                return BadRequest("Model boş.");
            }
            var category = await _context.Categories.AsNoTracking().FirstOrDefaultAsync(x => x.CategoryId.Equals(model.CategoryId));
            category.CategoryName = model.CategoryName;       
            category.IsActive = model.IsActive;
            _context.Categories.Update(category);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Kategori başarıyla güncellendi.";
            return RedirectToAction("index", "category", new { area = "admin" });
        }
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return BadRequest("Id yok.");
            }
            var category = await _context.Categories.AsNoTracking().FirstOrDefaultAsync(x => x.CategoryId.Equals(id));
            if (category == null)
            {
                return BadRequest("Model boş");
            }
            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Kategori başarıyla silindi.";
            return RedirectToAction("index", "category", new { area = "admin" });
        }
    }
}
