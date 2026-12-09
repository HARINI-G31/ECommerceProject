using ECommerceProject.Data;
using ECommerceProject.Interfaces.Repositories;
using ECommerceProject.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerceProject.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly ApplicationDbContext _context;

    public CategoryRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    // -------------------- GET ALL CATEGORIES --------------------

    public async Task<List<Category>> GetAllAsync()
    {
        return await _context.Categories
            .AsNoTracking()
            .OrderBy(category => category.CategoryId)
            .ToListAsync();
    }

    // -------------------- GET CATEGORY BY ID --------------------

    public async Task<Category?> GetByIdAsync(int categoryId)
    {
        return await _context.Categories
            .FirstOrDefaultAsync(category => category.CategoryId == categoryId);
    }

    // -------------------- CREATE CATEGORY --------------------

    public async Task<Category> CreateAsync(Category category)
    {
        await _context.Categories.AddAsync(category);
        await _context.SaveChangesAsync();

        return category;
    }

    // -------------------- UPDATE CATEGORY --------------------

    public async Task<Category> UpdateAsync(Category category)
    {
        _context.Categories.Update(category);
        await _context.SaveChangesAsync();

        return category;
    }

    // -------------------- DELETE CATEGORY --------------------

    public async Task<bool> DeleteAsync(Category category)
    {
        _context.Categories.Remove(category);

        return await _context.SaveChangesAsync() > 0;
    }

    // -------------------- CHECK CATEGORY NAME --------------------

    public async Task<bool> ExistsByNameAsync(
        string categoryName,
        int? excludeCategoryId = null)
    {
        return await _context.Categories.AnyAsync(category =>
            category.CategoryName.ToLower() == categoryName.ToLower() &&
            (!excludeCategoryId.HasValue ||
             category.CategoryId != excludeCategoryId.Value));
    }

    // -------------------- CHECK ASSOCIATED PRODUCTS --------------------

    public async Task<bool> HasProductsAsync(int categoryId)
    {
        return await _context.Products
            .AnyAsync(product => product.CategoryId == categoryId);
    }
}