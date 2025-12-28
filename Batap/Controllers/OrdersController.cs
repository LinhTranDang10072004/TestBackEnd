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
public class OrdersController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<User> _userManager;

    public OrdersController(ApplicationDbContext context, UserManager<User> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    [HttpPost]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Unauthorized();

        var service = await _context.Services
            .Include(s => s.Prices)
            .FirstOrDefaultAsync(s => s.Id == dto.ServiceId && s.IsActive);

        if (service == null)
            return NotFound("Dịch vụ không tồn tại");

        if (dto.Quantity < service.MinQuantity || 
            (service.MaxQuantity.HasValue && dto.Quantity > service.MaxQuantity))
            return BadRequest($"Số lượng phải từ {service.MinQuantity} đến {service.MaxQuantity ?? int.MaxValue}");

        // Get price based on user level
        var price = service.Prices.FirstOrDefault(p => p.UserLevel == user.UserLevel);
        var unitPrice = price?.PricePerUnit ?? service.BasePrice;
        var totalPrice = unitPrice * dto.Quantity;

        if (user.Balance < totalPrice)
            return BadRequest("Số dư không đủ");

        // Create order
        var order = new Order
        {
            UserId = user.Id,
            ServiceId = service.Id,
            TargetUrl = dto.TargetUrl,
            Quantity = dto.Quantity,
            UnitPrice = unitPrice,
            TotalPrice = totalPrice,
            Status = "Pending",
            Notes = dto.Notes
        };

        _context.Orders.Add(order);

        // Deduct balance
        user.Balance -= totalPrice;

        // Create transaction
        var transaction = new Transaction
        {
            UserId = user.Id,
            Type = "Order",
            Amount = -totalPrice,
            BalanceBefore = user.Balance + totalPrice,
            BalanceAfter = user.Balance,
            Status = "Completed",
            Notes = $"Đơn hàng #{order.Id} - {service.Name}"
        };

        _context.Transactions.Add(transaction);

        await _context.SaveChangesAsync();

        return Ok(new
        {
            order.Id,
            order.TargetUrl,
            order.Quantity,
            order.UnitPrice,
            order.TotalPrice,
            order.Status,
            service = new
            {
                service.Id,
                service.Name
            },
            balance = user.Balance
        });
    }

    [HttpGet]
    public async Task<IActionResult> GetOrders([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Unauthorized();

        var query = _context.Orders
            .Include(o => o.Service)
            .ThenInclude(s => s.ServiceCategory)
            .Where(o => o.UserId == user.Id)
            .OrderByDescending(o => o.CreatedAt);

        var total = await query.CountAsync();
        var orders = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(o => new
            {
                o.Id,
                o.TargetUrl,
                o.Quantity,
                o.UnitPrice,
                o.TotalPrice,
                o.Status,
                o.CreatedAt,
                o.CompletedAt,
                o.Notes,
                service = new
                {
                    o.Service.Id,
                    o.Service.Name,
                    category = new
                    {
                        o.Service.ServiceCategory.Id,
                        o.Service.ServiceCategory.Name
                    }
                }
            })
            .ToListAsync();

        return Ok(new
        {
            orders,
            total,
            page,
            pageSize,
            totalPages = (int)Math.Ceiling(total / (double)pageSize)
        });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetOrder(int id)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Unauthorized();

        var order = await _context.Orders
            .Include(o => o.Service)
            .ThenInclude(s => s.ServiceCategory)
            .FirstOrDefaultAsync(o => o.Id == id && o.UserId == user.Id);

        if (order == null)
            return NotFound();

        return Ok(new
        {
            order.Id,
            order.TargetUrl,
            order.Quantity,
            order.UnitPrice,
            order.TotalPrice,
            order.Status,
            order.OrderId,
            order.CreatedAt,
            order.CompletedAt,
            order.Notes,
            service = new
            {
                order.Service.Id,
                order.Service.Name,
                order.Service.Description,
                category = new
                {
                    order.Service.ServiceCategory.Id,
                    order.Service.ServiceCategory.Name
                }
            }
        });
    }
}

