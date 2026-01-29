using Microsoft.AspNetCore.Mvc;

namespace WebApplication5.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
