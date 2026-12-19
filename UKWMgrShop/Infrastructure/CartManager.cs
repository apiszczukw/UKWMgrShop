using UKWMgrShop.DAL;

namespace UKWMgrShop.Infrastructure
{
    public class CartManager : ICartManager
    {
        public void AddToCart(ISession session, int filmId, FilmsContext db)
        {
            var cart = GetItems(session);
            var thisFilm = cart.Find(f => f.Film.Id == filmId);

            if(thisFilm != null)
            {
                thisFilm.Quantity++;
                thisFilm.Value = thisFilm.Value*thisFilm.Quantity;
            }
            else
            {
                var newCartItem = db.Films.Where(f => f.Id == filmId).SingleOrDefault();

                if(newCartItem != null)
                {
                var cartItem = new CartItem
                {
                    Film = newCartItem,
                    Quantity = 1,
                    Value = newCartItem.Price
                };
                    cart.Add(cartItem);
                }
            }

            SessionHelper.SetCart(session, Consts.CartSessionKey, cart);
        }

        public int GetCartQuantity(ISession session)
        {
            var cart = GetItems(session);

            return cart.Sum(i => i.Quantity);
        }

        public decimal GetCartValue(ISession session)
        {
            var cart = GetItems(session);

            return cart.Sum(i => i.Value);
        }

        public List<CartItem> GetItems(ISession session)
        {
            var cart = SessionHelper.GetCart<List<CartItem>>(session, Consts.CartSessionKey);

            if (cart == null) cart = new List<CartItem>();

            return cart;
        }

        public (int, decimal) RemoveFromCart(ISession session, int filmId)
        {
            var cart = GetItems(session);

            var thisFilm = cart.Find(f => f.Film.Id == filmId);

            int quantity = 0;

            if (thisFilm == null) return (quantity, 0);
            
            if(thisFilm.Quantity > 1)
            {
                thisFilm.Quantity--;
                thisFilm.Value -= thisFilm.Film.Price;

                quantity = thisFilm.Quantity;
            }
            else
            {
                cart.Remove(thisFilm);
            }

            SessionHelper.SetCart(session, Consts.CartSessionKey, cart);

            return (quantity, thisFilm.Value);
        }
    }
}
