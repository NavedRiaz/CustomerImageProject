namespace CustomerImageApi.Models
{
    public class CustomerImage
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }

        // Image stored as Base64 string (simple for demo; not scalable for large apps)
        public string Base64Image { get; set; }

        public Customer Customer { get; set; }
    }
}
