using System.Linq;

namespace OnlineShopWebApp.Models
{
    public class Cart
    {
        public Guid Id { get; set; }
        public string UserId { get; set; }
        public List<CartItem> Items { get; set; } = new List<CartItem>();
        public decimal TotalCost => Items.Sum(x => x.TotalPrice);

        public int Quantity => Items.Sum(x => x.Quantity);
    }
}
