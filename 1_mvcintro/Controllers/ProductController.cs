using Microsoft.AspNetCore.Mvc;

namespace _1_mvcintro.Controllers
{
    public class ProductController : Controller
    {
        public string Index1()
        {
            return "Product method controller called";
        }

        public string Index2()
        {
            return "<h1> String called with Index </h1>";
        }
    }
}
