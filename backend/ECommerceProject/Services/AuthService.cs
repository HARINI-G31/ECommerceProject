using ECommerceProject.Data;
using ECommerceProject.DTOs.Auth;
using ECommerceProject.Interfaces.Services;
using ECommerceProject.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ECommerceProject.Services;

public class AuthService : IAuthService
{
    private const string CustomerRole = "Customer";
    private const string UserCodePrefix = "U";
    private const int StartingUserCode = 100;

    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ApplicationDbContext _context;
    private readonly IJwtTokenService _jwtTokenService;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        ApplicationDbContext context,
        IJwtTokenService jwtTokenService)
    {
        _userManager = userManager;
        _context = context;
        _jwtTokenService = jwtTokenService;
    }

    // -------------------- CUSTOMER REGISTRATION --------------------

    public async Task<RegisterResponse> RegisterAsync(RegisterRequest request)
    {
        var existingUser = await _userManager.FindByEmailAsync(request.Email);

        if (existingUser != null)
        {
            throw new InvalidOperationException(
                "An account with this email already exists.");
        }

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                System.Data.IsolationLevel.Serializable);

        // Generate the next sequential customer UserCode.
        var existingUserCodes = await _context.Users
            .Where(user => user.UserCode.StartsWith(UserCodePrefix))
            .Select(user => user.UserCode)
            .ToListAsync();

        var highestNumber = existingUserCodes
            .Select(code => int.TryParse(
                code.Substring(UserCodePrefix.Length),
                out var number) ? number : StartingUserCode)
            .DefaultIfEmpty(StartingUserCode)
            .Max();

        var nextUserCode = $"{UserCodePrefix}{highestNumber + 1}";

        var user = new ApplicationUser
        {
            UserCode = nextUserCode,
            Email = request.Email,
            UserName = request.Email
        };

        // Identity automatically hashes the password.
        var createResult = await _userManager.CreateAsync(
            user,
            request.Password);

        if (!createResult.Succeeded)
        {
            var errors = string.Join(
                " ",
                createResult.Errors.Select(error => error.Description));

            throw new InvalidOperationException(errors);
        }

        // Public registrations can only receive the Customer role.
        var roleResult = await _userManager.AddToRoleAsync(
            user,
            CustomerRole);

        if (!roleResult.Succeeded)
        {
            var errors = string.Join(
                " ",
                roleResult.Errors.Select(error => error.Description));

            throw new InvalidOperationException(errors);
        }

        await transaction.CommitAsync();

        return new RegisterResponse
        {
            UserCode = user.UserCode,
            Email = user.Email!,
            Role = CustomerRole,
            Message = "Registration successful."
        };
    }

    // -------------------- CUSTOMER / ADMIN LOGIN --------------------

    public async Task<LoginResponse?> LoginAsync(LoginRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);

        if (user == null)
        {
            return null;
        }

        var passwordValid = await _userManager.CheckPasswordAsync(
            user,
            request.Password);

        if (!passwordValid)
        {
            return null;
        }

        var roles = await _userManager.GetRolesAsync(user);

        if (roles.Count == 0)
        {
            return null;
        }

        var (token, expiresAt) = _jwtTokenService.GenerateToken(
            user,
            roles);

        return new LoginResponse
        {
            Token = token,
            UserId = user.Id,
            UserCode = user.UserCode,
            Email = user.Email!,
            Role = roles[0],
            ExpiresAt = expiresAt
        };
    }
}