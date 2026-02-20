using Microsoft.AspNetCore.Mvc;
using OnlineShopWebApp.Repositories;

namespace OnlineShopWebApp.Controllers
{
    public class CartController : Controller
    {
        private readonly CartsRepository _cartRepository;
        private readonly ProductRepository _productRepository;

        public CartController(CartsRepository cartRepository, ProductRepository productRepository)
        {
            _cartRepository = cartRepository;
            _productRepository = productRepository;
        }

        public IActionResult Index()
        {
            var cart = _cartRepository.TryGetByUserId(Constants.UserId);
            return View(cart);
        }

        public IActionResult Add(int productId)
        {
            var product = _productRepository.TryGetById(productId);
            _cartRepository.Add(product, Constants.UserId);
            return RedirectToAction("Index");
        }
    }
}
