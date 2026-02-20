using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Repositories
{
    public class FavoritesRepository : IFavoritesRepository
    {
        private readonly List<Favorite> _favorites = [];
        public void Add(Product product, string userId)
        {
            var existingFavorite = TryGetByUserId(userId);

            if (existingFavorite == null)
            {
                existingFavorite = new Favorite()
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    Items = [product]
                };

                _favorites.Add(existingFavorite);
            }
            else
            {
                var existingFavoriteItem = existingFavorite.Items.FirstOrDefault(x => x.Id == product.Id);

                if (existingFavoriteItem == null)
                {
                    existingFavorite.Items.Add(product);
                }
            }
        }

        public void Clear(string userId)
        {
            var favorite = TryGetByUserId(userId);

            if (favorite != null)
            {
                _favorites.Remove(favorite);
            }
        }

        public void Delete(int productId, string userId)
        {
            var favorite = TryGetByUserId(userId);

            if (favorite != null)
            {
                favorite.Items.RemoveAll(x => x.Id == productId);
            }
        }

        public Favorite? TryGetByUserId(string userId)
        {
            return _favorites.FirstOrDefault(x => x.UserId == userId);
        }
    }
}
