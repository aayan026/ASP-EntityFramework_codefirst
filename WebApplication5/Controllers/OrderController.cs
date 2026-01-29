using Microsoft.AspNetCore.Mvc;

namespace WebApplication5.Controllers
{
    public class OrderController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
