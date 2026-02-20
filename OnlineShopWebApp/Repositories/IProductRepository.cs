using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Repositories
{
    public interface IProductRepository
    {
        List<Product> GetAll();
        Product? TryGetById(int id);
    }
}