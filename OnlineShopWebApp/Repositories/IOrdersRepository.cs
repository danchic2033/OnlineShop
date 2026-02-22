using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Repositories
{
    public interface IOrdersRepository
    {
        void Add(Order order);
        List<Order> GetAll();
        Order? TryGetById(Guid id);
        void UpdateStatus(Guid orderId, OrderStatus status);
    }
}
