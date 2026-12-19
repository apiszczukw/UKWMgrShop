namespace UKWMgrShop.Models
{
    public class RemoveItemViewModel
    {
        public int itemId { get; set; }

        public int itemQuantity { get; set; }

        public decimal itemValue { get; set; }

        public decimal cartValue { get; set; }
    }
}
