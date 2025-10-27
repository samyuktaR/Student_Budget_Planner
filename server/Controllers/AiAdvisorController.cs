using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AiAdvisorController : ControllerBase
    {
        private readonly HttpClient _httpClient;

        public AiAdvisorController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
        }

        [HttpPost("analyze")]
        public async Task<IActionResult> Analyze([FromBody] object spendingData)
        {
            // URL of your FastAPI endpoint
            var aiUrl = "http://127.0.0.1:8000/analyze";

            // Convert C# object → JSON
            var json = JsonConvert.SerializeObject(new { spending_summary = spendingData });
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            // POST to FastAPI
            var response = await _httpClient.PostAsync(aiUrl, content);
            var result = await response.Content.ReadAsStringAsync();

            return Content(result, "application/json");
        }
    }
}
