using AuroraJoaillerieWeb.Data;
using AuroraJoaillerieWeb.Models;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;

namespace AuroraJoaillerieWeb.ViewComponents
{
    public class _Category : ViewComponent
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        public _Category(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public IViewComponentResult Invoke()
        {
            //Program.cs'deki route şemamızda {category} olanın değerini alıyoruz. Sadece kolye-zincirler alır
            ViewBag.SelectedCategory = RouteData?.Values["category"];
            var categories = _context.Categories.Where(x => x.IsActive.Equals(true)).ToList();   
            return View(_mapper.Map<List<CategoryViewModels>>(categories));
        }
    }
}
