using Microsoft.AspNetCore.Mvc;
using ProductService.Data;
using ProductService.Models;
using ProductService.Services;

namespace ProductService.Controllers
{


    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        private readonly CouponClient _couponClient;


        public ProductController(ApplicationDbContext context, CouponClient couponClient)
        {
            _context = context;
            _couponClient = couponClient;
        }

        [HttpGet]
        public IActionResult GetProduct()
        {
            return Ok(_context.Products.ToList());
        }

        [HttpPost]
        public async Task<IActionResult> AddProduct(Product product)
        {
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return Ok(product);

        }

        [HttpGet("{id}/{couponCode}")]
        public async Task<IActionResult> GetProductWithDiscount(int id, string couponCode)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
                return NotFound();

            var coupon = await _couponClient.GetCoupon(couponCode);

            var discount = coupon?.Discount ?? 0;

            var result = new
            {
                product.Id,
                product.ProductName,
                product.Price,
                Discount = discount,
                FinalPrice = product.Price - discount
            };

            return Ok(result);
        }
    }
}
