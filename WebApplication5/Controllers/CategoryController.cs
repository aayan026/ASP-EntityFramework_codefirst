using Microsoft.AspNetCore.Mvc;

namespace WebApplication5.Controllers
{
    public class CategoryController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
