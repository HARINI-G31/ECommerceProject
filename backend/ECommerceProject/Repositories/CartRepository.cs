using ECommerceProject.Data;
using ECommerceProject.Interfaces.Repositories;
using ECommerceProject.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerceProject.Repositories;

public class CartRepository : ICartRepository
{
    private readonly ApplicationDbContext _context;

    public CartRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public Task<Cart?> GetByUserIdAsync(string userId)
    {
        return _context.Carts
            .Include(cart => cart.CartItems)
                .ThenInclude(item => item.Product)
                    .ThenInclude(product => product.Category)
            .Include(cart => cart.CartItems)
                .ThenInclude(item => item.Product)
                    .ThenInclude(product => product.Inventory)
            .SingleOrDefaultAsync(cart => cart.UserId == userId);
    }

    public Task<Cart?> GetByIdWithItemsAsync(int cartId, string userId)
    {
        return _context.Carts
            .Include(cart => cart.CartItems)
                .ThenInclude(item => item.Product)
                    .ThenInclude(product => product.Category)
            .Include(cart => cart.CartItems)
                .ThenInclude(item => item.Product)
                    .ThenInclude(product => product.Inventory)
            .SingleOrDefaultAsync(cart => cart.CartId == cartId && cart.UserId == userId);
    }

    public Task<CartItem?> GetItemByIdAsync(int cartItemId, string userId)
    {
        return _context.CartItems
            .Include(item => item.Cart)
            .Include(item => item.Product)
                .ThenInclude(product => product.Inventory)
            .SingleOrDefaultAsync(item => item.CartItemId == cartItemId && item.Cart.UserId == userId);
    }

    public Task<Product?> GetProductForCartAsync(int productId)
    {
        return _context.Products
            .Include(product => product.Category)
            .Include(product => product.Inventory)
            .SingleOrDefaultAsync(product => product.ProductId == productId);
    }

    public async Task<Cart> CreateAsync(Cart cart)
    {
        await _context.Carts.AddAsync(cart);
        return cart;
    }

    public async Task AddItemAsync(CartItem item)
    {
        await _context.CartItems.AddAsync(item);
    }

    public Task SaveChangesAsync()
    {
        return _context.SaveChangesAsync();
    }

    public void RemoveItem(CartItem item)
    {
        _context.CartItems.Remove(item);
    }
}
