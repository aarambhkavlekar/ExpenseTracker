using ExpenseTracker.Models;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace ExpenseTracker.Services;

public class CategoryService
{
    private readonly IMongoCollection<Category> _categories;

    public CategoryService(MongoDbService mongoDbService, IOptions<MongoDbSettings> settings)
    {
        _categories = mongoDbService.Database
            .GetCollection<Category>(settings.Value.CategoriesCollection);
    }

    public async Task<List<Category>> GetAllAsync() =>
        await _categories.Find(_ => true).ToListAsync();

    public async Task<Category?> GetByIdAsync(string id) =>
        await _categories.Find(c => c.Id == id).FirstOrDefaultAsync();

    public async Task<Category> CreateAsync(Category category)
    {
        await _categories.InsertOneAsync(category);
        return category;
    }

    public async Task UpdateAsync(string id, Category category) =>
        await _categories.ReplaceOneAsync(c => c.Id == id, category);

    public async Task DeleteAsync(string id) =>
        await _categories.DeleteOneAsync(c => c.Id == id);

    public async Task SeedDefaultCategoriesAsync()
    {
        var count = await _categories.CountDocumentsAsync(_ => true);
        if (count > 0) return;

        var defaults = new List<Category>
        {
            new() { Name = "Health Care", Icon = "🏥", Color = "#4ade80", Type = "expense" },
            new() { Name = "Education", Icon = "📚", Color = "#60a5fa", Type = "expense" },
            new() { Name = "Dining", Icon = "🍽️", Color = "#f97316", Type = "expense" },
            new() { Name = "Travel", Icon = "✈️", Color = "#a78bfa", Type = "expense" },
            new() { Name = "Garments", Icon = "👕", Color = "#fb7185", Type = "expense" },
            new() { Name = "Grocery", Icon = "🛒", Color = "#fbbf24", Type = "expense" },
            new() { Name = "Salary", Icon = "💼", Color = "#4ade80", Type = "income" },
            new() { Name = "Freelance", Icon = "💻", Color = "#60a5fa", Type = "income" },
            new() { Name = "Investment", Icon = "📈", Color = "#f97316", Type = "income" },
        };

        await _categories.InsertManyAsync(defaults);
    }
}