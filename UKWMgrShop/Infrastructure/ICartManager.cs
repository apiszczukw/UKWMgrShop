using UKWMgrShop.DAL;

namespace UKWMgrShop.Infrastructure
{
    public interface ICartManager
    {
        public List<CartItem> GetItems(ISession session);

        public void AddToCart(ISession session, int filmId, FilmsContext db);


        public (int, decimal) RemoveFromCart(ISession session, int filmId);

        public int GetCartQuantity(ISession session);

        public decimal GetCartValue(ISession session);

    }
}
