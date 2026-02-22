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

            var order = new Order()
            {
                Items = cart?.Items ?? [],
            };

            return View(order);
        }

        [HttpPost]
        public IActionResult Buy(Order order)
        {
            var cart = _cartRepository.TryGetByUserId(Constants.UserId);

            if (cart == null)
            {
                return View(nameof(Index), order);
            }

            order.Items = cart.Items;
            order.UserId = Constants.UserId;

            if (!ModelState.IsValid)
            {
                return View(nameof(Index), order);
            }

            _ordersRepository.Add(order);

            _cartRepository.Clear(Constants.UserId);

            return RedirectToAction(nameof(Success));
        }
        public IActionResult Success()
        {
            return View();
        }

    }
}
