using Microsoft.AspNetCore.Mvc;

namespace ClothingStoreProject.Models
{
    public class CartItem
    {
        public int ProductId { get; set; }
        public string? Name { get; set; }
        public double?  UnitPrice { get; set; }
        public double? Discount { get; set; }
        public int Quantity { get; set; }
        public string? Image { get; set; }

        public double? Total
        {
            get
            {
                var finalPrice = UnitPrice * (1 - Discount / 100);
                return finalPrice * Quantity;
            }
        }
    }

}
