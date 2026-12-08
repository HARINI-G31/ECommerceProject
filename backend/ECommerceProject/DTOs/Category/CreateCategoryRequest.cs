
using System.ComponentModel.DataAnnotations;

namespace ECommerceProject.DTOs.Category;

public class CreateCategoryRequest
{
    [Required]
    [StringLength(300)]
    public string CategoryName { get; set; } = string.Empty;

    [Required]
    [StringLength(2000)]
    public string Description { get; set; } = string.Empty;
}
