using Microsoft.AspNetCore.Mvc;

namespace AuroraJoaillerieWeb.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Details()
        {
            return BadRequest("Merhaba");
        }
    }
}
