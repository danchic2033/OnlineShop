using Microsoft.AspNetCore.Mvc;
using OnlineShopWebApp.Repositories;

namespace OnlineShopWebApp.Controllers
{
    public class ProductController : Controller
    {
        public string Index(int id = 1)
        {
            var products = ProductRepository.GetAll();

            var result = String.Empty;

            foreach (var product in products)
            {
                if (product.Id == id)
                {
                    result += product;
                    break;
                }
            }

            return result;
        }
    }
}
