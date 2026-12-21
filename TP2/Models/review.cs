using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace TP2.Models;

    
    public class Review
    {
        [BsonId, BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }
        public int MovieId { get; set; }          // reference to the SQL Server movie
        public int Rating { get; set; }
        public string Comment { get; set; } = string.Empty;
        public List<string> Tags { get; set; } = new();   // variable structure
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
