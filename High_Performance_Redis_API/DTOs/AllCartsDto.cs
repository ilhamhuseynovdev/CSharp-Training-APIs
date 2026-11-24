namespace High_Performance_Redis_API.DTOs
{
    public class AllCartsDto
    {
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice { get; set; }
    }
}
