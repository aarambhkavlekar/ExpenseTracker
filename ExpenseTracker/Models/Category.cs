using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace ExpenseTracker.Models;

public class Category
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonElement("UserId")]
    public string UserId { get; set; } = null!;

    [BsonElement("name")]
    public string Name { get; set; } = null!;

    [BsonElement("icon")]
    public string Icon { get; set; } = "💰";

    [BsonElement("color")]
    public string Color { get; set; } = "#4ade80";

    [BsonElement("type")]
    public string Type { get; set; } = "expense"; // "income" or "expense"

    [BsonIgnore]
    public string? StringId => Id;
}

public class CategoryCreateDto
{
    public string Name { get; set; } = null!;
    public string Icon { get; set; } = "💰";
    public string Color { get; set; } = "#4ade80";
    public string Type { get; set; } = "expense";
}