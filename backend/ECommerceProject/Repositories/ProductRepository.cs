
using ECommerceProject.Data;
using ECommerceProject.DTOs.Product;
using ECommerceProject.Interfaces.Repositories;
using ECommerceProject.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerceProject.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly ApplicationDbContext _context;

    public ProductRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Product>> GetAllAsync()
    {
        return await _context.Products
            .AsNoTracking()
            .Include(product => product.Category)
            .OrderBy(product => product.ProductId)
            .ToListAsync();
    }

    public async Task<Product?> GetByIdAsync(int productId)
    {
        return await _context.Products
            .Include(product => product.Category)
            .FirstOrDefaultAsync(product => product.ProductId == productId);
    }

    public async Task<Product> CreateAsync(Product product)
    {
        await _context.Products.AddAsync(product);
        await _context.SaveChangesAsync();

        // Reload the saved product with its Category navigation property.
        return await _context.Products
            .AsNoTracking()
            .Include(product => product.Category)
            .FirstAsync(product => product.ProductId == product.ProductId);
    }

    public async Task<Product> UpdateAsync(Product product)
    {
        _context.Products.Update(product);
        await _context.SaveChangesAsync();

        // Reload so the response contains the latest Category details.
        return await _context.Products
            .AsNoTracking()
            .Include(product => product.Category)
            .FirstAsync(savedProduct => savedProduct.ProductId == product.ProductId);
    }

    public async Task<bool> DeleteAsync(Product product)
    {
        _context.Products.Remove(product);

        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> ExistsByProductCodeAsync(
        string productCode,
        int? excludeProductId = null)
    {
        return await _context.Products.AnyAsync(product =>
            product.ProductCode.ToLower() == productCode.ToLower() &&
            (!excludeProductId.HasValue ||
             product.ProductId != excludeProductId.Value));
    }

    public async Task<bool> ExistsBySkuAsync(
        string sku,
        int? excludeProductId = null)
    {
        return await _context.Products.AnyAsync(product =>
            product.SKU.ToLower() == sku.ToLower() &&
            (!excludeProductId.HasValue ||
             product.ProductId != excludeProductId.Value));
    }

    public async Task<bool> CategoryExistsAsync(int categoryId)
    {
        return await _context.Categories
            .AnyAsync(category => category.CategoryId == categoryId);
    }

    public async Task<(List<Product> Products, int TotalRecords)> SearchAsync(
        ProductSearchRequest request)
    {
        var query = _context.Products
            .AsNoTracking()
            .Include(product => product.Category)
            .Include(product => product.Inventory)
            .Where(product => product.IsActive && product.Category.IsActive);

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var searchTerm = request.SearchTerm.Trim().ToLower();
            query = query.Where(product =>
                product.ProductName.ToLower().Contains(searchTerm) ||
                product.ProductCode.ToLower().Contains(searchTerm) ||
                product.SKU.ToLower().Contains(searchTerm));
        }

        if (request.CategoryId.HasValue)
        {
            query = query.Where(product => product.CategoryId == request.CategoryId.Value);
        }

        if (request.MinPrice.HasValue)
        {
            query = query.Where(product => product.Price >= request.MinPrice.Value);
        }

        if (request.MaxPrice.HasValue)
        {
            query = query.Where(product => product.Price <= request.MaxPrice.Value);
        }

        if (request.InStock.HasValue)
        {
            query = request.InStock.Value
                ? query.Where(product => product.Inventory.QuantityAvailable > 0)
                : query.Where(product => product.Inventory.QuantityAvailable <= 0);
        }

        var totalRecords = await query.CountAsync();

        var descending = string.Equals(
            request.SortOrder,
            "desc",
            StringComparison.OrdinalIgnoreCase);

        query = request.SortBy?.ToLowerInvariant() switch
        {
            "name" => descending
                ? query.OrderByDescending(product => product.ProductName)
                : query.OrderBy(product => product.ProductName),
            "price" => descending
                ? query.OrderByDescending(product => product.Price)
                : query.OrderBy(product => product.Price),
            _ => descending
                ? query.OrderByDescending(product => product.CreatedAt)
                : query.OrderBy(product => product.CreatedAt)
        };

        query = descending
            ? ((IOrderedQueryable<Product>)query).ThenByDescending(product => product.ProductId)
            : ((IOrderedQueryable<Product>)query).ThenBy(product => product.ProductId);

        var products = await query
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync();

        return (products, totalRecords);
    }
}
