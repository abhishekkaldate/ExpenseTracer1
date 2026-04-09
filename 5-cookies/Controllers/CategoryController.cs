using Microsoft.AspNetCore.Mvc;

namespace _5_cookies.Controllers
{
    public class CategoryController : Controller
    {
        public IActionResult Index1()
        {
            //stored data from session
            HttpContext.Session.SetString("name", "Abhi");

            return View();
        }

        public IActionResult Index2()
        {
            //read data from session

            ViewBag.name = HttpContext.Session.GetString("name");
            return View();
        }
    }
}
