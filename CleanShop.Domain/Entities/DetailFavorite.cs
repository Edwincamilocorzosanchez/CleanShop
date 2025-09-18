using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CleanShop.Domain.Entities
{
    public class DetailFavorite
    {
    public Guid FavoriteId { get; private set; }
    public Guid ProductId { get; private set; }

    protected DetailFavorite() { }

    public DetailFavorite(Guid favoriteId, Guid productId)
    {
        FavoriteId = favoriteId;
        ProductId = productId;
    }
    }
}