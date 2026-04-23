namespace ExpenseTracker.Services;

public class MongoDbSettings
{
    public string ConnectionString { get; set; } = null!;
    public string DatabaseName { get; set; } = null!;
    public string TransactionsCollection { get; set; } = null!;
    public string CategoriesCollection { get; set; } = null!;
}