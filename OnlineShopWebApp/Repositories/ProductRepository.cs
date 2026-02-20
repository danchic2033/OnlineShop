using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly List<Product> _products;

        public ProductRepository()
        {
            _products =
            [
            new Product {Id = 1, Name = "Товар 1", Cost = 1000, Description = "Описание 1" },
            new Product {Id = 2, Name = "Товар 2", Cost = 2000, Description = "Описание 2" },
            new Product {Id = 3, Name = "Товар 3", Cost = 3000, Description = "Описание 3" },
            new Product {Id = 4, Name = "Товар 4", Cost = 4000, Description = "Описание 4" }
            ];
        }

        public List<Product> GetAll()
        {
            return _products;
        }

        public Product? TryGetById(int id)
        {
            return _products.FirstOrDefault(product => product.Id == id);
        }
    }
}
