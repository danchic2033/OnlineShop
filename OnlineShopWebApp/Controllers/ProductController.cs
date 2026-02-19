using Microsoft.AspNetCore.Mvc;
using OnlineShopWebApp.Repositories;

namespace OnlineShopWebApp.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Index(int id)
        {
            var products = ProductRepository.GetAll();

            var product = products.FirstOrDefault(x => x.Id == id);
            return View(product);
        }
    }
}
