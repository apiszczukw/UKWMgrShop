using UKWMgrShop.DAL;

namespace UKWMgrShop.Infrastructure
{
    public class CartManager : ICartManager
    {
        public void AddToCart(ISession session, int filmId, FilmsContext db)
        {
            throw new NotImplementedException();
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

        public int RemoveFromCart(ISession session, int filmId)
        {
            throw new NotImplementedException();
        }
    }
}
