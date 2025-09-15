namespace CustomerImageApi.Models
{
    public class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; }

        // Navigation property for related images (max 10 enforced in controller)
        public ICollection<CustomerImage> Images { get; set; } = new List<CustomerImage>();
    }
}
