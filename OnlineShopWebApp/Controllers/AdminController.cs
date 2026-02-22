using Microsoft.AspNetCore.Mvc;
using OnlineShopWebApp.Models;
using OnlineShopWebApp.Repositories;

namespace OnlineShopWebApp.Controllers
{
    public class AdminController(IProductRepository productRepository) : Controller
    {
        public IActionResult Orders()
        {
            return View();
        }
        public IActionResult Users()
        {
            return View();
        }
        public IActionResult Roles()
        {
            return View();
        }
        public IActionResult Products()
        {
            var products = productRepository.GetAll();
            return View(products);
        }

        public IActionResult DeleteProduct(int id)
        {
            productRepository.Delete(id);
            return RedirectToAction("Products");
        }

        public ActionResult AddProduct()
        {
            return View();
        }
        [HttpPost]
        public ActionResult AddProduct(Product product)
        {
            if (!ModelState.IsValid)
            {
                return View(product);
            }

            productRepository.Add(product);
            return RedirectToAction("Products");
        }

        public ActionResult UpdateProduct(int id)
        {
            var product = productRepository.TryGetById(id);
            return View(product);
        }
        [HttpPost]
        public ActionResult UpdateProduct(Product product)
        {
            if (!ModelState.IsValid)
            {
                return View(product);
            }

            productRepository.Update(product);
            return RedirectToAction("Products");
        }
    }
}
