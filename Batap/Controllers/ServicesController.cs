using Batap.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Batap.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ServicesController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public ServicesController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet("categories")]
    public async Task<IActionResult> GetCategories()
    {
        var categories = await _context.ServiceCategories
            .Where(c => c.IsActive)
            .OrderBy(c => c.DisplayOrder)
            .Select(c => new
            {
                id = c.Id,
                name = c.Name,
                description = c.Description,
                displayOrder = c.DisplayOrder
            })
            .ToListAsync();

        return Ok(categories);
    }

    [HttpGet]
    public async Task<IActionResult> GetServices([FromQuery] int? categoryId = null)
    {
        var query = _context.Services
            .Include(s => s.ServiceCategory)
            .Where(s => s.IsActive);

        if (categoryId.HasValue)
        {
            query = query.Where(s => s.ServiceCategoryId == categoryId.Value);
        }

        var services = await query
            .OrderBy(s => s.DisplayOrder)
            .Select(s => new
            {
                id = s.Id,
                name = s.Name,
                title = s.Name,
                description = s.Description,
                basePrice = s.BasePrice,
                unit = s.Unit,
                minQuantity = s.MinQuantity,
                maxQuantity = s.MaxQuantity,
                server = s.Server,
                slug = s.Slug,
                videoUrl = s.VideoUrl,
                category = new
                {
                    id = s.ServiceCategory.Id,
                    name = s.ServiceCategory.Name
                }
            })
            .ToListAsync();

        return Ok(services);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetService(int id)
    {
        var service = await _context.Services
            .Include(s => s.ServiceCategory)
            .Include(s => s.Prices)
            .Where(s => s.Id == id && s.IsActive)
            .Select(s => new
            {
                id = s.Id,
                name = s.Name,
                title = s.Name,
                description = s.Description,
                basePrice = s.BasePrice,
                unit = s.Unit,
                minQuantity = s.MinQuantity,
                maxQuantity = s.MaxQuantity,
                server = s.Server,
                slug = s.Slug,
                videoUrl = s.VideoUrl,
                detailContent = s.DetailContent,
                category = new
                {
                    id = s.ServiceCategory.Id,
                    name = s.ServiceCategory.Name,
                    description = s.ServiceCategory.Description
                },
                prices = s.Prices.Select(p => new
                {
                    userLevel = p.UserLevel,
                    pricePerUnit = p.PricePerUnit
                }).OrderBy(p => p.userLevel).ToList()
            })
            .FirstOrDefaultAsync();

        if (service == null)
        {
            return NotFound(new { message = "Service not found" });
        }

        return Ok(service);
    }

    [HttpGet("{id}/detail")]
    public async Task<IActionResult> GetServiceDetail(int id)
    {
        var service = await _context.Services
            .Include(s => s.ServiceCategory)
            .Include(s => s.Prices)
            .Where(s => s.Id == id && s.IsActive)
            .FirstOrDefaultAsync();

        if (service == null)
        {
            return NotFound(new { message = "Service not found" });
        }

        // Get prices - if no custom prices, use base price for all levels
        var prices = service.Prices.Any() 
            ? service.Prices.Select(p => new
            {
                userLevel = p.UserLevel,
                pricePerUnit = p.PricePerUnit
            }).OrderBy(p => p.userLevel).ToList()
            : new[]
            {
                new { userLevel = 1, pricePerUnit = service.BasePrice },
                new { userLevel = 2, pricePerUnit = service.BasePrice },
                new { userLevel = 3, pricePerUnit = service.BasePrice },
                new { userLevel = 4, pricePerUnit = service.BasePrice }
            }.ToList();

        // Get related services (same category, exclude current service)
        var relatedServices = await _context.Services
            .Where(s => s.ServiceCategoryId == service.ServiceCategoryId 
                && s.Id != id 
                && s.IsActive)
            .OrderBy(s => s.DisplayOrder)
            .Take(6)
            .Select(s => new
            {
                id = s.Id,
                name = s.Name,
                title = s.Name,
                basePrice = s.BasePrice,
                unit = s.Unit,
                slug = s.Slug ?? $"service-{s.Id}"
            })
            .ToListAsync();

        // Parse detail content if available, otherwise create default content
        var contentSections = new List<object>();
        if (!string.IsNullOrEmpty(service.DetailContent))
        {
            // If DetailContent is JSON, parse it
            try
            {
                var contentObj = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, object>>(service.DetailContent);
                if (contentObj != null && contentObj.ContainsKey("sections"))
                {
                    contentSections = System.Text.Json.JsonSerializer.Deserialize<List<object>>(contentObj["sections"].ToString() ?? "[]") ?? new List<object>();
                }
            }
            catch
            {
                // If parsing fails, treat as plain text
                contentSections = new List<object>
                {
                    new { title = "Mô tả", content = service.DetailContent }
                };
            }
        }

        // Default content if no detail content
        if (!contentSections.Any())
        {
            contentSections = new List<object>
            {
                new { title = "Mô tả dịch vụ", content = service.Description }
            };
        }

        var response = new
        {
            id = service.Id,
            name = service.Name,
            title = service.Name,
            description = service.Description,
            basePrice = service.BasePrice,
            unit = service.Unit,
            minQuantity = service.MinQuantity,
            maxQuantity = service.MaxQuantity,
            server = service.Server,
            slug = service.Slug ?? $"service-{service.Id}",
            videoUrl = service.VideoUrl,
            category = new
            {
                id = service.ServiceCategory.Id,
                name = service.ServiceCategory.Name
            },
            prices = prices,
            content = new
            {
                title = service.Name,
                videoUrl = service.VideoUrl,
                sections = contentSections,
                contactInfo = new
                {
                    website = "like68.vn",
                    email = "like68vn@gmail.com",
                    fanpage = "fb.com/like68.vn",
                    address = "70 Lữ Gia, P5, Q11, Hồ Chí Minh, Ho Chi Minh City 700000, Vietnam"
                }
            },
            relatedServices = relatedServices
        };

        return Ok(response);
    }

    [HttpGet("{id}/price")]
    public async Task<IActionResult> GetServicePrice(int id, [FromQuery] int? userLevel = null)
    {
        var service = await _context.Services
            .Where(s => s.Id == id && s.IsActive)
            .FirstOrDefaultAsync();

        if (service == null)
        {
            return NotFound(new { message = "Service not found" });
        }

        // If userLevel is provided, get specific price for that level
        if (userLevel.HasValue)
        {
            var price = await _context.Prices
                .Where(p => p.ServiceId == id && p.UserLevel == userLevel.Value)
                .Select(p => new
                {
                    userLevel = p.UserLevel,
                    pricePerUnit = p.PricePerUnit
                })
                .FirstOrDefaultAsync();

            if (price != null)
            {
                return Ok(price);
            }
        }

        // Otherwise, return all prices for this service
        var prices = await _context.Prices
            .Where(p => p.ServiceId == id)
            .Select(p => new
            {
                userLevel = p.UserLevel,
                pricePerUnit = p.PricePerUnit
            })
            .OrderBy(p => p.userLevel)
            .ToListAsync();

        // If no custom prices exist, return base price for all levels
        if (!prices.Any())
        {
            return Ok(new[]
            {
                new { userLevel = 1, pricePerUnit = service.BasePrice },
                new { userLevel = 2, pricePerUnit = service.BasePrice },
                new { userLevel = 3, pricePerUnit = service.BasePrice },
                new { userLevel = 4, pricePerUnit = service.BasePrice }
            });
        }

        return Ok(prices);
    }
}

