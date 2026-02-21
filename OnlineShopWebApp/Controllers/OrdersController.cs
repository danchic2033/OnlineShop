using Microsoft.AspNetCore.Mvc;
using OnlineShopWebApp.Models;
using OnlineShopWebApp.Repositories;

namespace OnlineShopWebApp.Controllers
{
    public class OrdersController : Controller
    {
        private readonly ICartsRepository _cartRepository;
        private readonly IOrdersRepository _ordersRepository;

        public OrdersController(ICartsRepository cartRepository, IOrdersRepository ordersRepository)
        {
            _cartRepository = cartRepository;
            _ordersRepository = ordersRepository;
        }

        public IActionResult Index()
        {
            var cart = _cartRepository.TryGetByUserId(Constants.UserId);
            return View(cart);
        }

        [HttpPost]
        public IActionResult Buy(DeliveryUser deliveryUser)
        {
            var cart = _cartRepository.TryGetByUserId(Constants.UserId);

            if (cart == null)
            {
                return RedirectToAction("Index", "Home");
            }

            var order = new Order
            {
                UserId = Constants.UserId,
                Items = cart.Items,
                DeliveryUser = deliveryUser
            };

            _ordersRepository.Add(order);

            _cartRepository.Clear(Constants.UserId);

            return RedirectToAction("Success");
        }
        public IActionResult Success()
        {
            return View();
        }

    }
}
