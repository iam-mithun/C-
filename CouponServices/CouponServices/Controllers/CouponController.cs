using CouponServices.Data;
using CouponServices.Models;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography.Pkcs;

namespace CouponServices.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class CouponController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CouponController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetCoupons()
        {
            return Ok(_context.Coupons.ToList());
        }

        [HttpPost]
        public async Task<IActionResult> AddCoupon(Coupon coupon)
        {
            _context.Coupons.Add(coupon);
            await _context.SaveChangesAsync();
            return Ok(coupon);
        }

        [HttpGet("validate/{code}")]
        public IActionResult ValidateCoupon(string code)
        {
            var coupon = _context.Coupons
                                    .FirstOrDefault(c =>
                                        c.CouponCode == code);

            if(coupon == null)
            {
                return NotFound("Invalid Coupon");
            }

            return Ok(coupon);
        }

        [HttpGet("{code}")]
        public IActionResult GetCouponByCode(string code)
        {
            var coupon = _context.Coupons
                                    .FirstOrDefault(
                                        c => c.CouponCode == code);

            if(coupon == null)
            {
                return NotFound();
            }

            return Ok(coupon);
        }


    }
}
