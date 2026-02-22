using Microsoft.AspNetCore.Mvc;
using OnlineShopWebApp.Models;
using OnlineShopWebApp.Repositories;

namespace OnlineShopWebApp.Controllers
{
    public class AdminController(IProductRepository productRepository, IOrdersRepository ordersRepository) : Controller
    {
        #region Orders
        public IActionResult Orders()
        {
            var orders = ordersRepository.GetAll();
            return View(orders);
        }

        public IActionResult DetailOrder(Guid orderId)
        {
            var orders = ordersRepository.TryGetById(orderId);
            return View(orders);
        }

        public IActionResult UpdateOrderStatus(Guid orderId, OrderStatus status)
        {
            ordersRepository.UpdateStatus(orderId, status);
            return RedirectToAction(nameof(Orders));
        }

        #endregion

        public IActionResult Users()
        {
            return View();
        }
        public IActionResult Roles()
        {
            return View();
        }
        #region Products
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
        #endregion
    }
}
