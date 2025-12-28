using System.ComponentModel.DataAnnotations;

namespace Batap.Models.DTOs;

public class LoginDto
{
    private string _email = string.Empty;
    private string _password = string.Empty;

    [Required(ErrorMessage = "Email là bắt buộc")]
    [EmailAddress(ErrorMessage = "Email không hợp lệ")]
    public string Email 
    { 
        get => _email; 
        set => _email = value?.Trim() ?? string.Empty; 
    }
    
    [Required(ErrorMessage = "Mật khẩu là bắt buộc")]
    public string Password 
    { 
        get => _password; 
        set => _password = value ?? string.Empty; 
    }
}

