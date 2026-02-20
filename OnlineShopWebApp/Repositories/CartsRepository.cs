
using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Repositories
{
    public class CartsRepository : ICartsRepository
    {
        private readonly List<Cart> _carts = [];
        public Cart? TryGetByUserId(string userId)
        {
            return _carts.FirstOrDefault(cart => cart.UserId == userId);
        }

        public void Add(Product product, string userId)
        {
            var existingCart = TryGetByUserId(userId);
            if (existingCart == null)
            {
                existingCart = new Cart()
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    Items =
                    [
                        new CartItem()
                        {
                            Id = Guid.NewGuid(),
                            Product = product,
                            Quantity = 1
                        }
                    ]
                };
                _carts.Add(existingCart);
            }
            else
            {
                var existringCartItem = existingCart.Items.FirstOrDefault(item => item.Product.Id == product.Id);
                if (existringCartItem == null)
                {
                    var newCartItem = new CartItem()
                    {
                        Id = Guid.NewGuid(),
                        Product = product,
                        Quantity = 1
                    };
                    existingCart.Items.Add(newCartItem);
                }
                else
                {
                    existringCartItem.Quantity++;
                }
            }
        }

        public void Clear(string userId)
        {
            var existingCart = TryGetByUserId(userId);

            if (existingCart != null)
            {
                _carts.Remove(existingCart);
            }
        }

        public void Substract(int productId, string userId)
        {
            var existingCart = TryGetByUserId(userId);

            var existingCartItem = existingCart.Items.FirstOrDefault(item => item.Product.Id == productId);

            if (existingCartItem == null)
            {
                return;
            }

            existingCartItem.Quantity--;

            if (existingCartItem.Quantity == 0)
            {
                existingCart.Items.Remove(existingCartItem);
            }
        }
    }
}
