using Microsoft.AspNetCore.Mvc;
using ValidationToEF.Models;

namespace ValidationToEF.Controllers
{
    public class ProductController : Controller
    {

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Product product)
        {
            if (!ModelState.IsValid)
            {
                return View(product);
            }
            return View("Create", product);
        }
    }
}
