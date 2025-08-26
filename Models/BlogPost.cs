using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Blog_App.Models
{
    public class BlogPost
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public string Title { get; set; }
        public string Content { get; set; }
        public string ImageUrl { get; set; }
        public string Author { get; set; }
        public DateTime DatePosted { get; set; } = DateTime.UtcNow;

        [BsonElement("likes")]
        public List<string> LikedBy { get; set; } = new();
        public List<DislikeInfo> DislikedBy { get; set; } = new();

        [BsonElement("comments")]
        public List<Comment> Comments { get; set; } = new();
    }

    public class Comment
    {
        public string Author { get; set; }
        public string Content { get; set; }
        public DateTime DatePosted { get; set; } = DateTime.UtcNow;
    }
    public class DislikeInfo
{
    public string UserEmail { get; set; }
    public string Reason { get; set; }
}
}
