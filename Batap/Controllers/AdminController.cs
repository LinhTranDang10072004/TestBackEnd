using Batap.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Batap.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "AdminOnly")]
public class AdminController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public AdminController(ApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Lấy tổng doanh số theo khoảng thời gian
    /// </summary>
    [HttpGet("revenue/summary")]
    public async Task<IActionResult> GetRevenueSummary(
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null)
    {
        var start = startDate ?? DateTime.UtcNow.AddDays(-30);
        var end = endDate ?? DateTime.UtcNow;

        // Tổng doanh số từ orders (chỉ tính các order đã completed)
        var totalRevenue = await _context.Orders
            .Where(o => o.Status == "Completed" && o.CreatedAt >= start && o.CreatedAt <= end)
            .SumAsync(o => (decimal?)o.TotalPrice) ?? 0;

        // Tổng số đơn hàng
        var totalOrders = await _context.Orders
            .Where(o => o.CreatedAt >= start && o.CreatedAt <= end)
            .CountAsync();

        // Số đơn hàng đã hoàn thành
        var completedOrders = await _context.Orders
            .Where(o => o.Status == "Completed" && o.CreatedAt >= start && o.CreatedAt <= end)
            .CountAsync();

        // Tổng số tiền nạp (deposits)
        var totalDeposits = await _context.Transactions
            .Where(t => t.Type == "Deposit" && t.Status == "Completed" && t.CreatedAt >= start && t.CreatedAt <= end)
            .SumAsync(t => (decimal?)t.Amount) ?? 0;

        // Tổng số user
        var totalUsers = await _context.Users.CountAsync();

        // User mới trong khoảng thời gian
        var newUsers = await _context.Users
            .Where(u => u.CreatedAt >= start && u.CreatedAt <= end)
            .CountAsync();

        return Ok(new
        {
            period = new
            {
                startDate = start,
                endDate = end
            },
            revenue = new
            {
                totalRevenue = totalRevenue,
                totalDeposits = totalDeposits,
                totalOrders = totalOrders,
                completedOrders = completedOrders,
                pendingOrders = totalOrders - completedOrders
            },
            users = new
            {
                total = totalUsers,
                newUsers = newUsers
            }
        });
    }

    /// <summary>
    /// Lấy doanh số theo ngày
    /// </summary>
    [HttpGet("revenue/daily")]
    public async Task<IActionResult> GetDailyRevenue(
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null)
    {
        var start = startDate ?? DateTime.UtcNow.AddDays(-30);
        var end = endDate ?? DateTime.UtcNow;

        var dailyRevenue = await _context.Orders
            .Where(o => o.Status == "Completed" && o.CreatedAt >= start && o.CreatedAt <= end)
            .GroupBy(o => o.CreatedAt.Date)
            .Select(g => new
            {
                date = g.Key,
                revenue = g.Sum(o => o.TotalPrice),
                orderCount = g.Count()
            })
            .OrderBy(r => r.date)
            .ToListAsync();

        return Ok(dailyRevenue);
    }

    /// <summary>
    /// Lấy doanh số theo service
    /// </summary>
    [HttpGet("revenue/by-service")]
    public async Task<IActionResult> GetRevenueByService(
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null)
    {
        var start = startDate ?? DateTime.UtcNow.AddDays(-30);
        var end = endDate ?? DateTime.UtcNow;

        var revenueByService = await _context.Orders
            .Include(o => o.Service)
            .ThenInclude(s => s.ServiceCategory)
            .Where(o => o.Status == "Completed" && o.CreatedAt >= start && o.CreatedAt <= end)
            .GroupBy(o => new { o.ServiceId, ServiceName = o.Service.Name, CategoryName = o.Service.ServiceCategory.Name })
            .Select(g => new
            {
                serviceId = g.Key.ServiceId,
                serviceName = g.Key.ServiceName,
                categoryName = g.Key.CategoryName,
                revenue = g.Sum(o => o.TotalPrice),
                orderCount = g.Count(),
                totalQuantity = g.Sum(o => o.Quantity)
            })
            .OrderByDescending(r => r.revenue)
            .ToListAsync();

        return Ok(revenueByService);
    }

    /// <summary>
    /// Lấy doanh số theo category
    /// </summary>
    [HttpGet("revenue/by-category")]
    public async Task<IActionResult> GetRevenueByCategory(
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null)
    {
        var start = startDate ?? DateTime.UtcNow.AddDays(-30);
        var end = endDate ?? DateTime.UtcNow;

        var revenueByCategory = await _context.Orders
            .Include(o => o.Service)
            .ThenInclude(s => s.ServiceCategory)
            .Where(o => o.Status == "Completed" && o.CreatedAt >= start && o.CreatedAt <= end)
            .GroupBy(o => new { o.Service.ServiceCategory.Id, o.Service.ServiceCategory.Name })
            .Select(g => new
            {
                categoryId = g.Key.Id,
                categoryName = g.Key.Name,
                revenue = g.Sum(o => o.TotalPrice),
                orderCount = g.Count(),
                totalQuantity = g.Sum(o => o.Quantity)
            })
            .OrderByDescending(r => r.revenue)
            .ToListAsync();

        return Ok(revenueByCategory);
    }

    /// <summary>
    /// Lấy danh sách đơn hàng với thông tin chi tiết
    /// </summary>
    [HttpGet("orders")]
    public async Task<IActionResult> GetAllOrders(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        [FromQuery] string? status = null,
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null)
    {
        var query = _context.Orders
            .Include(o => o.User)
            .Include(o => o.Service)
            .ThenInclude(s => s.ServiceCategory)
            .AsQueryable();

        if (!string.IsNullOrEmpty(status))
            query = query.Where(o => o.Status == status);

        if (startDate.HasValue)
            query = query.Where(o => o.CreatedAt >= startDate.Value);

        if (endDate.HasValue)
            query = query.Where(o => o.CreatedAt <= endDate.Value);

        var total = await query.CountAsync();

        var orders = await query
            .OrderByDescending(o => o.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(o => new
            {
                id = o.Id,
                userId = o.UserId,
                userEmail = o.User.Email,
                userName = o.User.FullName,
                serviceId = o.ServiceId,
                serviceName = o.Service.Name,
                categoryName = o.Service.ServiceCategory.Name,
                targetUrl = o.TargetUrl,
                quantity = o.Quantity,
                unitPrice = o.UnitPrice,
                totalPrice = o.TotalPrice,
                status = o.Status,
                orderId = o.OrderId,
                notes = o.Notes,
                createdAt = o.CreatedAt,
                completedAt = o.CompletedAt
            })
            .ToListAsync();

        return Ok(new
        {
            total,
            page,
            pageSize,
            totalPages = (int)Math.Ceiling(total / (double)pageSize),
            data = orders
        });
    }

    /// <summary>
    /// Lấy thống kê tổng quan
    /// </summary>
    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboard()
    {
        var today = DateTime.UtcNow.Date;
        var thisMonth = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1);
        var lastMonth = thisMonth.AddMonths(-1);

        // Doanh số hôm nay
        var todayRevenue = await _context.Orders
            .Where(o => o.Status == "Completed" && o.CreatedAt >= today)
            .SumAsync(o => (decimal?)o.TotalPrice) ?? 0;

        // Doanh số tháng này
        var thisMonthRevenue = await _context.Orders
            .Where(o => o.Status == "Completed" && o.CreatedAt >= thisMonth)
            .SumAsync(o => (decimal?)o.TotalPrice) ?? 0;

        // Doanh số tháng trước
        var lastMonthRevenue = await _context.Orders
            .Where(o => o.Status == "Completed" && o.CreatedAt >= lastMonth && o.CreatedAt < thisMonth)
            .SumAsync(o => (decimal?)o.TotalPrice) ?? 0;

        // Đơn hàng hôm nay
        var todayOrders = await _context.Orders
            .Where(o => o.CreatedAt >= today)
            .CountAsync();

        // Đơn hàng tháng này
        var thisMonthOrders = await _context.Orders
            .Where(o => o.CreatedAt >= thisMonth)
            .CountAsync();

        // Tổng số user
        var totalUsers = await _context.Users.CountAsync();

        // User mới tháng này
        var newUsersThisMonth = await _context.Users
            .Where(u => u.CreatedAt >= thisMonth)
            .CountAsync();

        // Đơn hàng đang chờ xử lý
        var pendingOrders = await _context.Orders
            .Where(o => o.Status == "Pending" || o.Status == "Processing")
            .CountAsync();

        return Ok(new
        {
            revenue = new
            {
                today = todayRevenue,
                thisMonth = thisMonthRevenue,
                lastMonth = lastMonthRevenue,
                growth = lastMonthRevenue > 0 
                    ? ((thisMonthRevenue - lastMonthRevenue) / lastMonthRevenue * 100) 
                    : 0
            },
            orders = new
            {
                today = todayOrders,
                thisMonth = thisMonthOrders,
                pending = pendingOrders
            },
            users = new
            {
                total = totalUsers,
                newThisMonth = newUsersThisMonth
            }
        });
    }
}
