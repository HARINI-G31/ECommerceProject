using System.ComponentModel.DataAnnotations;

namespace ECommerceProject.DTOs.Customer;

public class UpdateCustomerRequest
{
    [Required]
    [EmailAddress]
    [MaxLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MaxLength(256)]
    public string UserName { get; set; } = string.Empty;
}
