using ECommerceProject.DTOs.Cart;
using ECommerceProject.Interfaces.Repositories;
using ECommerceProject.Interfaces.Services;
using ECommerceProject.Models;

namespace ECommerceProject.Services;

public class CartService : ICartService
{
    private readonly ICartRepository _cartRepository;

    public CartService(ICartRepository cartRepository)
    {
        _cartRepository = cartRepository;
    }

    public async Task<CartResponse> AddItemAsync(string userId, AddCartItemRequest request)
    {
        ValidateUserId(userId);
        ArgumentNullException.ThrowIfNull(request);
        ValidateQuantity(request.Quantity);

        var product = await _cartRepository.GetProductForCartAsync(request.ProductId)
            ?? throw new KeyNotFoundException("Product not found.");

        ValidateProduct(product);
        ValidateStock(product, request.Quantity);

        var cart = await _cartRepository.GetByUserIdAsync(userId);
        if (cart is null)
        {
            cart = await _cartRepository.CreateAsync(new Cart
            {
                UserId = userId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            });
        }

        var item = cart.CartItems.SingleOrDefault(cartItem => cartItem.ProductId == request.ProductId);
        if (item is null)
        {
            item = new CartItem
            {
                Cart = cart,
                Product = product,
                ProductId = product.ProductId,
                Quantity = request.Quantity,
                AddedAt = DateTime.UtcNow
            };
            await _cartRepository.AddItemAsync(item);
        }
        else
        {
            var combinedQuantity = checked(item.Quantity + request.Quantity);
            ValidateStock(product, combinedQuantity);
            item.Quantity = combinedQuantity;
        }

        cart.UpdatedAt = DateTime.UtcNow;
        await _cartRepository.SaveChangesAsync();

        return await GetCartAsync(userId);
    }

    public async Task<CartResponse> GetCartAsync(string userId)
    {
        ValidateUserId(userId);

        var cart = await _cartRepository.GetByUserIdAsync(userId);
        return cart is null ? CreateEmptyCartResponse() : MapToResponse(cart);
    }

    public async Task<CartResponse> UpdateItemAsync(
        string userId,
        int cartItemId,
        UpdateCartItemRequest request)
    {
        ValidateUserId(userId);
        ValidateCartItemId(cartItemId);
        ArgumentNullException.ThrowIfNull(request);
        ValidateQuantity(request.Quantity);

        var item = await _cartRepository.GetItemByIdAsync(cartItemId, userId)
            ?? throw new KeyNotFoundException("Cart item not found.");

        var product = item.Product;
        ValidateStock(product, request.Quantity);

        item.Quantity = request.Quantity;
        item.Cart.UpdatedAt = DateTime.UtcNow;
        await _cartRepository.SaveChangesAsync();

        return await GetCartAsync(userId);
    }

    public async Task RemoveItemAsync(string userId, int cartItemId)
    {
        ValidateUserId(userId);
        ValidateCartItemId(cartItemId);

        var item = await _cartRepository.GetItemByIdAsync(cartItemId, userId)
            ?? throw new KeyNotFoundException("Cart item not found.");

        item.Cart.UpdatedAt = DateTime.UtcNow;
        _cartRepository.RemoveItem(item);
        await _cartRepository.SaveChangesAsync();
    }

    private static CartResponse MapToResponse(Cart cart)
    {
        var items = cart.CartItems
            .OrderBy(item => item.CartItemId)
            .Select(item => new CartItemResponse
            {
                CartItemId = item.CartItemId,
                ProductId = item.ProductId,
                ProductName = item.Product.ProductName,
                ProductCode = item.Product.ProductCode,
                SKU = item.Product.SKU,
                UnitPrice = item.Product.Price,
                Quantity = item.Quantity,
                ItemSubtotal = item.Product.Price * item.Quantity,
                AvailableStock = item.Product.Inventory?.QuantityAvailable ?? 0
            })
            .ToList();

        var subtotal = items.Sum(item => item.ItemSubtotal);

        return new CartResponse
        {
            CartId = cart.CartId,
            Items = items,
            TotalItemCount = items.Sum(item => item.Quantity),
            CartSubtotal = subtotal,
            CartTotal = subtotal
        };
    }

    private static CartResponse CreateEmptyCartResponse()
    {
        return new CartResponse
        {
            Items = [],
            TotalItemCount = 0,
            CartSubtotal = 0m,
            CartTotal = 0m
        };
    }

    private static void ValidateProduct(Product product)
    {
        if (!product.IsActive)
        {
            throw new InvalidOperationException("Product is inactive.");
        }

        if (!product.Category.IsActive)
        {
            throw new InvalidOperationException("Product category is inactive.");
        }

        if (product.Inventory is null)
        {
            throw new InvalidOperationException("Product inventory is unavailable.");
        }
    }

    private static void ValidateStock(Product product, int quantity)
    {
        if (product.Inventory is null || product.Inventory.QuantityAvailable < quantity)
        {
            throw new InvalidOperationException("Insufficient stock available.");
        }
    }

    private static void ValidateQuantity(int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentException("Quantity must be greater than zero.", nameof(quantity));
        }
    }

    private static void ValidateCartItemId(int cartItemId)
    {
        if (cartItemId <= 0)
        {
            throw new ArgumentException("Invalid cart item ID.", nameof(cartItemId));
        }
    }

    private static void ValidateUserId(string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new UnauthorizedAccessException("Authenticated user ID is unavailable.");
        }
    }
}
