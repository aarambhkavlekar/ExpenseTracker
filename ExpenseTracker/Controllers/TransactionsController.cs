using System.Security.Claims;
using ExpenseTracker.Models;
using ExpenseTracker.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class TransactionsController : ControllerBase
{
    private readonly TransactionService _transactionService;

    public TransactionsController(TransactionService transactionService)
    {
        _transactionService = transactionService;
    }

    // 🔹 Get all transactions (filtered by user)
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? type,
        [FromQuery] DateTime? startDate,
        [FromQuery] DateTime? endDate)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        if (!string.IsNullOrEmpty(type))
            return Ok(await _transactionService.GetByTypeAsync(type, userId));

        if (startDate.HasValue && endDate.HasValue)
            return Ok(await _transactionService.GetByDateRangeAsync(startDate.Value, endDate.Value, userId));

        return Ok(await _transactionService.GetAllAsync(userId));
    }

    // 🔹 Get transaction by ID (only if it belongs to user)
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var transaction = await _transactionService.GetByIdAsync(id);

        if (transaction == null || transaction.UserId != userId)
            return NotFound();

        return Ok(transaction);
    }

    // 🔹 Get dashboard summary (user-specific)
    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var summary = await _transactionService.GetSummaryAsync(userId);
        return Ok(summary);
    }

    // 🔹 Create new transaction
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] TransactionCreateDto dto)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var transaction = new Transaction
        {
            Title = dto.Title,
            Amount = dto.Amount,
            Type = dto.Type,
            Category = dto.Category,
            Date = dto.Date ?? DateTime.UtcNow,
            Note = dto.Note,
            UserId = userId // 🔥 attach user
        };

        var created = await _transactionService.CreateAsync(transaction);

        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    // 🔹 Update transaction (only if owned by user)
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, [FromBody] Transaction transaction)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var existing = await _transactionService.GetByIdAsync(id);

        if (existing == null || existing.UserId != userId)
            return NotFound();

        transaction.Id = id;
        transaction.UserId = userId; // 🔥 enforce correct user

        await _transactionService.UpdateAsync(id, transaction);

        return NoContent();
    }

    // 🔹 Delete transaction (only if owned by user)
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var existing = await _transactionService.GetByIdAsync(id);

        if (existing == null || existing.UserId != userId)
            return NotFound();

        await _transactionService.DeleteAsync(id);

        return NoContent();
    }
}