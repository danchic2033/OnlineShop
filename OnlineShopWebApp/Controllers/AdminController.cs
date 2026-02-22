using Microsoft.AspNetCore.Mvc;
using OnlineShopWebApp.Models;
using OnlineShopWebApp.Repositories;

namespace OnlineShopWebApp.Controllers
{
    public class AdminController(IProductRepository productRepository,
                                IOrdersRepository ordersRepository,
                                IRolesRepository rolesRepository) : Controller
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

        #region Roles
        public IActionResult Roles()
        {
            var roles = rolesRepository.GetAll();
            return View(roles);
        }

        public IActionResult AddRole()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddRole(Role role)
        {
            if (rolesRepository.TryGetByName(role.Name) != null)
            {
                ModelState.AddModelError("", "Такая роль уже существует!");
            }

            if (!ModelState.IsValid)
            {
                return View(role);
            }

            rolesRepository.Add(role);

            return RedirectToAction(nameof(Roles));
        }

        public IActionResult DeleteRole(Guid roleId)
        {
            rolesRepository.Delete(roleId);

            return RedirectToAction(nameof(Roles));
        }
        #endregion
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
