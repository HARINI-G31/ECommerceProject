using ECommerceProject.DTOs.Product;
using ECommerceProject.Interfaces.Repositories;
using ECommerceProject.Interfaces.Services;
using ECommerceProject.Models;

namespace ECommerceProject.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;

    public ProductService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<List<ProductResponse>> GetAllAsync()
    {
        var products = await _productRepository.GetAllAsync();

        return products.Select(MapToResponse).ToList();
    }

    public async Task<ProductResponse?> GetByIdAsync(int productId)
    {
        ValidateProductId(productId);

        var product = await _productRepository.GetByIdAsync(productId);

        return product is null ? null : MapToResponse(product);
    }

    public async Task<ProductResponse> CreateAsync(CreateProductRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        var productCode = request.ProductCode.Trim();
        var sku = request.SKU.Trim();
        var productName = request.ProductName.Trim();
        var description = request.Description.Trim();

        ValidatePrice(request.Price);
        await EnsureCategoryExistsAsync(request.CategoryId);

        if (await _productRepository.ExistsByProductCodeAsync(productCode))
        {
            throw new InvalidOperationException(
                "A product with this product code already exists.");
        }

        if (await _productRepository.ExistsBySkuAsync(sku))
        {
            throw new InvalidOperationException(
                "A product with this SKU already exists.");
        }

        var product = new Product
        {
            ProductCode = productCode,
            CategoryId = request.CategoryId,
            ProductName = productName,
            SKU = sku,
            Description = description,
            Price = request.Price,
            IsActive = request.IsActive,
            CreatedAt = DateTime.UtcNow
        };

        var createdProduct = await _productRepository.CreateAsync(product);

        return MapToResponse(createdProduct);
    }

    public async Task<ProductResponse> UpdateAsync(
        int productId,
        UpdateProductRequest request)
    {
        ValidateProductId(productId);
        ArgumentNullException.ThrowIfNull(request);

        var product = await _productRepository.GetByIdAsync(productId);

        if (product is null)
        {
            throw new KeyNotFoundException("Product not found.");
        }

        var productCode = request.ProductCode.Trim();
        var sku = request.SKU.Trim();
        var productName = request.ProductName.Trim();
        var description = request.Description.Trim();

        ValidatePrice(request.Price);
        await EnsureCategoryExistsAsync(request.CategoryId);

        if (await _productRepository.ExistsByProductCodeAsync(productCode, productId))
        {
            throw new InvalidOperationException(
                "A product with this product code already exists.");
        }

        if (await _productRepository.ExistsBySkuAsync(sku, productId))
        {
            throw new InvalidOperationException(
                "A product with this SKU already exists.");
        }

        product.ProductCode = productCode;
        product.CategoryId = request.CategoryId;
        product.ProductName = productName;
        product.SKU = sku;
        product.Description = description;
        product.Price = request.Price;
        product.IsActive = request.IsActive;
        product.UpdatedAt = DateTime.UtcNow;

        var updatedProduct = await _productRepository.UpdateAsync(product);

        return MapToResponse(updatedProduct);
    }

    public async Task<bool> DeleteAsync(int productId)
    {
        ValidateProductId(productId);

        var product = await _productRepository.GetByIdAsync(productId);

        if (product is null)
        {
            throw new KeyNotFoundException("Product not found.");
        }

        return await _productRepository.DeleteAsync(product);
    }

    private async Task EnsureCategoryExistsAsync(int categoryId)
    {
        if (categoryId <= 0)
        {
            throw new ArgumentException("Invalid category ID.", nameof(categoryId));
        }

        if (!await _productRepository.CategoryExistsAsync(categoryId))
        {
            throw new KeyNotFoundException("Category not found.");
        }
    }

    private static void ValidateProductId(int productId)
    {
        if (productId <= 0)
        {
            throw new ArgumentException("Invalid product ID.", nameof(productId));
        }
    }

    private static void ValidatePrice(decimal price)
    {
        if (price <= 0)
        {
            throw new ArgumentException("Product price must be greater than zero.", nameof(price));
        }
    }

    private static ProductResponse MapToResponse(Product product)
    {
        return new ProductResponse
        {
            ProductId = product.ProductId,
            ProductCode = product.ProductCode,
            CategoryId = product.CategoryId,
            CategoryName = product.Category?.CategoryName ?? string.Empty,
            ProductName = product.ProductName,
            SKU = product.SKU,
            Description = product.Description,
            Price = product.Price,
            IsActive = product.IsActive,
            CreatedAt = product.CreatedAt,
            UpdatedAt = product.UpdatedAt
        };
    }
}
