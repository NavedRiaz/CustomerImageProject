namespace CustomerImageApi.Models
{
    // DTO for uploading multiple images in a single request.
    // Each image should be a valid Base64 string.
    public class ImageUploadDto
    {
        public List<string> Base64Images { get; set; } = new();
    }
}
