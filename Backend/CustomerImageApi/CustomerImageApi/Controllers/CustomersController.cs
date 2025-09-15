using CustomerImageApi.Data;
using CustomerImageApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CustomerImageApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : Controller
    {
        private readonly AppDbContext _context;

        public CustomersController(AppDbContext context)
        {
            _context = context;
        }

        // POST: api/customers/{customerId}/images
        [HttpPost("{customerId}/images")]
        public async Task<IActionResult> UploadImages(int customerId, [FromBody] ImageUploadDto dto)
        {
            // Load customer with images
            var customer = await _context.Customers.Include(c => c.Images)
                                                   .FirstOrDefaultAsync(c => c.Id == customerId);

            if (customer == null)
                return NotFound("Customer not found");

            // Enforce max 10 image limit
            int existingCount = customer.Images.Count;
            int newCount = dto.Base64Images.Count;

            if (existingCount + newCount > 10)
            {
                return BadRequest($"Upload rejected. Customer already has {existingCount} images, " +
                                  $"and can only add {10 - existingCount} more.");
            }

            // Save each new image as Base64 string
            foreach (var img in dto.Base64Images)
            {
                customer.Images.Add(new CustomerImage { Base64Image = img });
            }

            await _context.SaveChangesAsync();
            return Ok("Images uploaded successfully");
        }

        // Get images
        [HttpGet("{customerId}/images")]
        public async Task<IActionResult> GetImages(int customerId)
        {
            var customer = await _context.Customers.Include(c => c.Images)
                                                   .FirstOrDefaultAsync(c => c.Id == customerId);

            if (customer == null)
                return NotFound("Customer not found");

            return Ok(customer.Images.Select(i => new { i.Id, i.Base64Image }));
        }

        // Delete image
        [HttpDelete("{customerId}/images/{imageId}")]
        public async Task<IActionResult> DeleteImage(int customerId, int imageId)
        {
            var image = await _context.CustomerImages
                                      .FirstOrDefaultAsync(i => i.Id == imageId && i.CustomerId == customerId);

            if (image == null)
                return NotFound("Image not found");

            _context.CustomerImages.Remove(image);
            await _context.SaveChangesAsync();

            return Ok("Image deleted successfully");
        }

        // Create new customer (for testing)
        [HttpPost]
        public async Task<IActionResult> CreateCustomer([FromBody] Customer customer)
        {
            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();
            return Ok(customer);
        }

        // List customers
        [HttpGet]
        public async Task<IActionResult> GetCustomers()
        {
            return Ok(await _context.Customers.ToListAsync());
        }
    }
}
