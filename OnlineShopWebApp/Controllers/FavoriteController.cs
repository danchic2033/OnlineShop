using Microsoft.AspNetCore.Mvc;
using OnlineShopWebApp.Repositories;

namespace OnlineShopWebApp.Controllers
{
    public class FavoriteController : Controller
    {
        private readonly IFavoritesRepository _favoritesRepository;
        private readonly IProductRepository _productRepository;
        public FavoriteController(IFavoritesRepository favoritesRepository, IProductRepository productRepository)
        {
            _favoritesRepository = favoritesRepository;
            _productRepository = productRepository;
        }

        public IActionResult Index()
        {
            var favorite = _favoritesRepository.TryGetByUserId(Constants.UserId);
            return View(favorite);
        }
        public IActionResult Add(int productId)
        {
            var product = _productRepository.TryGetById(productId);

            if (product == null)
            {
                return RedirectToAction("Index", "Home");
            }

            _favoritesRepository.Add(product, Constants.UserId);

            return RedirectToAction("Index");
        }

        public IActionResult Clear()
        {
            _favoritesRepository.Clear(Constants.UserId);
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int productId)
        {
            _favoritesRepository.Delete(productId, Constants.UserId);
            return RedirectToAction("Index");
        }
    }
}
