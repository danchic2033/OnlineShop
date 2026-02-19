using System.Linq;

namespace OnlineShopWebApp.Models
{
    public class Basket
    {
        public Guid Id { get; set; }
        public string UserId { get; set; }
        public List<BasketItem> BasketItems { get; set; } = new List<BasketItem>();
        public decimal TotalCost => BasketItems.Sum(x => x.TotalPrice);
    }
}
