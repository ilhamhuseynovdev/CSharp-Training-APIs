namespace High_Performance_Redis_API.DTOs
{
    public class UpdateProductDto
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public IFormFile? ImageUrl { get; set; }
    }
}
