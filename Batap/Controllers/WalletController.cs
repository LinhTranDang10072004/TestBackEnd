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
public class WalletController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<User> _userManager;

    private const string MB_BANK_ACCOUNT = "39397939686879";
    private const string MB_BANK_NAME = "MB";
    private const string MB_BIN = "970422";

    public WalletController(ApplicationDbContext context, UserManager<User> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    /// <summary>
    /// Lấy thông tin wallet của user hiện tại
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetWallet()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Unauthorized();

        try
        {
            // Generate payment account number nếu chưa có
            if (string.IsNullOrEmpty(user.PaymentAccountNumber))
            {
                var userIdHash = Math.Abs(user.Id.GetHashCode());
                var hashString = userIdHash.ToString().PadLeft(10, '0');
                if (hashString.Length > 10) hashString = hashString.Substring(0, 10);
                user.PaymentAccountNumber = $"39397939{hashString}";
                user.PaymentAccountName = user.FullName ?? user.Email ?? "USER";
                await _userManager.UpdateAsync(user);
            }

            var recentTransactions = await _context.Transactions
                .Where(t => t.UserId == user.Id && t.Type == "Deposit")
                .OrderByDescending(t => t.CreatedAt)
                .Take(10)
                .Select(t => new
                {
                    id = t.Id,
                    amount = t.Amount,
                    status = t.Status,
                    referenceCode = t.ReferenceCode,
                    paymentMethod = t.PaymentMethod,
                    createdAt = t.CreatedAt,
                    completedAt = t.CompletedAt
                })
                .ToListAsync();

            return Ok(new
            {
                balance = user.Balance,
                totalDeposit = user.TotalDeposit,
                userLevel = user.UserLevel,
                paymentAccount = new
                {
                    accountNumber = user.PaymentAccountNumber,
                    accountName = user.PaymentAccountName
                },
                bankAccount = new
                {
                    name = MB_BANK_NAME,
                    number = MB_BANK_ACCOUNT,
                    bin = MB_BIN,
                    bank = "MB"
                },
                recentTransactions = recentTransactions
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error getting wallet info", error = ex.Message, stackTrace = ex.StackTrace });
        }
    }

    /// <summary>
    /// Tạo transaction nạp tiền - Mỗi user có mã chuyển khoản riêng
    /// </summary>
    [HttpPost("topup")]
    public async Task<IActionResult> InitiateTopup([FromBody] TopupDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Unauthorized();

        try
        {
            // Generate payment account number nếu chưa có
            if (string.IsNullOrEmpty(user.PaymentAccountNumber))
            {
                var userIdHash = Math.Abs(user.Id.GetHashCode());
                var hashString = userIdHash.ToString().PadLeft(10, '0');
                if (hashString.Length > 10) hashString = hashString.Substring(0, 10);
                user.PaymentAccountNumber = $"39397939{hashString}";
                user.PaymentAccountName = user.FullName ?? user.Email ?? "USER";
                await _userManager.UpdateAsync(user);
            }

            // Generate reference code duy nhất cho user này
            var timestamp = DateTime.UtcNow.ToString("yyyyMMddHHmmss");
            var random = new Random().Next(1000, 9999);
            var userIdPrefix = user.Id.Length >= 8 ? user.Id.Substring(0, 8) : user.Id.PadRight(8, '0').Substring(0, 8);
            var referenceCode = $"TOPUP-{userIdPrefix}-{timestamp}-{random}";

            // Kiểm tra reference code đã tồn tại chưa (rất hiếm nhưng vẫn check)
            var existingTransaction = await _context.Transactions
                .FirstOrDefaultAsync(t => t.ReferenceCode == referenceCode);
            
            if (existingTransaction != null)
            {
                // Regenerate nếu trùng
                random = new Random().Next(10000, 99999);
                referenceCode = $"TOPUP-{userIdPrefix}-{timestamp}-{random}";
            }

            // Tạo transaction với status = Pending
            var transaction = new Transaction
            {
                UserId = user.Id,
                Type = "Deposit",
                Amount = dto.Amount,
                BalanceBefore = user.Balance,
                BalanceAfter = user.Balance, // Chưa cộng, chờ admin xác nhận
                Status = "Pending",
                PaymentMethod = dto.PaymentMethod ?? "bank_transfer",
                Bank = dto.Bank ?? "mb",
                ReferenceCode = referenceCode, // Mã chuyển khoản riêng của user này
                Notes = dto.Note,
                CreatedAt = DateTime.UtcNow
            };

            _context.Transactions.Add(transaction);
            await _context.SaveChangesAsync();

            // Tạo nội dung chuyển khoản
            var transferContent = referenceCode;

            return Ok(new
            {
                message = "Transaction created successfully. Please transfer money with the reference code.",
                transaction = new
                {
                    id = transaction.Id,
                    amount = transaction.Amount,
                    status = transaction.Status,
                    referenceCode = transaction.ReferenceCode,
                    createdAt = transaction.CreatedAt
                },
                instructions = new
                {
                    bank = MB_BANK_NAME,
                    accountName = MB_BANK_NAME,
                    accountNumber = MB_BANK_ACCOUNT,
                    bin = MB_BIN,
                    amount = dto.Amount,
                    referenceCode = referenceCode,
                    transferContent = transferContent,
                    note = $"⚠️ QUAN TRỌNG: Mỗi user có mã chuyển khoản riêng. Vui lòng chuyển khoản với nội dung: {referenceCode} để hệ thống tự động nhận diện bạn."
                },
                userAccount = new
                {
                    accountNumber = user.PaymentAccountNumber,
                    accountName = user.PaymentAccountName,
                    note = "Số tài khoản riêng của bạn để nhận diện"
                }
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error creating top-up transaction", error = ex.Message, stackTrace = ex.StackTrace });
        }
    }

    /// <summary>
    /// Lấy lịch sử transactions của user
    /// </summary>
    [HttpGet("transactions")]
    public async Task<IActionResult> GetTransactions(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? type = null,
        [FromQuery] string? status = null)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Unauthorized();

        var query = _context.Transactions
            .Where(t => t.UserId == user.Id)
            .AsQueryable();

        if (!string.IsNullOrEmpty(type))
            query = query.Where(t => t.Type == type);

        if (!string.IsNullOrEmpty(status))
            query = query.Where(t => t.Status == status);

        var total = await query.CountAsync();

        var transactions = await query
            .OrderByDescending(t => t.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(t => new
            {
                id = t.Id,
                type = t.Type,
                amount = t.Amount,
                balanceBefore = t.BalanceBefore,
                balanceAfter = t.BalanceAfter,
                status = t.Status,
                paymentMethod = t.PaymentMethod,
                referenceCode = t.ReferenceCode,
                bank = t.Bank,
                notes = t.Notes,
                confirmedBy = t.ConfirmedBy,
                confirmedAt = t.ConfirmedAt,
                createdAt = t.CreatedAt,
                completedAt = t.CompletedAt
            })
            .ToListAsync();

        return Ok(new
        {
            total,
            page,
            pageSize,
            totalPages = (int)Math.Ceiling(total / (double)pageSize),
            data = transactions
        });
    }

    /// <summary>
    /// Admin: Xác nhận transaction (cộng tiền vào wallet)
    /// </summary>
    [HttpPut("transactions/{id}/confirm")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> ConfirmTransaction(int id, [FromBody] ConfirmTransactionDto dto)
    {
        var admin = await _userManager.GetUserAsync(User);
        if (admin == null)
            return Unauthorized();

        var transaction = await _context.Transactions
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (transaction == null)
            return NotFound(new { message = "Transaction not found" });

        if (transaction.Status != "Pending")
            return BadRequest(new { message = $"Transaction is already {transaction.Status}" });

        try
        {
            if (dto.Status == "success")
            {
                // Cộng tiền vào wallet
                transaction.User.Balance += transaction.Amount;
                transaction.User.TotalDeposit += transaction.Amount;
                transaction.BalanceAfter = transaction.User.Balance;
                transaction.Status = "Completed";
                transaction.CompletedAt = DateTime.UtcNow;
            }
            else if (dto.Status == "failed")
            {
                transaction.Status = "Failed";
                transaction.CompletedAt = DateTime.UtcNow;
            }
            else
            {
                return BadRequest(new { message = "Status must be 'success' or 'failed'" });
            }

            transaction.ConfirmedBy = admin.Id;
            transaction.ConfirmedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = $"Transaction {dto.Status}",
                transaction = new
                {
                    id = transaction.Id,
                    amount = transaction.Amount,
                    status = transaction.Status,
                    referenceCode = transaction.ReferenceCode,
                    userBalance = transaction.User.Balance,
                    confirmedBy = admin.Email,
                    confirmedAt = transaction.ConfirmedAt
                }
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = "Error confirming transaction", error = ex.Message });
        }
    }
}

public class ConfirmTransactionDto
{
    public string Status { get; set; } = string.Empty; // "success" or "failed"
}

