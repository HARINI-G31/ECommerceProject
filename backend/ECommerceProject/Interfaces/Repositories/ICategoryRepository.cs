using ECommerceProject.Models;

namespace ECommerceProject.Interfaces.Repositories;

public interface ICategoryRepository
{
    Task<List<Category>> GetAllAsync();

    Task<Category?> GetByIdAsync(int categoryId);

    Task<Category> CreateAsync(Category category);

    Task<Category> UpdateAsync(Category category);

    Task<bool> DeleteAsync(Category category);

    Task<bool> ExistsByNameAsync(
        string categoryName,
        int? excludeCategoryId = null);

    Task<bool> HasProductsAsync(int categoryId);
}
