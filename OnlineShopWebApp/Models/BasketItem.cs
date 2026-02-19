namespace OnlineShopWebApp.Models
{
    public class BasketItem
    {
        public Guid Id { get; set; }
        public Product Product { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice => Product.Cost * Quantity;
    }
}
