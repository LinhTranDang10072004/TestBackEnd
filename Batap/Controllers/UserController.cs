using Batap.Data;
using Batap.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Batap.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UserController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<User> _userManager;

    public UserController(ApplicationDbContext context, UserManager<User> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    [HttpGet("profile")]
    public async Task<IActionResult> GetProfile()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Unauthorized();

        // Calculate user level based on total deposit
        var newLevel = CalculateUserLevel(user.TotalDeposit);
        if (newLevel != user.UserLevel)
        {
            user.UserLevel = newLevel;
            await _userManager.UpdateAsync(user);
        }

        return Ok(new
        {
            id = user.Id,
            email = user.Email,
            fullName = user.FullName,
            phoneNumber = user.PhoneNumber,
            balance = user.Balance,
            userLevel = user.UserLevel,
            totalDeposit = user.TotalDeposit,
            createdAt = user.CreatedAt
        });
    }

    [HttpPut("profile")]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto dto)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Unauthorized();

        if (!string.IsNullOrEmpty(dto.FullName))
            user.FullName = dto.FullName;

        if (!string.IsNullOrEmpty(dto.PhoneNumber))
            user.PhoneNumber = dto.PhoneNumber;

        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
            return BadRequest(result.Errors);

        return Ok(new
        {
            id = user.Id,
            email = user.Email,
            fullName = user.FullName,
            phoneNumber = user.PhoneNumber
        });
    }

    [HttpGet("stats")]
    public async Task<IActionResult> GetStats()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Unauthorized();

        var totalOrders = await _context.Orders
            .CountAsync(o => o.UserId == user.Id);

        var completedOrders = await _context.Orders
            .CountAsync(o => o.UserId == user.Id && o.Status == "Completed");

        var totalSpent = await _context.Orders
            .Where(o => o.UserId == user.Id)
            .SumAsync(o => o.TotalPrice);

        return Ok(new
        {
            totalOrders,
            completedOrders,
            totalSpent,
            balance = user.Balance,
            userLevel = user.UserLevel
        });
    }

    private int CalculateUserLevel(decimal totalDeposit)
    {
        if (totalDeposit >= 10000000) return 4; // 10 triệu
        if (totalDeposit >= 3000000) return 3;  // 3 triệu
        if (totalDeposit >= 1000000) return 2;  // 1 triệu
        return 1; // Thường
    }
}

public class UpdateProfileDto
{
    public string? FullName { get; set; }
    public string? PhoneNumber { get; set; }
}

