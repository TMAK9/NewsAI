//using MongoDB.Bson;
//using MongoDB.Bson.Serialization.Attributes;

namespace NewsAI.API.Models
{
    public class Article
    {
        //[BsonId]
        public long? Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Url { get; set; }
        public string Category { get; set; }
        public string Summary { get; set; }
        public DateTime PublishedAt { get; set; }
        public List<string> Keywords { get; set; }
    }
}
