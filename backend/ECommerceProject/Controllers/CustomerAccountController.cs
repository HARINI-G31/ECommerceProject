using System.Security.Claims;
using ECommerceProject.DTOs.Customer;
using ECommerceProject.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceProject.Controllers;

[ApiController]
[Route("api/CustomerAccount")]
[Authorize(Roles = "Customer")]
public class CustomerAccountController : ControllerBase
{
    private readonly ICustomerService _customerService;

    public CustomerAccountController(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    [HttpGet("me")]
    public async Task<IActionResult> GetMyAccount()
    {
        var userId = GetAuthenticatedUserId();
        return Ok(await _customerService.GetMyAccountAsync(userId));
    }

    [HttpPut("me")]
    public async Task<IActionResult> UpdateMyAccount(
        [FromBody] UpdateCustomerRequest request)
    {
        var userId = GetAuthenticatedUserId();
        return Ok(await _customerService.UpdateMyAccountAsync(userId, request));
    }

    [HttpDelete("me")]
    public async Task<IActionResult> DeleteMyAccount()
    {
        var userId = GetAuthenticatedUserId();
        await _customerService.DeleteMyAccountAsync(userId);
        return NoContent();
    }

    private string GetAuthenticatedUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new UnauthorizedAccessException(
                "Authenticated user ID is unavailable.");
        }

        return userId;
    }
}
