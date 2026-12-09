using ECommerceProject.DTOs.Customer;
using ECommerceProject.Interfaces.Services;
using ECommerceProject.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ECommerceProject.Services;

public class CustomerService : ICustomerService
{
    private const string CustomerRole = "Customer";

    private readonly UserManager<ApplicationUser> _userManager;

    public CustomerService(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<IReadOnlyList<CustomerResponse>> GetAllCustomersAsync()
    {
        var customers = await _userManager.GetUsersInRoleAsync(CustomerRole);

        return customers
            .Select(ToResponse)
            .ToList();
    }

    public async Task<CustomerResponse> GetCustomerByIdAsync(string userId)
    {
        var user = await FindCustomerAsync(userId);
        return ToResponse(user);
    }

    public async Task<CustomerResponse> GetMyAccountAsync(string authenticatedUserId)
    {
        var user = await FindCustomerAsync(authenticatedUserId);
        return ToResponse(user);
    }

    public async Task<CustomerResponse> UpdateMyAccountAsync(
        string authenticatedUserId,
        UpdateCustomerRequest request)
    {
        var user = await FindCustomerAsync(authenticatedUserId);
        return await UpdateUserAsync(user, request);
    }

    public async Task<CustomerResponse> UpdateCustomerAsync(
        string userId,
        UpdateCustomerRequest request)
    {
        var user = await FindCustomerAsync(userId);
        return await UpdateUserAsync(user, request);
    }

    public async Task DeleteMyAccountAsync(string authenticatedUserId)
    {
        var user = await FindCustomerAsync(authenticatedUserId);
        await DeleteUserAsync(user);
    }

    public async Task DeleteCustomerAsync(
        string currentAdminId,
        string targetCustomerId)
    {
        if (string.Equals(currentAdminId, targetCustomerId, StringComparison.Ordinal))
        {
            throw new ArgumentException(
                "An Admin cannot delete their own account through customer management.");
        }

        var user = await FindCustomerAsync(targetCustomerId);
        await DeleteUserAsync(user);
    }

    private async Task<ApplicationUser> FindUserAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);

        if (user == null)
        {
            throw new KeyNotFoundException("Customer account not found.");
        }

        return user;
    }

    private async Task<ApplicationUser> FindCustomerAsync(string userId)
    {
        var user = await FindUserAsync(userId);

        if (!await _userManager.IsInRoleAsync(user, CustomerRole))
        {
            throw new KeyNotFoundException("Customer account not found.");
        }

        return user;
    }

    private async Task<CustomerResponse> UpdateUserAsync(
        ApplicationUser user,
        UpdateCustomerRequest request)
    {
        user.Email = request.Email;
        user.UserName = request.UserName;

        var result = await _userManager.UpdateAsync(user);
        EnsureSucceeded(result, "Unable to update the customer account.");

        return ToResponse(user);
    }

    private async Task DeleteUserAsync(ApplicationUser user)
    {
        IdentityResult result;

        try
        {
            result = await _userManager.DeleteAsync(user);
        }
        catch (DbUpdateException exception)
        {
            throw new InvalidOperationException(
                "The account cannot be deleted because it is referenced by existing records.",
                exception);
        }

        EnsureSucceeded(result, "Unable to delete the customer account.");
    }

    private static void EnsureSucceeded(IdentityResult result, string message)
    {
        if (!result.Succeeded)
        {
            var errors = string.Join(
                " ",
                result.Errors.Select(error => error.Description));

            throw new ArgumentException($"{message} {errors}");
        }
    }

    private static CustomerResponse ToResponse(ApplicationUser user)
    {
        return new CustomerResponse
        {
            UserId = user.Id,
            UserCode = user.UserCode,
            UserName = user.UserName ?? string.Empty,
            Email = user.Email ?? string.Empty
        };
    }
}
