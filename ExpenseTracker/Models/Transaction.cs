using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace ExpenseTracker.Models;

public class Transaction
{
    
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    
    [BsonElement("UserId")]
    public string UserId { get; set; } = null!;
    
    [BsonElement("title")]
    public string Title { get; set; } = null!;

    [BsonElement("amount")]
    public decimal Amount { get; set; }

    [BsonElement("type")]
    public string Type { get; set; } = null!; // "income" or "expense"

    [BsonElement("category")]
    public string Category { get; set; } = null!;

    [BsonElement("date")]
    public DateTime Date { get; set; } = DateTime.UtcNow;

    [BsonElement("note")]
    public string? Note { get; set; }

    // Expose Id as string for JSON serialization (MongoDB Driver v3 fix)
    [BsonIgnore]
    public string? StringId => Id;
}

public class TransactionCreateDto
{
    public string Title { get; set; } = null!;
    public decimal Amount { get; set; }
    public string Type { get; set; } = null!;
    public string Category { get; set; } = null!;
    public DateTime? Date { get; set; }
    public string? Note { get; set; }
}