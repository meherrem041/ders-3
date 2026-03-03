using Microsoft.AspNetCore.Mvc;
using tapsiriq_3.Models;
using System.Collections.Generic;
namespace tapsiriq_3.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Index()
        {
            var products = new List<Product>()
            {
                new Product { Title = "Laptop", Price = 1200 },
                new Product { Title = "Telefon", Price = 800 },
                new Product { Title = "Monitor", Price = 400 }
            };
            return View(products);
        }
    }
}
