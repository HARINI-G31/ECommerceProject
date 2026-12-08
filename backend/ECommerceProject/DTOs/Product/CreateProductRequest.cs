using System.ComponentModel.DataAnnotations;

namespace ECommerceProject.DTOs.Product;

public class CreateProductRequest
{
    [Required]
    [StringLength(100)]
    public string ProductCode { get; set; } = string.Empty;

    [Required]
    [Range(1, int.MaxValue)]
    public int CategoryId { get; set; }

    [Required]
    [StringLength(400)]
    public string ProductName { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    public string SKU { get; set; } = string.Empty;

    [Required]
    [StringLength(4000)]
    public string Description { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.01", "9999999999999999.99")]
    public decimal Price { get; set; }

    public bool IsActive { get; set; } = true;
}