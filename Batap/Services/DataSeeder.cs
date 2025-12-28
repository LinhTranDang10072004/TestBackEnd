using Batap.Data;
using Batap.Models;
using Microsoft.AspNetCore.Identity;

namespace Batap.Services;

public class DataSeeder
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<User> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public DataSeeder(ApplicationDbContext context, UserManager<User> userManager, RoleManager<IdentityRole> roleManager)
    {
        _context = context;
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task SeedRolesAsync()
    {
        var roles = new[] { "Admin", "Manager" };

        foreach (var roleName in roles)
        {
            var roleExists = await _roleManager.RoleExistsAsync(roleName);
            if (!roleExists)
            {
                await _roleManager.CreateAsync(new IdentityRole(roleName));
            }
        }
    }

    public async Task SeedUsersAsync()
    {
        // Always create/update users
        // Format: (User, password, balance, level, totalDeposit, roles[])

        var users = new List<(User user, string password, decimal balance, int level, decimal totalDeposit, string[] roles)>
        {
            (new User
            {
                UserName = "admin@like68.vn",
                Email = "admin@like68.vn",
                FullName = "Admin Like68",
                PhoneNumber = "0901234567",
                Balance = 10000000,
                UserLevel = 4,
                TotalDeposit = 15000000,
                IsActive = true
            }, "admin123@", 10000000, 4, 15000000, new[] { "Admin" }),

            (new User
            {
                UserName = "user1@test.com",
                Email = "user1@test.com",
                FullName = "Nguyễn Văn A",
                PhoneNumber = "0912345678",
                Balance = 500000,
                UserLevel = 2,
                TotalDeposit = 2000000,
                IsActive = true
            }, "User123!", 500000, 2, 2000000, new string[0]),

            (new User
            {
                UserName = "user2@test.com",
                Email = "user2@test.com",
                FullName = "Trần Thị B",
                PhoneNumber = "0923456789",
                Balance = 200000,
                UserLevel = 1,
                TotalDeposit = 500000,
                IsActive = true
            }, "User123!", 200000, 1, 500000, new string[0]),

            (new User
            {
                UserName = "user3@test.com",
                Email = "user3@test.com",
                FullName = "Lê Văn C",
                PhoneNumber = "0934567890",
                Balance = 1000000,
                UserLevel = 3,
                TotalDeposit = 5000000,
                IsActive = true
            }, "User123!", 1000000, 3, 5000000, new string[0]),

            (new User
            {
                UserName = "user4@test.com",
                Email = "user4@test.com",
                FullName = "Phạm Thị D",
                PhoneNumber = "0945678901",
                Balance = 300000,
                UserLevel = 1,
                TotalDeposit = 300000,
                IsActive = true
            }, "User123!", 300000, 1, 300000, new string[0]),

            (new User
            {
                UserName = "demo@like68.vn",
                Email = "demo@like68.vn",
                FullName = "Tài khoản Demo",
                PhoneNumber = "0956789012",
                Balance = 1000000,
                UserLevel = 2,
                TotalDeposit = 1500000,
                IsActive = true
            }, "demo123@", 1000000, 2, 1500000, new[] { "Manager" })
        };

        foreach (var (user, password, balance, level, totalDeposit, roles) in users)
        {
            if (string.IsNullOrEmpty(user.Email)) continue;
            
            var existingUser = await _userManager.FindByEmailAsync(user.Email);
            if (existingUser == null)
            {
                // Create new user
                var result = await _userManager.CreateAsync(user, password);
                if (result.Succeeded)
                {
                    // Update balance and level after creation
                    user.Balance = balance;
                    user.UserLevel = level;
                    user.TotalDeposit = totalDeposit;
                    await _userManager.UpdateAsync(user);

                    // Assign roles
                    if (roles != null && roles.Length > 0)
                    {
                        var roleResult = await _userManager.AddToRolesAsync(user, roles);
                        if (!roleResult.Succeeded)
                        {
                            var errors = string.Join(", ", roleResult.Errors.Select(e => e.Description));
                            throw new Exception($"Failed to assign roles to {user.Email}: {errors}");
                        }
                    }
                }
                else
                {
                    // Log errors if creation fails
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    throw new Exception($"Failed to create user {user.Email}: {errors}");
                }
            }
            else
            {
                // User exists - always reset password to ensure it's correct
                existingUser.Balance = balance;
                existingUser.UserLevel = level;
                existingUser.TotalDeposit = totalDeposit;
                existingUser.IsActive = true;
                existingUser.FullName = user.FullName;
                existingUser.PhoneNumber = user.PhoneNumber;
                await _userManager.UpdateAsync(existingUser);
                
                // Always reset password for all users to ensure it matches
                var hasPassword = await _userManager.HasPasswordAsync(existingUser);
                if (hasPassword)
                {
                    // Remove existing password
                    var removeResult = await _userManager.RemovePasswordAsync(existingUser);
                    if (!removeResult.Succeeded)
                    {
                        // If remove fails, use reset token method
                        var token = await _userManager.GeneratePasswordResetTokenAsync(existingUser);
                        var resetResult = await _userManager.ResetPasswordAsync(existingUser, token, password);
                        if (!resetResult.Succeeded)
                        {
                            var errors = string.Join(", ", resetResult.Errors.Select(e => e.Description));
                            throw new Exception($"Failed to reset password for {user.Email}: {errors}");
                        }
                    }
                    else
                    {
                        // Add new password
                        var addResult = await _userManager.AddPasswordAsync(existingUser, password);
                        if (!addResult.Succeeded)
                        {
                            var errors = string.Join(", ", addResult.Errors.Select(e => e.Description));
                            throw new Exception($"Failed to set password for {user.Email}: {errors}");
                        }
                    }
                }
                else
                {
                    // User has no password, add it
                    var addResult = await _userManager.AddPasswordAsync(existingUser, password);
                    if (!addResult.Succeeded)
                    {
                        var errors = string.Join(", ", addResult.Errors.Select(e => e.Description));
                        throw new Exception($"Failed to add password for {user.Email}: {errors}");
                    }
                }

                // Update roles - remove all existing roles first, then add new ones
                var currentRoles = await _userManager.GetRolesAsync(existingUser);
                if (currentRoles.Any())
                {
                    await _userManager.RemoveFromRolesAsync(existingUser, currentRoles);
                }

                // Assign new roles
                if (roles != null && roles.Length > 0)
                {
                    var roleResult = await _userManager.AddToRolesAsync(existingUser, roles);
                    if (!roleResult.Succeeded)
                    {
                        var errors = string.Join(", ", roleResult.Errors.Select(e => e.Description));
                        throw new Exception($"Failed to assign roles to {user.Email}: {errors}");
                    }
                }
            }
        }
    }
}
