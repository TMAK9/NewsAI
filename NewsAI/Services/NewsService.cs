using Newtonsoft.Json.Linq;

namespace NewsAI.API.Services
{
    public class NewsService
    {
        private readonly HttpClient _client;
        private readonly IConfiguration _config;

        public NewsService(HttpClient client, IConfiguration config)
        {
            _client = client;
            _config = config;
        }

        public async Task<List<dynamic>> FetchTopHeadlinesAsync()
        {
            string apiKey = _config["NewsAPIKey"];
            string url = $"https://newsapi.org/v2/top-headlines?language=en&apiKey={apiKey}";
            var response = await _client.GetStringAsync(url);
            var json = JObject.Parse(response);
            return json["articles"]?.Select(a => new
            {
                title = a["title"]?.ToString(),
                description = a["description"]?.ToString(),
                url = a["url"]?.ToString(),
                publishedAt = a["publishedAt"]?.ToString()
            }).ToList<dynamic>();
        }
    }
}
