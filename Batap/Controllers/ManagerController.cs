using Batap.Data;
using Batap.Models;
using Batap.Models.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Batap.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "AdminOrManager")]
public class ManagerController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public ManagerController(ApplicationDbContext context)
    {
        _context = context;
    }

    #region Service Category CRUD

    [HttpGet("categories")]
    public async Task<IActionResult> GetAllCategories()
    {
        var categories = await _context.ServiceCategories
            .OrderBy(c => c.DisplayOrder)
            .Select(c => new
            {
                id = c.Id,
                name = c.Name,
                description = c.Description,
                displayOrder = c.DisplayOrder,
                isActive = c.IsActive,
                serviceCount = c.Services.Count
            })
            .ToListAsync();

        return Ok(categories);
    }

    [HttpGet("categories/{id}")]
    public async Task<IActionResult> GetCategory(int id)
    {
        var category = await _context.ServiceCategories
            .Where(c => c.Id == id)
            .Select(c => new
            {
                id = c.Id,
                name = c.Name,
                description = c.Description,
                displayOrder = c.DisplayOrder,
                isActive = c.IsActive,
                services = c.Services.Select(s => new
                {
                    id = s.Id,
                    name = s.Name
                }).ToList()
            })
            .FirstOrDefaultAsync();

        if (category == null)
            return NotFound(new { message = "Category not found" });

        return Ok(category);
    }

    [HttpPost("categories")]
    public async Task<IActionResult> CreateCategory([FromBody] CreateCategoryDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var category = new ServiceCategory
        {
            Name = dto.Name,
            Description = dto.Description,
            DisplayOrder = dto.DisplayOrder,
            IsActive = dto.IsActive
        };

        _context.ServiceCategories.Add(category);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetCategory), new { id = category.Id }, new
        {
            id = category.Id,
            name = category.Name,
            description = category.Description,
            displayOrder = category.DisplayOrder,
            isActive = category.IsActive
        });
    }

    [HttpPut("categories/{id}")]
    public async Task<IActionResult> UpdateCategory(int id, [FromBody] UpdateCategoryDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var category = await _context.ServiceCategories.FindAsync(id);
        if (category == null)
            return NotFound(new { message = "Category not found" });

        if (dto.Name != null)
            category.Name = dto.Name;
        if (dto.Description != null)
            category.Description = dto.Description;
        if (dto.DisplayOrder.HasValue)
            category.DisplayOrder = dto.DisplayOrder.Value;
        if (dto.IsActive.HasValue)
            category.IsActive = dto.IsActive.Value;

        await _context.SaveChangesAsync();

        return Ok(new
        {
            id = category.Id,
            name = category.Name,
            description = category.Description,
            displayOrder = category.DisplayOrder,
            isActive = category.IsActive
        });
    }

    [HttpDelete("categories/{id}")]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        var category = await _context.ServiceCategories
            .Include(c => c.Services)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (category == null)
            return NotFound(new { message = "Category not found" });

        if (category.Services.Any())
            return BadRequest(new { message = "Cannot delete category with existing services" });

        _context.ServiceCategories.Remove(category);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    #endregion

    #region Service CRUD

    [HttpGet("services")]
    public async Task<IActionResult> GetAllServices([FromQuery] int? categoryId = null)
    {
        var query = _context.Services
            .Include(s => s.ServiceCategory)
            .Include(s => s.Prices)
            .AsQueryable();

        if (categoryId.HasValue)
            query = query.Where(s => s.ServiceCategoryId == categoryId.Value);

        var services = await query
            .OrderBy(s => s.DisplayOrder)
            .Select(s => new
            {
                id = s.Id,
                name = s.Name,
                description = s.Description,
                basePrice = s.BasePrice,
                unit = s.Unit,
                minQuantity = s.MinQuantity,
                maxQuantity = s.MaxQuantity,
                isActive = s.IsActive,
                displayOrder = s.DisplayOrder,
                server = s.Server,
                videoUrl = s.VideoUrl,
                slug = s.Slug,
                category = new
                {
                    id = s.ServiceCategory.Id,
                    name = s.ServiceCategory.Name
                },
                prices = s.Prices.Select(p => new
                {
                    id = p.Id,
                    userLevel = p.UserLevel,
                    pricePerUnit = p.PricePerUnit
                }).OrderBy(p => p.userLevel).ToList(),
                createdAt = s.CreatedAt
            })
            .ToListAsync();

        return Ok(services);
    }

    [HttpGet("services/{id}")]
    public async Task<IActionResult> GetService(int id)
    {
        var service = await _context.Services
            .Include(s => s.ServiceCategory)
            .Include(s => s.Prices)
            .Where(s => s.Id == id)
            .Select(s => new
            {
                id = s.Id,
                serviceCategoryId = s.ServiceCategoryId,
                name = s.Name,
                description = s.Description,
                basePrice = s.BasePrice,
                unit = s.Unit,
                minQuantity = s.MinQuantity,
                maxQuantity = s.MaxQuantity,
                isActive = s.IsActive,
                displayOrder = s.DisplayOrder,
                server = s.Server,
                videoUrl = s.VideoUrl,
                detailContent = s.DetailContent,
                slug = s.Slug,
                category = new
                {
                    id = s.ServiceCategory.Id,
                    name = s.ServiceCategory.Name
                },
                prices = s.Prices.Select(p => new
                {
                    id = p.Id,
                    userLevel = p.UserLevel,
                    pricePerUnit = p.PricePerUnit
                }).OrderBy(p => p.userLevel).ToList(),
                createdAt = s.CreatedAt
            })
            .FirstOrDefaultAsync();

        if (service == null)
            return NotFound(new { message = "Service not found" });

        return Ok(service);
    }

    [HttpPost("services")]
    public async Task<IActionResult> CreateService([FromBody] CreateServiceDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        // Verify category exists
        var category = await _context.ServiceCategories.FindAsync(dto.ServiceCategoryId);
        if (category == null)
            return BadRequest(new { message = "Category not found" });

        var service = new Service
        {
            ServiceCategoryId = dto.ServiceCategoryId,
            Name = dto.Name,
            Description = dto.Description,
            BasePrice = dto.BasePrice,
            Unit = dto.Unit,
            MinQuantity = dto.MinQuantity,
            MaxQuantity = dto.MaxQuantity,
            IsActive = dto.IsActive,
            DisplayOrder = dto.DisplayOrder,
            Server = dto.Server,
            VideoUrl = dto.VideoUrl,
            DetailContent = dto.DetailContent,
            Slug = dto.Slug,
            CreatedAt = DateTime.UtcNow
        };

        _context.Services.Add(service);
        await _context.SaveChangesAsync();

        // Add prices if provided
        if (dto.Prices != null && dto.Prices.Any())
        {
            var prices = dto.Prices.Select(p => new Price
            {
                ServiceId = service.Id,
                UserLevel = p.UserLevel,
                PricePerUnit = p.PricePerUnit,
                CreatedAt = DateTime.UtcNow
            }).ToList();

            _context.Prices.AddRange(prices);
            await _context.SaveChangesAsync();
        }

        // Reload with prices
        await _context.Entry(service).Collection(s => s.Prices).LoadAsync();

        return CreatedAtAction(nameof(GetService), new { id = service.Id }, new
        {
            id = service.Id,
            serviceCategoryId = service.ServiceCategoryId,
            name = service.Name,
            description = service.Description,
            basePrice = service.BasePrice,
            unit = service.Unit,
            minQuantity = service.MinQuantity,
            maxQuantity = service.MaxQuantity,
            isActive = service.IsActive,
            displayOrder = service.DisplayOrder,
            server = service.Server,
            videoUrl = service.VideoUrl,
            slug = service.Slug,
            prices = service.Prices.Select(p => new
            {
                id = p.Id,
                userLevel = p.UserLevel,
                pricePerUnit = p.PricePerUnit
            }).ToList()
        });
    }

    [HttpPut("services/{id}")]
    public async Task<IActionResult> UpdateService(int id, [FromBody] UpdateServiceDto dto)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState
                .Where(x => x.Value?.Errors.Count > 0)
                .SelectMany(x => x.Value!.Errors.Select(e => new { field = x.Key, message = e.ErrorMessage }))
                .ToList();
            return BadRequest(new { message = "Validation failed", errors = errors });
        }

        var service = await _context.Services
            .Include(s => s.Prices)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (service == null)
            return NotFound(new { message = "Service not found" });

        try
        {
            // Update category if provided
            if (dto.ServiceCategoryId.HasValue)
            {
                var category = await _context.ServiceCategories.FindAsync(dto.ServiceCategoryId.Value);
                if (category == null)
                    return BadRequest(new { message = "Category not found", categoryId = dto.ServiceCategoryId.Value });
                service.ServiceCategoryId = dto.ServiceCategoryId.Value;
            }

            if (dto.Name != null)
                service.Name = dto.Name;
            if (dto.Description != null)
                service.Description = dto.Description;
            if (dto.BasePrice.HasValue)
                service.BasePrice = dto.BasePrice.Value;
            if (dto.Unit != null)
                service.Unit = dto.Unit;
            if (dto.MinQuantity.HasValue)
                service.MinQuantity = dto.MinQuantity.Value;
            if (dto.MaxQuantity.HasValue)
                service.MaxQuantity = dto.MaxQuantity;
            if (dto.IsActive.HasValue)
                service.IsActive = dto.IsActive.Value;
            if (dto.DisplayOrder.HasValue)
                service.DisplayOrder = dto.DisplayOrder.Value;
            if (dto.Server != null)
                service.Server = dto.Server;
            if (dto.VideoUrl != null)
                service.VideoUrl = dto.VideoUrl;
            if (dto.DetailContent != null)
                service.DetailContent = dto.DetailContent;
            if (dto.Slug != null)
                service.Slug = dto.Slug;

            // Update prices if provided
            if (dto.Prices != null && dto.Prices.Any())
            {
                foreach (var priceDto in dto.Prices)
                {
                    // If price has Id, update existing price
                    if (priceDto.Id > 0)
                    {
                        var price = service.Prices.FirstOrDefault(p => p.Id == priceDto.Id);
                        if (price != null)
                        {
                            if (priceDto.UserLevel.HasValue)
                                price.UserLevel = priceDto.UserLevel.Value;
                            if (priceDto.PricePerUnit.HasValue)
                                price.PricePerUnit = priceDto.PricePerUnit.Value;
                            price.UpdatedAt = DateTime.UtcNow;
                        }
                        else
                        {
                            return BadRequest(new { message = $"Price with id {priceDto.Id} not found for this service" });
                        }
                    }
                    else
                    {
                        // Create new price if no Id provided
                        var newPrice = new Price
                        {
                            ServiceId = service.Id,
                            UserLevel = priceDto.UserLevel ?? 1,
                            PricePerUnit = priceDto.PricePerUnit ?? service.BasePrice,
                            CreatedAt = DateTime.UtcNow
                        };
                        service.Prices.Add(newPrice);
                    }
                }
            }

            await _context.SaveChangesAsync();

            // Reload with category
            await _context.Entry(service).Reference(s => s.ServiceCategory).LoadAsync();

            return Ok(new
            {
                id = service.Id,
                serviceCategoryId = service.ServiceCategoryId,
                name = service.Name,
                description = service.Description,
                basePrice = service.BasePrice,
                unit = service.Unit,
                minQuantity = service.MinQuantity,
                maxQuantity = service.MaxQuantity,
                isActive = service.IsActive,
                displayOrder = service.DisplayOrder,
                server = service.Server,
                videoUrl = service.VideoUrl,
                slug = service.Slug,
                category = new
                {
                    id = service.ServiceCategory.Id,
                    name = service.ServiceCategory.Name
                },
                prices = service.Prices.Select(p => new
                {
                    id = p.Id,
                    userLevel = p.UserLevel,
                    pricePerUnit = p.PricePerUnit
                }).OrderBy(p => p.userLevel).ToList()
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = "Error updating service", error = ex.Message });
        }
    }

    [HttpDelete("services/{id}")]
    public async Task<IActionResult> DeleteService(int id)
    {
        var service = await _context.Services
            .Include(s => s.Orders)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (service == null)
            return NotFound(new { message = "Service not found" });

        if (service.Orders.Any())
            return BadRequest(new { message = "Cannot delete service with existing orders" });

        _context.Services.Remove(service);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    #endregion
}

