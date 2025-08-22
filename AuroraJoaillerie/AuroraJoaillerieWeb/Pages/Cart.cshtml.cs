using AuroraJoaillerieWeb.Data;
using AuroraJoaillerieWeb.Entities;
using AuroraJoaillerieWeb.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AuroraJoaillerieWeb.Pages
{
    public class CartModel : PageModel
    {
        private readonly AppDbContext _context;
        public CartModel(AppDbContext context, Cart cartService)
        {
            _context = context;
            //Cart Servisimizi inject ediyoruz
            Cart = cartService;
        }
        // Cart modelimizi ekleyelim
        public Cart? Cart { get; set; }
        public void OnGet()
        {
            // cart keyine sahip sessionu alýyoruz yoksa boþ bir tane oluþturuyoruz
            //Cart = HttpContext.Session.GetJson<Cart>("cart") ?? new Cart();

            //yukarda DI yaptýk Cart'ýn içine otomatik olarak sessionu atýyoruz zaten ve diðer metotlarda da otomatik kullanýyoruz
        }
        // sepete ekle butonunun formundaki input:hidden ile id gönderiyorduk ya ha iþte onu kullanacaz
        public IActionResult OnPost(int Id)
        {
            var product = _context.Products.FirstOrDefault(x => x.ProductId == Id);
            if (product != null)
            {
                // sepete eklenecek ürün için tekrar session alýyoruz
                //Cart = HttpContext.Session.GetJson<Cart>("cart") ?? new Cart();
                Cart?.AddItem(product, 1);
                // bu sefer sessionu güncelliyoruz
                //HttpContext.Session.SetJson("cart", Cart);
            }
            return RedirectToPage("/cart");
        }
        public IActionResult OnPostRemove(int Id)
        {
            //bu iþlem iþe yaramaz
            //Cart.RemoveItem(Cart.Items.FirstOrDefault(p => p.Product.ProductId == Id).Product);
            //Cart = HttpContext.Session.GetJson<Cart>("cart") ?? new Cart();
            var product = _context.Products?.FirstOrDefault(y => y.ProductId == Id);
            Cart?.RemoveItem(product);
            //HttpContext.Session.SetJson("cart", Cart);
            return RedirectToPage("/cart");
        }
    }
}
