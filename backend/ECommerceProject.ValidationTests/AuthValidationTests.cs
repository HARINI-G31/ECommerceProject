using System.ComponentModel.DataAnnotations;
using ECommerceProject.DTOs.Auth;

namespace ECommerceProject.ValidationTests;

public sealed class AuthValidationTests
{
    [Fact]
    public void RegisterRequest_WithValidValues_IsValid()
    {
        var request = new RegisterRequest
        {
            Email = "valid@example.com",
            Password = "Password123!",
            ConfirmPassword = "Password123!"
        };

        Assert.Empty(Validate(request));
    }

    [Fact]
    public void RegisterRequest_WithMissingRequiredFields_IsInvalid()
    {
        var errors = Validate(new RegisterRequest());

        Assert.Contains(errors, error => error.MemberNames.Contains(nameof(RegisterRequest.Email)));
        Assert.Contains(errors, error => error.MemberNames.Contains(nameof(RegisterRequest.Password)));
        Assert.Contains(errors, error => error.MemberNames.Contains(nameof(RegisterRequest.ConfirmPassword)));
    }

    [Fact]
    public void RegisterRequest_WithInvalidEmail_IsInvalid()
    {
        var request = new RegisterRequest
        {
            Email = "not-an-email",
            Password = "Password123!",
            ConfirmPassword = "Password123!"
        };

        Assert.Contains(Validate(request), error =>
            error.MemberNames.Contains(nameof(RegisterRequest.Email)));
    }

    [Fact]
    public void RegisterRequest_WithMismatchedPasswords_IsInvalid()
    {
        var request = new RegisterRequest
        {
            Email = "valid@example.com",
            Password = "Password123!",
            ConfirmPassword = "Different123!"
        };

        Assert.Contains(Validate(request), error =>
            error.MemberNames.Contains(nameof(RegisterRequest.ConfirmPassword)));
    }

    [Fact]
    public void LoginRequest_WithValidValues_IsValid()
    {
        var request = new LoginRequest
        {
            Email = "valid@example.com",
            Password = "Password123!"
        };

        Assert.Empty(Validate(request));
    }

    [Fact]
    public void LoginRequest_WithMissingEmailOrPassword_IsInvalid()
    {
        var errors = Validate(new LoginRequest());

        Assert.Contains(errors, error => error.MemberNames.Contains(nameof(LoginRequest.Email)));
        Assert.Contains(errors, error => error.MemberNames.Contains(nameof(LoginRequest.Password)));
    }

    [Fact]
    public void LoginRequest_WithInvalidEmail_IsInvalid()
    {
        var request = new LoginRequest
        {
            Email = "not-an-email",
            Password = "Password123!"
        };

        Assert.Contains(Validate(request), error =>
            error.MemberNames.Contains(nameof(LoginRequest.Email)));
    }

    private static List<ValidationResult> Validate(object instance)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(
            instance,
            new ValidationContext(instance),
            results,
            validateAllProperties: true);
        return results;
    }
}
