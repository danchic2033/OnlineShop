using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Repositories
{
    public interface IProductRepository
    {
        void Delete(int id);
        void Add(Product product);
        List<Product> GetAll();
        Product? TryGetById(int id);
        void Update(Product product);
        List<Product> Search(string? query);
    }
}