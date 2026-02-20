using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Repositories
{
    public interface ICartsRepository
    {
        void Add(Product product, string userId);
        void Clear(string userId);
        void Substract(int productId, string userId);
        Cart? TryGetByUserId(string userId);
    }
}