
using ECommerceProject.DTOs.Category;
using ECommerceProject.Interfaces.Repositories;
using ECommerceProject.Interfaces.Services;
using ECommerceProject.Models;

namespace ECommerceProject.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;

    public CategoryService(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    // -------------------- GET ALL CATEGORIES --------------------

    public async Task<List<CategoryResponse>> GetAllAsync()
    {
        var categories = await _categoryRepository.GetAllAsync();

        return categories.Select(category => new CategoryResponse
        {
            CategoryId = category.CategoryId,
            CategoryName = category.CategoryName,
            Description = category.Description,
            IsActive = category.IsActive,
            CreatedAt = category.CreatedAt
        }).ToList();
    }

    // -------------------- GET CATEGORY BY ID --------------------

    public async Task<CategoryResponse?> GetByIdAsync(int categoryId)
    {
        if (categoryId <= 0)
        {
            throw new ArgumentException("Invalid category ID.");
        }

        var category = await _categoryRepository.GetByIdAsync(categoryId);

        if (category == null)
        {
            return null;
        }

        return new CategoryResponse
        {
            CategoryId = category.CategoryId,
            CategoryName = category.CategoryName,
            Description = category.Description,
            IsActive = category.IsActive,
            CreatedAt = category.CreatedAt
        };
    }

    // -------------------- CREATE CATEGORY --------------------

    public async Task<CategoryResponse> CreateAsync(
        CreateCategoryRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        var categoryName = request.CategoryName.Trim();

        if (await _categoryRepository.ExistsByNameAsync(categoryName))
        {
            throw new InvalidOperationException(
                "A category with this name already exists.");
        }

        var category = new Category
        {
            CategoryName = categoryName,
            Description = request.Description.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        var createdCategory =
            await _categoryRepository.CreateAsync(category);

        return new CategoryResponse
        {
            CategoryId = createdCategory.CategoryId,
            CategoryName = createdCategory.CategoryName,
            Description = createdCategory.Description,
            IsActive = createdCategory.IsActive,
            CreatedAt = createdCategory.CreatedAt
        };
    }

    // -------------------- UPDATE CATEGORY --------------------

    public async Task<CategoryResponse> UpdateAsync(
        int categoryId,
        UpdateCategoryRequest request)
    {
        if (categoryId <= 0)
        {
            throw new ArgumentException("Invalid category ID.");
        }

        ArgumentNullException.ThrowIfNull(request);

        var category = await _categoryRepository.GetByIdAsync(categoryId);

        if (category == null)
        {
            throw new KeyNotFoundException("Category not found.");
        }

        var categoryName = request.CategoryName.Trim();

        if (await _categoryRepository.ExistsByNameAsync(
            categoryName, categoryId))
        {
            throw new InvalidOperationException(
                "A category with this name already exists.");
        }

        category.CategoryName = categoryName;
        category.Description = request.Description.Trim();
        category.IsActive = request.IsActive;

        var updatedCategory =
            await _categoryRepository.UpdateAsync(category);

        return new CategoryResponse
        {
            CategoryId = updatedCategory.CategoryId,
            CategoryName = updatedCategory.CategoryName,
            Description = updatedCategory.Description,
            IsActive = updatedCategory.IsActive,
            CreatedAt = updatedCategory.CreatedAt
        };
    }

    // -------------------- DELETE CATEGORY --------------------

    public async Task<bool> DeleteAsync(int categoryId)
    {
        if (categoryId <= 0)
        {
            throw new ArgumentException("Invalid category ID.");
        }

        var category = await _categoryRepository.GetByIdAsync(categoryId);

        if (category == null)
        {
            throw new KeyNotFoundException("Category not found.");
        }

        if (await _categoryRepository.HasProductsAsync(categoryId))
        {
            throw new InvalidOperationException(
                "Cannot delete this category because products are associated with it.");
        }

        return await _categoryRepository.DeleteAsync(category);
    }
}
