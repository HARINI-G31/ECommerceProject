using ECommerceProject.DTOs.Cart;
using ECommerceProject.Interfaces.Repositories;
using ECommerceProject.Models;
using ECommerceProject.Services;
using Moq;

namespace ECommerceProject.UnitTests;

public sealed class CartServiceTests
{
    private readonly Mock<ICartRepository> _repository = new();
    private readonly CartService _service;

    public CartServiceTests()
    {
        _service = new CartService(_repository.Object);
    }

    [Fact]
    public async Task AddItemAsync_WithValidProduct_CreatesCartAndItem()
    {
        var product = CreateProduct(1, 10m, 5);
        var cart = new Cart { UserId = "customer-1", CartItems = [] };
        _repository.Setup(repository => repository.GetProductForCartAsync(1)).ReturnsAsync(product);
        _repository.Setup(repository => repository.GetByUserIdAsync("customer-1"))
            .ReturnsAsync((Cart?)null)
            .Callback(() => _repository.Setup(repository => repository.GetByUserIdAsync("customer-1"))
                .ReturnsAsync(cart));
        _repository.Setup(repository => repository.CreateAsync(It.IsAny<Cart>()))
            .ReturnsAsync((Cart created) => { cart.CartId = 4; return cart; });
        _repository.Setup(repository => repository.AddItemAsync(It.IsAny<CartItem>()))
            .Callback<CartItem>(item => cart.CartItems.Add(item));

        var result = await _service.AddItemAsync("customer-1", new AddCartItemRequest { ProductId = 1, Quantity = 2 });

        Assert.Equal(4, result.CartId);
        Assert.Single(cart.CartItems);
        Assert.Equal(2, cart.CartItems.Single().Quantity);
        _repository.Verify(repository => repository.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task AddItemAsync_WithSameProduct_UpdatesExistingQuantity()
    {
        var product = CreateProduct(1, 10m, 5);
        var item = new CartItem { CartItemId = 8, ProductId = 1, Product = product, Quantity = 2 };
        var cart = new Cart { CartId = 4, UserId = "customer-1", CartItems = [item] };
        item.Cart = cart;
        _repository.Setup(repository => repository.GetProductForCartAsync(1)).ReturnsAsync(product);
        _repository.Setup(repository => repository.GetByUserIdAsync("customer-1")).ReturnsAsync(cart);

        await _service.AddItemAsync("customer-1", new AddCartItemRequest { ProductId = 1, Quantity = 3 });

        Assert.Equal(5, item.Quantity);
        _repository.Verify(repository => repository.AddItemAsync(It.IsAny<CartItem>()), Times.Never);
    }

    [Fact]
    public async Task AddItemAsync_WithInvalidProduct_ThrowsNotFound()
    {
        _repository.Setup(repository => repository.GetProductForCartAsync(99)).ReturnsAsync((Product?)null);

        await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.AddItemAsync(
            "customer-1", new AddCartItemRequest { ProductId = 99, Quantity = 1 }));
    }

    [Fact]
    public async Task AddItemAsync_WithInactiveProduct_ThrowsConflict()
    {
        var product = CreateProduct(1, 10m, 5);
        product.IsActive = false;
        _repository.Setup(repository => repository.GetProductForCartAsync(1)).ReturnsAsync(product);

        await Assert.ThrowsAsync<InvalidOperationException>(() => _service.AddItemAsync(
            "customer-1", new AddCartItemRequest { ProductId = 1, Quantity = 1 }));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task AddItemAsync_WithInvalidQuantity_ThrowsBadRequest(int quantity)
    {
        await Assert.ThrowsAsync<ArgumentException>(() => _service.AddItemAsync(
            "customer-1", new AddCartItemRequest { ProductId = 1, Quantity = quantity }));
        _repository.Verify(repository => repository.GetProductForCartAsync(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task AddItemAsync_WhenStockIsInsufficient_ThrowsConflict()
    {
        var product = CreateProduct(1, 10m, 1);
        _repository.Setup(repository => repository.GetProductForCartAsync(1)).ReturnsAsync(product);

        await Assert.ThrowsAsync<InvalidOperationException>(() => _service.AddItemAsync(
            "customer-1", new AddCartItemRequest { ProductId = 1, Quantity = 2 }));
    }

    [Fact]
    public async Task GetCartAsync_CalculatesItemAndCartTotals()
    {
        var first = CreateProduct(1, 12.50m, 10);
        var second = CreateProduct(2, 3.25m, 10);
        var cart = new Cart
        {
            CartId = 2,
            UserId = "customer-1",
            CartItems =
            [
                new CartItem { CartItemId = 1, ProductId = 1, Product = first, Quantity = 2 },
                new CartItem { CartItemId = 2, ProductId = 2, Product = second, Quantity = 3 }
            ]
        };
        _repository.Setup(repository => repository.GetByUserIdAsync("customer-1")).ReturnsAsync(cart);

        var result = await _service.GetCartAsync("customer-1");

        Assert.Equal(5, result.TotalItemCount);
        Assert.Equal(34.75m, result.CartSubtotal);
        Assert.Equal(34.75m, result.CartTotal);
        Assert.Equal(25m, result.Items[0].ItemSubtotal);
    }

    [Fact]
    public async Task GetCartAsync_WithoutCart_ReturnsEmptyCart()
    {
        _repository.Setup(repository => repository.GetByUserIdAsync("customer-1"))
            .ReturnsAsync((Cart?)null);

        var result = await _service.GetCartAsync("customer-1");

        Assert.Equal(0, result.CartId);
        Assert.Empty(result.Items);
        Assert.Equal(0m, result.CartTotal);
    }

    [Fact]
    public async Task UpdateItemAsync_WithValidQuantity_UpdatesItem()
    {
        var product = CreateProduct(1, 10m, 5);
        var cart = new Cart { CartId = 1, UserId = "customer-1" };
        var item = new CartItem { CartItemId = 3, Cart = cart, Product = product, ProductId = 1, Quantity = 1 };
        _repository.Setup(repository => repository.GetItemByIdAsync(3, "customer-1")).ReturnsAsync(item);
        _repository.Setup(repository => repository.GetByUserIdAsync("customer-1"))
            .ReturnsAsync(new Cart { CartId = 1, UserId = "customer-1", CartItems = [item] });

        var result = await _service.UpdateItemAsync("customer-1", 3, new UpdateCartItemRequest { Quantity = 4 });

        Assert.Equal(4, item.Quantity);
        Assert.Equal(40m, result.CartTotal);
    }

    [Fact]
    public async Task UpdateItemAsync_WhenItemBelongsToAnotherCustomer_ThrowsNotFound()
    {
        _repository.Setup(repository => repository.GetItemByIdAsync(3, "customer-1"))
            .ReturnsAsync((CartItem?)null);

        await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.UpdateItemAsync(
            "customer-1", 3, new UpdateCartItemRequest { Quantity = 1 }));
    }

    [Fact]
    public async Task RemoveItemAsync_WithExistingItem_RemovesItem()
    {
        var cart = new Cart { CartId = 1, UserId = "customer-1" };
        var item = new CartItem { CartItemId = 3, Cart = cart };
        _repository.Setup(repository => repository.GetItemByIdAsync(3, "customer-1")).ReturnsAsync(item);

        await _service.RemoveItemAsync("customer-1", 3);

        _repository.Verify(repository => repository.RemoveItem(item), Times.Once);
        _repository.Verify(repository => repository.SaveChangesAsync(), Times.Once);
    }

    private static Product CreateProduct(int id, decimal price, int stock)
    {
        return new Product
        {
            ProductId = id,
            ProductCode = $"CODE-{id}",
            ProductName = $"Product {id}",
            SKU = $"SKU-{id}",
            Price = price,
            IsActive = true,
            Category = new Category { CategoryId = id, IsActive = true },
            Inventory = new Inventory { ProductId = id, QuantityAvailable = stock }
        };
    }
}
