using AuroraJoaillerieWeb.Entities;
using Microsoft.AspNetCore.Mvc;

namespace AuroraJoaillerieWeb.ViewComponents
{

    public class _CartSummary : ViewComponent
    {
        private Cart cart;
        public _CartSummary(Cart cartService)
        {
            cart = cartService;
        }
        public IViewComponentResult Invoke()
        {
            return View(cart);
        }
    }
}
