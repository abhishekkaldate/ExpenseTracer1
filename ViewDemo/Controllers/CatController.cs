using Microsoft.AspNetCore.Mvc;
using ViewDemo.Models;

namespace ViewDemo.Controllers
{
    public class CatController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            List<Category> categories = new List<Category>()
            {
                new Category { Id = 1, Name = "anil", Description = "anil Description" },
                new Category { Id = 2, Name = "sunil", Description = "sunil Description" },
                new Category { Id = 3, Name = "pawar", Description = "pawar Description" },
            };
         
            return View(categories);
        }

        [HttpGet]
        public ViewResult create()
        {
            return View();
        }

        //[HttpPost]
        //public ActionResult create( int Id, string Name, string Description)
        //{
        //    int id = Id;
        //    string name = Name;
        //    string description = Description;

        //    return View();
        //}

        [HttpPost]
        public ActionResult create(Category category)
        {
            int id = category.Id;
            string name = category.Name;
            string description = category.Description;

            return View();
        }

        [HttpGet]
        public ViewResult Details()
        {
            Category category = new Category() 
            { Id = 1, Name = "anil", Description = "anil Description" };
           
            return View(category);
        }

        [HttpGet]
        public ViewResult Edit()
        {
            Category category = new Category()
            { Id = 1, Name = "anil", Description = "anil Description" };

            return View(category);
        }

        [HttpPost]
        public ActionResult Edit(Category cat)
        {
            Category category = new Category()
            { Id = 1, Name = "anil", Description = "anil Description" };

            return View(category);
        }
    }
}
