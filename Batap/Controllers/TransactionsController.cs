using Batap.Data;
using Batap.Models;
using Batap.Models.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Batap.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TransactionsController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<User> _userManager;

    public TransactionsController(ApplicationDbContext context, UserManager<User> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    [HttpPost("deposit")]
    public async Task<IActionResult> Deposit([FromBody] DepositDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Unauthorized();

        if (dto.Amount < 100000)
            return BadRequest("Số tiền nạp tối thiểu là 100,000đ");

        // Create pending transaction
        var transaction = new Transaction
        {
            UserId = user.Id,
            Type = "Deposit",
            Amount = dto.Amount,
            BalanceBefore = user.Balance,
            BalanceAfter = user.Balance, // Will be updated when approved
            Status = "Pending",
            PaymentMethod = dto.PaymentMethod,
            TransactionCode = dto.TransactionCode,
            Notes = dto.Notes
        };

        _context.Transactions.Add(transaction);
        await _context.SaveChangesAsync();

        return Ok(new
        {
            transaction.Id,
            transaction.Amount,
            transaction.Status,
            message = "Yêu cầu nạp tiền đã được gửi. Vui lòng chờ xử lý."
        });
    }

    [HttpGet]
    public async Task<IActionResult> GetTransactions(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? type = null)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Unauthorized();

        var query = _context.Transactions
            .Where(t => t.UserId == user.Id);

        if (!string.IsNullOrEmpty(type))
            query = query.Where(t => t.Type == type);

        query = query.OrderByDescending(t => t.CreatedAt);

        var total = await query.CountAsync();
        var transactions = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(t => new
            {
                t.Id,
                t.Type,
                t.Amount,
                t.BalanceBefore,
                t.BalanceAfter,
                t.Status,
                t.PaymentMethod,
                t.TransactionCode,
                t.Notes,
                t.CreatedAt,
                t.CompletedAt
            })
            .ToListAsync();

        return Ok(new
        {
            transactions,
            total,
            page,
            pageSize,
            totalPages = (int)Math.Ceiling(total / (double)pageSize)
        });
    }

    [HttpGet("balance")]
    public async Task<IActionResult> GetBalance()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Unauthorized();

        return Ok(new
        {
            balance = user.Balance,
            userLevel = user.UserLevel,
            totalDeposit = user.TotalDeposit
        });
    }
}

