using ProductService.Models;

namespace ProductService.Services
{
    public class CouponClient
    {
        private readonly HttpClient _httpClient;

        public CouponClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<CouponDto?> GetCoupon(string couponCode)
        {
            var response =
                await _httpClient.GetAsync(
                    $"api/coupon/{couponCode}");

            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            return await response.Content
                                    .ReadFromJsonAsync<CouponDto>();
        }
    }
}
