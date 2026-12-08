
using System.ComponentModel.DataAnnotations;
using ECommerceProject.DTOs.Category;
using ECommerceProject.DTOs.Product;
using Xunit;

namespace ECommerceProject.ValidationTests;

public class CategoryProductDtoValidationTests
{
    // -------------------- Validation Helper --------------------

    private static List<ValidationResult> Validate<T>(T model)
    {
        var results = new List<ValidationResult>();

        var context = new ValidationContext(model!);

        Validator.TryValidateObject(
            model!,
            context,
            results,
            validateAllProperties: true);

        return results;
    }

    private static void AssertValid<T>(T model)
    {
        var results = Validate(model);

        Assert.Empty(results);
    }

    private static void AssertInvalid<T>(T model, string propertyName)
    {
        var results = Validate(model);

        Assert.Contains(results, result =>
            result.MemberNames.Contains(propertyName));
    }

    // -------------------- Category DTO Tests --------------------

    [Fact]
    public void CreateCategoryRequest_WithValidData_PassesValidation()
    {
        var request = new CreateCategoryRequest
        {
            CategoryName = "Electronics",
            Description = "Electronic products"
        };

        AssertValid(request);
    }

    [Theory]
    [InlineData(nameof(CreateCategoryRequest.CategoryName))]
    [InlineData(nameof(CreateCategoryRequest.Description))]
    public void CreateCategoryRequest_WithMissingRequiredField_FailsValidation(
        string propertyName)
    {
        var request = new CreateCategoryRequest();

        if (propertyName == nameof(CreateCategoryRequest.CategoryName))
            request.CategoryName = null!;

        if (propertyName == nameof(CreateCategoryRequest.Description))
            request.Description = null!;

        AssertInvalid(request, propertyName);
    }

    [Theory]
    [InlineData(nameof(CreateCategoryRequest.CategoryName), 301)]
    [InlineData(nameof(CreateCategoryRequest.Description), 2001)]
    public void CreateCategoryRequest_WithExceedingLength_FailsValidation(
        string propertyName,
        int length)
    {
        var request = new CreateCategoryRequest();

        if (propertyName == nameof(CreateCategoryRequest.CategoryName))
            request.CategoryName = new string('A', length);

        if (propertyName == nameof(CreateCategoryRequest.Description))
            request.Description = new string('A', length);

        AssertInvalid(request, propertyName);
    }

    [Fact]
    public void UpdateCategoryRequest_WithValidData_PassesValidation()
    {
        var request = new UpdateCategoryRequest
        {
            CategoryName = "Electronics",
            Description = "Electronic products",
            IsActive = true
        };

        AssertValid(request);
    }

    [Theory]
    [InlineData(nameof(UpdateCategoryRequest.CategoryName))]
    [InlineData(nameof(UpdateCategoryRequest.Description))]
    public void UpdateCategoryRequest_WithMissingRequiredField_FailsValidation(
        string propertyName)
    {
        var request = new UpdateCategoryRequest();

        if (propertyName == nameof(UpdateCategoryRequest.CategoryName))
            request.CategoryName = null!;

        if (propertyName == nameof(UpdateCategoryRequest.Description))
            request.Description = null!;

        AssertInvalid(request, propertyName);
    }

    [Theory]
    [InlineData(nameof(UpdateCategoryRequest.CategoryName), 301)]
    [InlineData(nameof(UpdateCategoryRequest.Description), 2001)]
    public void UpdateCategoryRequest_WithExceedingLength_FailsValidation(
        string propertyName,
        int length)
    {
        var request = new UpdateCategoryRequest();

        if (propertyName == nameof(UpdateCategoryRequest.CategoryName))
            request.CategoryName = new string('A', length);

        if (propertyName == nameof(UpdateCategoryRequest.Description))
            request.Description = new string('A', length);

        AssertInvalid(request, propertyName);
    }

    // -------------------- Product DTO Tests --------------------

    [Fact]
    public void CreateProductRequest_WithValidData_PassesValidation()
    {
        var request = new CreateProductRequest
        {
            ProductCode = "P101",
            CategoryId = 1,
            ProductName = "Wireless Mouse",
            SKU = "ELEC-MOU-001",
            Description = "Wireless optical mouse",
            Price = 599.00m,
            IsActive = true
        };

        AssertValid(request);
    }

    [Theory]
    [InlineData(nameof(CreateProductRequest.ProductCode))]
    [InlineData(nameof(CreateProductRequest.ProductName))]
    [InlineData(nameof(CreateProductRequest.SKU))]
    [InlineData(nameof(CreateProductRequest.Description))]
    public void CreateProductRequest_WithMissingRequiredField_FailsValidation(
        string propertyName)
    {
        var request = new CreateProductRequest();

        if (propertyName == nameof(CreateProductRequest.ProductCode))
            request.ProductCode = null!;

        if (propertyName == nameof(CreateProductRequest.ProductName))
            request.ProductName = null!;

        if (propertyName == nameof(CreateProductRequest.SKU))
            request.SKU = null!;

        if (propertyName == nameof(CreateProductRequest.Description))
            request.Description = null!;

        AssertInvalid(request, propertyName);
    }

