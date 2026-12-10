using ECommerceProject.DTOs.Cart;

namespace ECommerceProject.Interfaces.Services;

public interface ICartService
{
    Task<CartResponse> AddItemAsync(string userId, AddCartItemRequest request);

    Task<CartResponse> GetCartAsync(string userId);

    Task<CartResponse> UpdateItemAsync(string userId, int cartItemId, UpdateCartItemRequest request);

    Task RemoveItemAsync(string userId, int cartItemId);
}
