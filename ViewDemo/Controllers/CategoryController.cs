using Microsoft.AspNetCore.Mvc;

namespace ViewDemo.Controllers
{
    public class CategoryController : Controller
    {
        public IActionResult Index1()
        {
            return View();
        }
    }
}
