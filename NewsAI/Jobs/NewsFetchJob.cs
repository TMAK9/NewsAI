using NewsAI.API.Services;
using NewsAI.API.Repositories;
using NewsAI.API.Models;

namespace NewsAI.API.Jobs
{
    public class NewsFetchJob
    {
        private readonly NewsService _newsService;
        private readonly AIService _aiService;
        private readonly ArticleRepository _repository;

        public NewsFetchJob(NewsService newsService, AIService aiService, ArticleRepository repository)
        {
            _newsService = newsService;
            _aiService = aiService;
            _repository = repository;
        }

        public async Task FetchAndSummarize()
        {
            var news = await _newsService.FetchTopHeadlinesAsync();

            foreach (var article in news)
            {
                var summary = await _aiService.SummarizeTextAsync(article.description ?? article.title);
                await _repository.SaveArticleAsync(new Article
                {
                    Title = article.title,
                    Description = article.description,
                    Url = article.url,
                    Summary = summary,
                    Category = "General",
                    PublishedAt = DateTime.Parse(article.publishedAt)
                });
            }
        }
    }
}
