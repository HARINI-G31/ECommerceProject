
using Microsoft.AspNetCore.Identity;

namespace ECommerceProject.Models;

public class ApplicationUser : IdentityUser
{
    public string UserCode { get; set; } = string.Empty;
}
