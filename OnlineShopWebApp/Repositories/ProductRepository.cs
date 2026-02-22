using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private int _id = 0;
        private readonly List<Product> _products;

        public ProductRepository()
        {
            _products =
            [
            new Product {Id = ++_id, Name = "Товар 1", Cost = 1000, Description = "Описание 1" },
            new Product {Id = ++_id, Name = "Товар 2", Cost = 2000, Description = "Описание 2" },
            new Product {Id = ++_id, Name = "Товар 3", Cost = 3000, Description = "Описание 3" },
            new Product {Id = ++_id, Name = "Товар 4", Cost = 4000, Description = "Описание 4" }
            ];
        }

        public void Add(Product product)
        {
            product.Id = ++_id;
            _products.Add(product);
        }

        public void Delete(int id)
        {
            var product = TryGetById(id);
            if (product != null)
            {
                _products.Remove(product);
            }
        }

        public List<Product> GetAll()
        {
            return _products;
        }

        public Product? TryGetById(int id)
        {
            return _products.FirstOrDefault(product => product.Id == id);
        }

        public void Update(Product product)
        {
            var existingProduct = TryGetById(product.Id);
            if (existingProduct != null)
            {
                existingProduct.Name = product.Name;
                existingProduct.Cost = product.Cost;
                existingProduct.Description = product.Description;
            }
        }

        public List<Product> Search(string? query)
        {
            if (query == null)
            {
                return [];
            }
            return _products.Where(p => p.Name.Contains(query, StringComparison.OrdinalIgnoreCase))?.ToList() ?? [];
        }
    }
}
