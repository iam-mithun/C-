namespace CouponServices.Models
{
    public class Coupon
    {
        public int Id { get; set; }

        public string CouponCode { get; set; }

        public int Discount { get; set; }
    }
}