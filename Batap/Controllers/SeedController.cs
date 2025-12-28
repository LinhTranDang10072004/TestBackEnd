using Batap.Services;
using Microsoft.AspNetCore.Mvc;

namespace Batap.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SeedController : ControllerBase
{
    private readonly DataSeeder _dataSeeder;

    public SeedController(DataSeeder dataSeeder)
    {
        _dataSeeder = dataSeeder;
    }

    [HttpGet("roles")]
    public IActionResult CheckRoles()
    {
        return Ok(new { message = "Roles endpoint is available" });
    }

    [HttpPost("roles")]
    public async Task<IActionResult> SeedRoles()
    {
        try
        {
            await _dataSeeder.SeedRolesAsync();
            return Ok(new
            {
                message = "Roles đã được seed thành công!",
                roles = new[] { "Admin", "Manager" }
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = "Lỗi khi seed roles", error = ex.Message });
        }
    }

    [HttpPost("users")]
    public async Task<IActionResult> SeedUsers()
    {
        try
        {
            // Đảm bảo roles đã được seed trước
            await _dataSeeder.SeedRolesAsync();
            
            await _dataSeeder.SeedUsersAsync();
            return Ok(new
            {
                message = "Users đã được seed thành công!",
                users = new[]
                {
                    new { email = "admin@like68.vn", password = "admin123@", level = 4, balance = 10000000, role = "Admin" },
                    new { email = "user1@test.com", password = "User123!", level = 2, balance = 500000, role = "User" },
                    new { email = "user2@test.com", password = "User123!", level = 1, balance = 200000, role = "User" },
                    new { email = "user3@test.com", password = "User123!", level = 3, balance = 1000000, role = "User" },
                    new { email = "user4@test.com", password = "User123!", level = 1, balance = 300000, role = "User" },
                    new { email = "demo@like68.vn", password = "demo123@", level = 2, balance = 1000000, role = "Manager" }
                }
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = "Lỗi khi seed users", error = ex.Message });
        }
    }

    [HttpPost("fix-roles")]
    public async Task<IActionResult> FixRoles()
    {
        try
        {
            // Đảm bảo roles tồn tại
            await _dataSeeder.SeedRolesAsync();
            
            // Gán lại roles cho users
            await _dataSeeder.SeedUsersAsync();
            
            return Ok(new
            {
                message = "Roles đã được fix thành công!",
                note = "Đã gán lại roles cho tất cả users. Vui lòng login lại để thấy roles mới."
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = "Lỗi khi fix roles", error = ex.Message });
        }
    }
}
