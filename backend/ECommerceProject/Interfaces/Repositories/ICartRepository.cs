using ECommerceProject.Models;

namespace ECommerceProject.Interfaces.Repositories;

public interface ICartRepository
{
    Task<Cart?> GetByUserIdAsync(string userId);

    Task<Cart?> GetByIdWithItemsAsync(int cartId, string userId);

    Task<CartItem?> GetItemByIdAsync(int cartItemId, string userId);

    Task<Product?> GetProductForCartAsync(int productId);

    Task<Cart> CreateAsync(Cart cart);

    Task AddItemAsync(CartItem item);

    Task SaveChangesAsync();

    void RemoveItem(CartItem item);
}
