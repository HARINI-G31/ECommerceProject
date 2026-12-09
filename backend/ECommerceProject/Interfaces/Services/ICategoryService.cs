using ECommerceProject.DTOs.Category;

namespace ECommerceProject.Interfaces.Services;

public interface ICategoryService
{
    Task<List<CategoryResponse>> GetAllAsync();

    Task<CategoryResponse?> GetByIdAsync(int categoryId);

    Task<CategoryResponse> CreateAsync(CreateCategoryRequest request);

    Task<CategoryResponse> UpdateAsync(
        int categoryId,
        UpdateCategoryRequest request);

    Task<bool> DeleteAsync(int categoryId);
}
