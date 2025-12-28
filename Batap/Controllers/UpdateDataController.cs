using Batap.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Batap.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UpdateDataController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<UpdateDataController> _logger;

    public UpdateDataController(ApplicationDbContext context, ILogger<UpdateDataController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpPost("update-services-slug")]
    public async Task<IActionResult> UpdateServicesSlug()
    {
        try
        {
            _logger.LogInformation("Bắt đầu update Slug và VideoUrl cho Services...");

            // Update Facebook services (CategoryId = 1)
            var facebookServices = await _context.Services
                .Where(s => s.ServiceCategoryId == 1)
                .ToListAsync();

            int updatedCount = 0;

            foreach (var service in facebookServices)
            {
                string? oldSlug = service.Slug;
                string? oldVideoUrl = service.VideoUrl;

                // Update Slug
                service.Slug = service.Id switch
                {
                    1 => "auto-like",
                    2 => "auto-share",
                    3 => "auto-comment",
                    4 => "like-comment",
                    5 => "hack-mat",
                    6 => "auto-follow",
                    7 => "like-page",
                    8 => "tang-member-group",
                    9 => "hack-view-facebook",
                    10 => "danh-gia-fanpage",
                    11 => "vip-like",
                    12 => "hack-view-story",
                    13 => "tich-xanh-facebook",
                    _ => service.Slug
                };

                // Update VideoUrl cho services chính
                if (service.Id == 1)
                {
                    service.VideoUrl = "https://youtu.be/o3j_sqRWQRM";
                }
                else if (service.Id == 3)
                {
                    service.VideoUrl = "https://www.youtube.com/watch?v=huong-dan-hack-cmt-auto-comment-facebook";
                }

                // Chỉ update nếu có thay đổi
                if (service.Slug != oldSlug || service.VideoUrl != oldVideoUrl)
                {
                    updatedCount++;
                    _logger.LogInformation($"Updated Service ID {service.Id}: {service.Name} - Slug: {oldSlug} -> {service.Slug}");
                }
            }

            await _context.SaveChangesAsync();

            _logger.LogInformation($"Đã cập nhật {updatedCount} services thành công");

            // Lấy danh sách services đã update để trả về
            var updatedServices = await _context.Services
                .Where(s => s.ServiceCategoryId == 1 && s.Slug != null)
                .Select(s => new
                {
                    s.Id,
                    s.Name,
                    s.Slug,
                    s.VideoUrl
                })
                .OrderBy(s => s.Id)
                .ToListAsync();

            return Ok(new
            {
                success = true,
                message = $"Đã cập nhật Slug và VideoUrl thành công cho {updatedCount} dịch vụ",
                updatedCount = updatedCount,
                services = updatedServices
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Lỗi khi cập nhật dữ liệu");
            return StatusCode(500, new
            {
                success = false,
                message = "Lỗi khi cập nhật dữ liệu",
                error = ex.Message
            });
        }
    }

    [HttpPost("update-all-services-slug")]
    public async Task<IActionResult> UpdateAllServicesSlug()
    {
        try
        {
            _logger.LogInformation("Bắt đầu update Slug cho TẤT CẢ Services...");

            var allServices = await _context.Services.ToListAsync();
            int updatedCount = 0;

            foreach (var service in allServices)
            {
                string? oldSlug = service.Slug;

                // Update Slug dựa vào ID
                service.Slug = service.Id switch
                {
                    // Facebook (1-13)
                    1 => "auto-like",
                    2 => "auto-share",
                    3 => "auto-comment",
                    4 => "like-comment",
                    5 => "hack-mat",
                    6 => "auto-follow",
                    7 => "like-page",
                    8 => "tang-member-group",
                    9 => "hack-view-facebook",
                    10 => "danh-gia-fanpage",
                    11 => "vip-like",
                    12 => "hack-view-story",
                    13 => "tich-xanh-facebook",
                    // Tiktok (14-20)
                    14 => "tiktok-like",
                    15 => "tiktok-follow",
                    16 => "tiktok-live",
                    17 => "tiktok-view",
                    18 => "tiktok-comment",
                    19 => "tiktok-save",
                    20 => "tiktok-share",
                    // Instagram (21-25)
                    21 => "instagram-follow",
                    22 => "instagram-view",
                    23 => "instagram-like",
                    24 => "instagram-comment",
                    25 => "instagram-viplike",
                    // Youtube, Google (26-32)
                    26 => "youtube-premium",
                    27 => "youtube-view",
                    28 => "youtube-like",
                    29 => "youtube-live",
                    30 => "youtube-sub",
                    31 => "youtube-comment",
                    32 => "google-maps-review",
                    // Shopee (33-34)
                    33 => "shopee-like",
                    34 => "shopee-follow",
                    // Telegram, Twitter (35-37)
                    35 => "twitter-like",
                    36 => "twitter-follow",
                    37 => "telegram-member",
                    _ => service.Slug
                };

                // Update VideoUrl cho services chính
                if (service.Id == 1)
                {
                    service.VideoUrl = "https://youtu.be/o3j_sqRWQRM";
                }
                else if (service.Id == 3)
                {
                    service.VideoUrl = "https://www.youtube.com/watch?v=huong-dan-hack-cmt-auto-comment-facebook";
                }

                if (service.Slug != oldSlug)
                {
                    updatedCount++;
                }
            }

            await _context.SaveChangesAsync();

            _logger.LogInformation($"Đã cập nhật {updatedCount} services thành công");

            var updatedServices = await _context.Services
                .Where(s => s.Slug != null)
                .Select(s => new
                {
                    s.Id,
                    s.Name,
                    s.Slug,
                    s.VideoUrl,
                    categoryName = s.ServiceCategory.Name
                })
                .OrderBy(s => s.Id)
                .ToListAsync();

            return Ok(new
            {
                success = true,
                message = $"Đã cập nhật Slug thành công cho {updatedCount} dịch vụ",
                updatedCount = updatedCount,
                totalServices = allServices.Count,
                services = updatedServices
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Lỗi khi cập nhật dữ liệu");
            return StatusCode(500, new
            {
                success = false,
                message = "Lỗi khi cập nhật dữ liệu",
                error = ex.Message
            });
        }
    }

    [HttpGet("check-services")]
    public async Task<IActionResult> CheckServices()
    {
        try
        {
            var services = await _context.Services
                .Include(s => s.ServiceCategory)
                .Select(s => new
                {
                    s.Id,
                    s.Name,
                    s.Slug,
                    s.VideoUrl,
                    categoryName = s.ServiceCategory.Name,
                    categoryId = s.ServiceCategoryId
                })
                .OrderBy(s => s.categoryId)
                .ThenBy(s => s.Id)
                .ToListAsync();

            var withSlug = services.Count(s => s.Slug != null);
            var withoutSlug = services.Count(s => s.Slug == null);
            var withVideoUrl = services.Count(s => s.VideoUrl != null);

            return Ok(new
            {
                totalServices = services.Count,
                withSlug = withSlug,
                withoutSlug = withoutSlug,
                withVideoUrl = withVideoUrl,
                services = services
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                success = false,
                message = "Lỗi khi kiểm tra dữ liệu",
                error = ex.Message
            });
        }
    }
}

