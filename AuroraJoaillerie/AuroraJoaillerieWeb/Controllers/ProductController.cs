using AuroraJoaillerieWeb.Data;
using AuroraJoaillerieWeb.Models;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace AuroraJoaillerieWeb.Controllers
{
    public class ProductController : Controller
    {
        int pageSize = 2;
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        public ProductController(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<IActionResult> Index(string category, int page = 1)
        {
            var query = _context.Products.AsNoTracking();
            if(category == "index")
            {
                category = string.Empty;
            }
            if (!String.IsNullOrEmpty(category))
            {
                query = query.Include(x => x.Category).Where(x => x.Category.CategoryName
                    .ToLower().Replace("ç", "c")
                    .Replace("ğ", "g")
                    .Replace("ı", "i")
                    .Replace("ö", "o")
                    .Replace("ş", "s")
                    .Replace("ü", "u")
                    .Replace(" ", "-") == category.ToLower());
            }
            var products = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            var productsDto = _mapper.Map<List<ProductViewModel>>(products);
            var model = new ProductListViewModel
            {
                Products = productsDto,
                CurrentCategory = category,
                PageInfo = new PageInfo
                {
                    CurrentPage = page,
                    ItemsPerPage = pageSize,
                    TotalItems = query.Count()
                }
            };
            return View(model);
        }
    }
}
