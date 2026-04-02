using Microsoft.AspNetCore.Mvc;

namespace Fullstack_Devs.Controllers
{
    public class OrderController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
