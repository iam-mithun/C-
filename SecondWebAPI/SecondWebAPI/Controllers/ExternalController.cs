using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace SecondWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExternalController : ControllerBase
    {
        private readonly HttpClient _httpClient;

        public ExternalController(IHttpClientFactory factory)
        {
            _httpClient = factory.CreateClient();
        }

        [HttpGet("countries")]
        public async Task<IActionResult> GetCountries()
        {
            var response = await _httpClient.GetAsync(
                "https://restcountries.com/v3.1/all?fields=name,region"
            );

            var content = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                return StatusCode((int)response.StatusCode, content);
            }

            return Ok(JsonSerializer.Deserialize<object>(content));
        }
    }
}