    [Theory]
    [InlineData(nameof(CreateProductRequest.ProductCode), 101)]
    [InlineData(nameof(CreateProductRequest.ProductName), 401)]
    [InlineData(nameof(CreateProductRequest.SKU), 201)]
    [InlineData(nameof(CreateProductRequest.Description), 4001)]
    public void CreateProductRequest_WithExceedingLength_FailsValidation(
        string propertyName,
        int length)
    {
        var request = new CreateProductRequest();

        if (propertyName == nameof(CreateProductRequest.ProductCode))
            request.ProductCode = new string('A', length);

        if (propertyName == nameof(CreateProductRequest.ProductName))
            request.ProductName = new string('A', length);

        if (propertyName == nameof(CreateProductRequest.SKU))
            request.SKU = new string('A', length);

        if (propertyName == nameof(CreateProductRequest.Description))
            request.Description = new string('A', length);

        AssertInvalid(request, propertyName);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void CreateProductRequest_WithInvalidCategoryId_FailsValidation(
        int categoryId)
    {
        var request = new CreateProductRequest
        {
            ProductCode = "P101",
            CategoryId = categoryId,
            ProductName = "Wireless Mouse",
            SKU = "ELEC-MOU-001",
            Description = "Wireless optical mouse",
            Price = 599.00m
        };

        AssertInvalid(request, nameof(request.CategoryId));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    public void CreateProductRequest_WithInvalidPrice_FailsValidation(
        decimal price)
    {
        var request = new CreateProductRequest
        {
            ProductCode = "P101",
            CategoryId = 1,
            ProductName = "Wireless Mouse",
            SKU = "ELEC-MOU-001",
            Description = "Wireless optical mouse",
            Price = price
        };

        AssertInvalid(request, nameof(request.Price));
    }

    [Fact]
    public void UpdateProductRequest_WithValidData_PassesValidation()
    {
        var request = new UpdateProductRequest
        {
            ProductCode = "P101",
            CategoryId = 1,
            ProductName = "Wireless Mouse",
            SKU = "ELEC-MOU-001",
            Description = "Wireless optical mouse",
            Price = 599.00m,
            IsActive = true
        };

        AssertValid(request);
    }

    [Theory]
    [InlineData(nameof(UpdateProductRequest.ProductCode))]
    [InlineData(nameof(UpdateProductRequest.ProductName))]
    [InlineData(nameof(UpdateProductRequest.SKU))]
    [InlineData(nameof(UpdateProductRequest.Description))]
    public void UpdateProductRequest_WithMissingRequiredField_FailsValidation(
        string propertyName)
    {
        var request = new UpdateProductRequest();

        if (propertyName == nameof(UpdateProductRequest.ProductCode))
            request.ProductCode = null!;

        if (propertyName == nameof(UpdateProductRequest.ProductName))
            request.ProductName = null!;

        if (propertyName == nameof(UpdateProductRequest.SKU))
            request.SKU = null!;

        if (propertyName == nameof(UpdateProductRequest.Description))
            request.Description = null!;

        AssertInvalid(request, propertyName);
    }

    [Theory]
    [InlineData(nameof(UpdateProductRequest.ProductCode), 101)]
    [InlineData(nameof(UpdateProductRequest.ProductName), 401)]
    [InlineData(nameof(UpdateProductRequest.SKU), 201)]
    [InlineData(nameof(UpdateProductRequest.Description), 4001)]
    public void UpdateProductRequest_WithExceedingLength_FailsValidation(
        string propertyName,
        int length)
    {
        var request = new UpdateProductRequest();

        if (propertyName == nameof(UpdateProductRequest.ProductCode))
            request.ProductCode = new string('A', length);

        if (propertyName == nameof(UpdateProductRequest.ProductName))
            request.ProductName = new string('A', length);

        if (propertyName == nameof(UpdateProductRequest.SKU))
            request.SKU = new string('A', length);

        if (propertyName == nameof(UpdateProductRequest.Description))
            request.Description = new string('A', length);

        AssertInvalid(request, propertyName);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void UpdateProductRequest_WithInvalidCategoryId_FailsValidation(
        int categoryId)
    {
        var request = new UpdateProductRequest
        {
            ProductCode = "P101",
            CategoryId = categoryId,
            ProductName = "Wireless Mouse",
            SKU = "ELEC-MOU-001",
            Description = "Wireless optical mouse",
            Price = 599.00m
        };

        AssertInvalid(request, nameof(request.CategoryId));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    public void UpdateProductRequest_WithInvalidPrice_FailsValidation(
        decimal price)
    {
        var request = new UpdateProductRequest
        {
            ProductCode = "P101",
            CategoryId = 1,
            ProductName = "Wireless Mouse",
            SKU = "ELEC-MOU-001",
            Description = "Wireless optical mouse",
            Price = price
        };

        AssertInvalid(request, nameof(request.Price));
    }
}
