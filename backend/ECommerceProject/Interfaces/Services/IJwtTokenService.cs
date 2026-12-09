using ECommerceProject.Models;

namespace ECommerceProject.Interfaces.Services;

public interface IJwtTokenService
{
    (string Token, DateTime ExpiresAt) GenerateToken(
        ApplicationUser user,
        IList<string> roles);
}
