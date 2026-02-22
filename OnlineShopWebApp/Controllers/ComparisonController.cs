using Microsoft.AspNetCore.Mvc;
using OnlineShopWebApp.Repositories;

namespace OnlineShopWebApp.Controllers
{
    public class ComparisonController : Controller
    {
        private readonly IProductRepository _productRepository;
        private readonly IComparisonRepository _comparisonRepository;
        public ComparisonController(IComparisonRepository comparisonRepository, IProductRepository productRepository) 
        {
            _comparisonRepository = comparisonRepository;
            _productRepository = productRepository;
        }
        public IActionResult Index()
        {
            var comparison = _comparisonRepository.TryGetByUserId(Constants.UserId);

            return View(comparison);
        }

        public IActionResult Add(int productId)
        {
            var product = _productRepository.TryGetById(productId);
            if (product == null)
            {
                return RedirectToAction("Index", "Home");
            }

            _comparisonRepository.Add(product, Constants.UserId);

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int productId)
        {
            _comparisonRepository.Delete(productId, Constants.UserId);

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Clear()
        {
            _comparisonRepository.Clear(Constants.UserId);

            return RedirectToAction(nameof(Index));
        }
    }
}
