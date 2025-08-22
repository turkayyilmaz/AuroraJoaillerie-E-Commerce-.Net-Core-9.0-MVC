using Microsoft.AspNetCore.Mvc;

namespace AuroraJoaillerieWeb.ViewComponents
{
    public class _FeaturedProducts : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
