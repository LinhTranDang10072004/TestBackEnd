using Microsoft.AspNetCore.Authorization;

namespace Batap.Attributes;

public class AuthorizeAdminOrManagerAttribute : AuthorizeAttribute
{
    public AuthorizeAdminOrManagerAttribute()
    {
        Roles = "Admin,Manager";
    }
}


