using ECommerceProject.DTOs.Product;
using ECommerceProject.Models;

namespace ECommerceProject.Interfaces.Repositories;

public interface IProductRepository
{
    Task<List<Product>> GetAllAsync();

    Task<Product?> GetByIdAsync(int productId);

    Task<Product> CreateAsync(Product product);

    Task<Product> UpdateAsync(Product product);

    Task<bool> DeleteAsync(Product product);

    Task<bool> ExistsByProductCodeAsync(
        string productCode,
        int? excludeProductId = null);

    Task<bool> ExistsBySkuAsync(
        string sku,
        int? excludeProductId = null);

    Task<bool> CategoryExistsAsync(int categoryId);

    Task<(List<Product> Products, int TotalRecords)> SearchAsync(
        ProductSearchRequest request);
}
