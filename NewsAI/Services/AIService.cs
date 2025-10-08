using OpenAI.API;
using OpenAI.API.Completions;

namespace NewsAI.API.Services
{
    public class AIService
    {
        private readonly OpenAIAPI _openAI;

        public AIService(IConfiguration config)
        {
            _openAI = new OpenAIAPI(config["OpenAIKey"]);
        }

        public async Task<string> SummarizeTextAsync(string content)
        {
            var result = await _openAI.Completions.CreateCompletionAsync(new CompletionRequest(
                $"Summarize this news article in 3 concise sentences:\n{content}",
                temperature: 0.5, max_tokens: 150
            ));
            return result.Completions.FirstOrDefault()?.Text.Trim() ?? string.Empty;
        }
    }
}
