using ECommerceProject.DTOs.Customer;

namespace ECommerceProject.Interfaces.Services;

public interface ICustomerService
{
    Task<IReadOnlyList<CustomerResponse>> GetAllCustomersAsync();

    Task<CustomerResponse> GetCustomerByIdAsync(string userId);

    Task<CustomerResponse> UpdateCustomerAsync(
        string userId,
        UpdateCustomerRequest request);

    Task DeleteCustomerAsync(
        string currentAdminId,
        string targetCustomerId);

    Task<CustomerResponse> GetMyAccountAsync(string authenticatedUserId);

    Task<CustomerResponse> UpdateMyAccountAsync(
        string authenticatedUserId,
        UpdateCustomerRequest request);

    Task DeleteMyAccountAsync(string authenticatedUserId);
}
