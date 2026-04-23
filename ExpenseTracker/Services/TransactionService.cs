using ExpenseTracker.Models;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace ExpenseTracker.Services;

public class TransactionService
{
    private readonly IMongoCollection<Transaction> _transactions;

    public TransactionService(MongoDbService mongoDbService, IOptions<MongoDbSettings> settings)
    {
        _transactions = mongoDbService.Database
            .GetCollection<Transaction>(settings.Value.TransactionsCollection);
    }

    // 🔹 Get all transactions (user-specific)
    public async Task<List<Transaction>> GetAllAsync(string userId) =>
        await _transactions
            .Find(t => t.UserId == userId)
            .SortByDescending(t => t.Date)
            .ToListAsync();

    // 🔹 Get by ID (used for validation)
    public async Task<Transaction?> GetByIdAsync(string id) =>
        await _transactions.Find(t => t.Id == id).FirstOrDefaultAsync();

    // 🔹 Get by type (user-specific)
    public async Task<List<Transaction>> GetByTypeAsync(string type, string userId) =>
        await _transactions
            .Find(t => t.Type == type && t.UserId == userId)
            .SortByDescending(t => t.Date)
            .ToListAsync();

    // 🔹 Get by date range (user-specific)
    public async Task<List<Transaction>> GetByDateRangeAsync(DateTime start, DateTime end, string userId) =>
        await _transactions
            .Find(t => t.Date >= start && t.Date <= end && t.UserId == userId)
            .SortByDescending(t => t.Date)
            .ToListAsync();

    // 🔹 Create
    public async Task<Transaction> CreateAsync(Transaction transaction)
    {
        await _transactions.InsertOneAsync(transaction);
        return transaction;
    }

    // 🔹 Update
    public async Task UpdateAsync(string id, Transaction transaction) =>
        await _transactions.ReplaceOneAsync(t => t.Id == id, transaction);

    // 🔹 Delete
    public async Task DeleteAsync(string id) =>
        await _transactions.DeleteOneAsync(t => t.Id == id);

    // 🔹 Dashboard summary (user-specific)
    public async Task<DashboardSummary> GetSummaryAsync(string userId)
    {
        var all = await GetAllAsync(userId);

        var totalIncome = all.Where(t => t.Type == "income").Sum(t => t.Amount);
        var totalExpense = all.Where(t => t.Type == "expense").Sum(t => t.Amount);

        var expenseByCategory = all
            .Where(t => t.Type == "expense")
            .GroupBy(t => t.Category)
            .Select(g => new CategorySummary
            {
                Category = g.Key,
                Amount = g.Sum(t => t.Amount),
                Count = g.Count()
            }).ToList();

        var last6Months = Enumerable.Range(0, 6)
            .Select(i => DateTime.UtcNow.AddMonths(-i))
            .OrderBy(d => d)
            .Select(month => new MonthlyData
            {
                Month = month.ToString("MMM"),
                Income = all.Where(t =>
                    t.Type == "income" &&
                    t.Date.Month == month.Month &&
                    t.Date.Year == month.Year).Sum(t => t.Amount),

                Expense = all.Where(t =>
                    t.Type == "expense" &&
                    t.Date.Month == month.Month &&
                    t.Date.Year == month.Year).Sum(t => t.Amount)
            }).ToList();

        return new DashboardSummary
        {
            TotalIncome = totalIncome,
            TotalExpense = totalExpense,
            Balance = totalIncome - totalExpense,
            ExpenseByCategory = expenseByCategory,
            MonthlyData = last6Months,
            RecentTransactions = all.Take(5).ToList()
        };
    }
}

// 🔹 Models remain same
public class DashboardSummary
{
    public decimal TotalIncome { get; set; }
    public decimal TotalExpense { get; set; }
    public decimal Balance { get; set; }
    public List<CategorySummary> ExpenseByCategory { get; set; } = new();
    public List<MonthlyData> MonthlyData { get; set; } = new();
    public List<Transaction> RecentTransactions { get; set; } = new();
}

public class CategorySummary
{
    public string Category { get; set; } = null!;
    public decimal Amount { get; set; }
    public int Count { get; set; }
}

public class MonthlyData
{
    public string Month { get; set; } = null!;
    public decimal Income { get; set; }
    public decimal Expense { get; set; }
}