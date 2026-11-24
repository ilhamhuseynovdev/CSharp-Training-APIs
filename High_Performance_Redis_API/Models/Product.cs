using High_Performance_Redis_API.Models;

namespace High_Performance_Redis_API.Models
{
    public class Product : BaseEntity
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }

        public string? ImageUrl { get; set; }
    }
}
