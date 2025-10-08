using MongoDB.Driver;
using NewsAI.API.Models;

namespace NewsAI.API.Repositories
{
    public class ArticleRepository
    {
        private readonly IMongoCollection<Article> _articles;

        public ArticleRepository(IConfiguration config)
        {
            var client = new MongoClient(config.GetConnectionString("MongoDB"));
            var database = client.GetDatabase("NewsAIDB");
            _articles = database.GetCollection<Article>("Articles");
        }

        public async Task SaveArticleAsync(Article article)
        {
            await _articles.InsertOneAsync(article);
        }

        public async Task<List<Article>> GetArticlesAsync(string category = null)
        {
            var filter = string.IsNullOrEmpty(category)
                ? Builders<Article>.Filter.Empty
                : Builders<Article>.Filter.Eq(a => a.Category, category);
            return await _articles.Find(filter).ToListAsync();
        }
    }
}
