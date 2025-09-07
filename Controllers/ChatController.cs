using Microsoft.AspNetCore.Mvc;

namespace AI_OperRouter_DeepSeekDemo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class ChatController : ControllerBase
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        public ChatController(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _configuration = configuration;
            _httpClientFactory = httpClientFactory;
        }


        [HttpPost("chat")]
        public async Task<IActionResult> Chat([FromBody] ChatRequest request)
        {
            var client = _httpClientFactory.CreateClient("DeepSeekService");
            var payload = new
            {
                //  model = "gpt-4o",
                //model = "gpt-3.5-turbo",
                model = "deepseek/deepseek-chat-v3.1:free",
                messages = new[]
                {
                    new { role = "user", 
                        content = request.Prompt }
                },
                /*max_tokens = 1000,
                temperature = 0.7,
                top_p = 1.0,
                frequency_penalty = 0.0,
                presence_penalty = 0.0,
                stream = false*/
            };

            var response = await client.PostAsJsonAsync("v1/chat/completions", payload);
            if (response.IsSuccessStatusCode)
            {
                var aiResponse = await response.Content.ReadAsStringAsync();
                return Ok(aiResponse);
            }
            else
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                return StatusCode((int)response.StatusCode, errorContent);
            }

        }




        /*[HttpPost("chat")]
        public async Task<IActionResult> Chat([FromBody] ChatRequest request)
        {
            var client = _httpClientFactory.CreateClient("DeepSeekService");
            var payload = new
            {
                model = "gpt-4o",
                messages = new[]
                {
                    new { role = "user", content = request.Message }
                },
                max_tokens = 1000,
                temperature = 0.7,
                top_p = 1.0,
                frequency_penalty = 0.0,
                presence_penalty = 0.0,
                stream = false
            };
            var response = await client.PostAsJsonAsync("v1/chat/completions", payload);
            if (response.IsSuccessStatusCode)
            {
                var aiResponse = await response.Content.ReadFromJsonAsync<AIResponse>();
                return Ok(aiResponse);
            }
            else
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                return StatusCode((int)response.StatusCode, errorContent);
            }
        }*/
    }
}
