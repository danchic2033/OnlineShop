using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Repositories
{
    public class OrdersRepository : IOrdersRepository
    {
        private readonly List<Order> _orders = [];
        public void Add(Order order)
        {
            order.Id = Guid.NewGuid();
            order.CreationDateTime = DateTime.Now;
            order.DeliveryUser.Id = Guid.NewGuid();
            _orders.Add(order);
        }
    }
}
