using System.Security.Claims;
using ECommerceProject.DTOs.Cart;
using ECommerceProject.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceProject.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Customer")]
public class CartController : ControllerBase
{
    private readonly ICartService _cartService;

    public CartController(ICartService cartService)
    {
        _cartService = cartService;
    }

    [HttpPost("items")]
    public async Task<IActionResult> AddItem([FromBody] AddCartItemRequest request)
    {
        var response = await _cartService.AddItemAsync(GetAuthenticatedUserId(), request);
        return Ok(response);
    }

    [HttpGet]
    public async Task<IActionResult> GetCart()
    {
        var response = await _cartService.GetCartAsync(GetAuthenticatedUserId());
        return Ok(response);
    }

    [HttpPut("items/{cartItemId:int}")]
    public async Task<IActionResult> UpdateItem(
        int cartItemId,
        [FromBody] UpdateCartItemRequest request)
    {
        var response = await _cartService.UpdateItemAsync(
            GetAuthenticatedUserId(),
            cartItemId,
            request);
        return Ok(response);
    }

    [HttpDelete("items/{cartItemId:int}")]
    public async Task<IActionResult> RemoveItem(int cartItemId)
    {
        await _cartService.RemoveItemAsync(GetAuthenticatedUserId(), cartItemId);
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
