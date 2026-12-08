
using System.ComponentModel.DataAnnotations;

namespace ECommerceProject.DTOs.Category;

public class UpdateCategoryRequest
{
    [Required]
    [StringLength(300)]
    public string CategoryName { get; set; } = string.Empty;

    [Required]
    [StringLength(2000)]
    public string Description { get; set; } = string.Empty;

    public bool IsActive { get; set; }
}
