using Batap.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Batap.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NotificationsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public NotificationsController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetNotifications([FromQuery] int? limit = null)
    {
        var query = _context.Notifications
            .Where(n => n.IsActive && 
                       (n.ExpiresAt == null || n.ExpiresAt > DateTime.UtcNow))
            .OrderByDescending(n => n.DisplayOrder)
            .ThenByDescending(n => n.CreatedAt);

        if (limit.HasValue)
        {
            var notifications = await query
                .Take(limit.Value)
                .Select(n => new
                {
                    n.Id,
                    n.Title,
                    n.Content,
                    n.Type,
                    n.CreatedAt,
                    n.ExpiresAt
                })
                .ToListAsync();
            return Ok(notifications);
        }

        var allNotifications = await query
            .Select(n => new
            {
                n.Id,
                n.Title,
                n.Content,
                n.Type,
                n.CreatedAt,
                n.ExpiresAt
            })
            .ToListAsync();

        return Ok(allNotifications);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetNotification(int id)
    {
        var notification = await _context.Notifications
            .FirstOrDefaultAsync(n => n.Id == id && n.IsActive);

        if (notification == null)
            return NotFound();

        return Ok(new
        {
            notification.Id,
            notification.Title,
            notification.Content,
            notification.Type,
            notification.CreatedAt,
            notification.ExpiresAt
        });
    }
}

