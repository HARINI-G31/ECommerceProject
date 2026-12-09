
using ECommerceProject.Data;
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
}
