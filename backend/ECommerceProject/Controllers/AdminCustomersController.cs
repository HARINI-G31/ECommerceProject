using System.Security.Claims;
using ECommerceProject.DTOs.Customer;
using ECommerceProject.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceProject.Controllers;

[ApiController]
[Route("api/Admin/Customers")]
[Authorize(Roles = "Admin")]
public class AdminCustomersController : ControllerBase
{
    private readonly ICustomerService _customerService;

    public AdminCustomersController(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllCustomers()
    {
        return Ok(await _customerService.GetAllCustomersAsync());
    }

    [HttpGet("{userId}")]
    public async Task<IActionResult> GetCustomerById(string userId)
    {
        return Ok(await _customerService.GetCustomerByIdAsync(userId));
    }

    [HttpPut("{userId}")]
    public async Task<IActionResult> UpdateCustomer(
        string userId,
        [FromBody] UpdateCustomerRequest request)
    {
        return Ok(await _customerService.UpdateCustomerAsync(userId, request));
    }

    [HttpDelete("{userId}")]
    public async Task<IActionResult> DeleteCustomer(string userId)
    {
        var currentAdminId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(currentAdminId))
        {
            return Unauthorized();
        }

        await _customerService.DeleteCustomerAsync(currentAdminId, userId);
        return NoContent();
    }
}
