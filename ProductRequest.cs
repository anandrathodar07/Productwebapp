namespace Productwebapp
{
    public class ProductRequest
    {
        public string ProductName { get; set; }
        public string Description { get; set; }
        public decimal Cost { get; set; }
        public List<int> CategoryIds { get; set; }
    }
}
