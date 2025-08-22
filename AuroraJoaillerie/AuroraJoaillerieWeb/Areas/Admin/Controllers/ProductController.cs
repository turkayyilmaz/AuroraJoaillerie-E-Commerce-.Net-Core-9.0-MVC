using AuroraJoaillerieWeb.Data;
using AuroraJoaillerieWeb.Entities;
using AuroraJoaillerieWeb.Models;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AuroraJoaillerieWeb.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductController : Controller
    {
        public int pageSize = 8;
        private readonly IMapper _mapper;
        private readonly AppDbContext _context;
        public ProductController(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<IActionResult> Index(int page = 1)
        {
            //IQueryable tutuyorum ürünleri
            var query = _context.Products.Include(x => x.Category).AsNoTracking();

            var products = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

            var productDto = _mapper.Map<List<ProductViewModel>>(products);
            var model = new ProductListViewModel
            {
                Products = productDto,
                PageInfo = new PageInfo
                {
                    TotalItems = await query.CountAsync(),
                    ItemsPerPage = pageSize,
                    CurrentPage = page  
                }
            };
            return View(model);
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.Categories = GetAllCategories();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(ProductCreateViewModel model)
        {
            if (model.ImageFile is not null)
            {
                long maxSize = 1 * 1024 * 1024; //1024 byte 1kb dir 1mb ise 1024 * 1024 tür.
                if (model.ImageFile.Length > maxSize)
                {
                    ModelState.AddModelError(nameof(model.ImageFile), "Resim boyutu 5 mb'dan büyük olamaz.");
                }
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
                var extension = Path.GetExtension(model.ImageFile.FileName); //abc.jpg' deki .jpg'i alır.
                if (!allowedExtensions.Contains(extension))
                {
                    //bu ilk "" prop ismi yazarsan örneğin ProductName gibi
                    //ona özel çıkar boş bırakırsan asp-validation-summary="All" da çıkar
                    ModelState.AddModelError(nameof(model.ImageFile), "Geçersiz dosya türü. Sadece .jpg, .jpeg veya .png uzantılı dosyalar yükleyebilirsiniz.");
                }
            }
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = GetAllCategories();
                return View(model);
            }
            var randomFile = $"{Guid.NewGuid().ToString()}{model.ImageFile.FileName}"; //dosyanın yeni ismi.
            var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/products", randomFile);

            using (var stream = new FileStream(path, FileMode.Create))
            {
                await model.ImageFile.CopyToAsync(stream);
            }
            var productEntity = _mapper.Map<Product>(model);
            productEntity.ImageUrl = randomFile;
            await _context.Products.AddAsync(productEntity);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index", "Product", new { area = "Admin" });
        }
        [HttpGet]
        public async Task<IActionResult> Update(int? id)
        {
            if (id is null)
            {
                return BadRequest("There is no any id number");
            }
            var product = await _context.Products.FirstOrDefaultAsync(x => x.ProductId == id);
            if (product == null)
            {
                return BadRequest("There is no any product.");
            }
            ViewBag.Categories = GetAllCategories();
            var productDto = _mapper.Map<ProductUpdateViewModel>(product);
            return View(productDto);
        }
        [HttpPost]
        public async Task<IActionResult> Update(ProductUpdateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = GetAllCategories();
                return View(model);
            }
            if (model is null)
            {
                return BadRequest("Product should be fill in.");
            }
            if (model.ImageFile is not null)
            {
                var oldImageUrl = model.ImageUrl;
                long maxSize = 5 * 1024 * 1024; //1024 byte 1kb dir 1mb ise 1024 * 1024 tür.
                if (model.ImageFile.Length > maxSize)
                {
                    ModelState.AddModelError(nameof(model.ImageFile), "Resim boyutu 5 mb'dan büyük olamaz.");
                    ViewBag.Categories = GetAllCategories();
                    return View(model);
                }
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
                var extension = Path.GetExtension(model.ImageFile.FileName); //abc.jpg' deki .jpg'i alır.
                if (!allowedExtensions.Contains(extension))
                {
                    //bu ilk "" prop ismi yazarsan örneğin ProductName gibi
                    //ona özel çıkar boş bırakırsan asp-validation-summary="All" da çıkar
                    ModelState.AddModelError(nameof(model.ImageFile), "Geçersiz dosya türü. Sadece .jpg, .jpeg veya .png uzantılı dosyalar yükleyebilirsiniz.");
                    ViewBag.Categories = GetAllCategories();
                    return View(model);
                }
                var randomFileName = $"{Guid.NewGuid()}{extension}";
                var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/products", randomFileName);
                using (var stream = new FileStream(path, FileMode.Create))
                {
                    await model.ImageFile.CopyToAsync(stream);
                }
                model.ImageUrl = randomFileName;
                if (!string.IsNullOrEmpty(oldImageUrl))
                {
                    var oldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/products", oldImageUrl);
                    if (System.IO.File.Exists(oldPath))
                    {
                        System.IO.File.Delete(oldPath);
                    }
                }
            }
            var product = await _context.Products.AsNoTracking().FirstOrDefaultAsync(p => p.ProductId == model.ProductId);
            if (product == null) return NotFound();

            var updatedProduct = _mapper.Map<Product>(model);
            updatedProduct.CreatedDate = product.CreatedDate; // Oluşturma tarihini koru
            updatedProduct.UpdatedDate = DateTime.Now;

            _context.Products.Update(updatedProduct);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index", "Product", new { area = "Admin" });
        }
        public IActionResult Delete(int? id)
        {
            if (id == null)
            {
                return BadRequest("There is no id.");
            }
            var product = _context.Products.FirstOrDefault(x => x.ProductId == id);
            if (product is null)
            {
                return BadRequest("Product is null");
            }
            _context.Products.Remove(product);
            _context.SaveChanges();
            return RedirectToAction("Index", "Product", new { area = "Admin" });
        }
        private SelectList GetAllCategories()
        {
            return new SelectList(_context.Categories.ToList(), "CategoryId", "CategoryName", "1");
        }

    }
}
