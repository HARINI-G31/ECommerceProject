using ECommerceProject.DTOs.Product;

namespace ECommerceProject.Interfaces;

public interface IProductService
{
    Task<List<ProductResponse>> GetAllAsync();

    Task<ProductResponse?> GetByIdAsync(int productId);

    Task<ProductResponse> CreateAsync(CreateProductRequest request);

    Task<ProductResponse> UpdateAsync(
        int productId,
        UpdateProductRequest request);

    Task<bool> DeleteAsync(int productId);
}
