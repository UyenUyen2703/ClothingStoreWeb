namespace ClothingStoreProject.Models
{
    public class Product
    {
        public Product()
        {
            Date = DateTime.Now; 
        }
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Images { get; set; }
        public double? Price { get; set; }
        public double? Discount { get; set; }
        public DateTime? Date { get; set; }
        public int? CategoryId { get; set; }
        public Category? Category { get; set; }
        public ICollection<OrderProduct>? OrderProducts { get; set; }
        public double? Rating { get; set; }

    }
}
