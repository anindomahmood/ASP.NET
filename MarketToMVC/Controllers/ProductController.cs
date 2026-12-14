using Microsoft.AspNetCore.Mvc;
using MarketToMVC.Models;


namespace MarketToMVC.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Index()
        {
            Product[] product = new Product[5];

            for (int i = 0; i < product.Length; i++)
            {
                var Products = new Product
                {
                    id = i + 1,
                    name = $"Product{i + 1}",
                    price = 500 + i
                };
                product[i] = Products;
            }

            return View(product);
        }

        [Route("Product/Details/{id}")]
        public IActionResult Details(int id)
        {
               return View(id);
        }

    }
           
}
