using UKWMgrShop.Models;

namespace UKWMgrShop.Infrastructure
{
    public class CartItem
    {
        public Film Film { get; set; }

        public int Quantity { get; set; }

        public decimal Value { get; set; } // Quantity * Film.Price

    }
}
