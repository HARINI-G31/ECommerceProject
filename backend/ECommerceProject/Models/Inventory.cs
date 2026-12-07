using System;
namespace ECommerceProject.Models;


public class Inventory
{
    public int InventoryId { get; set; }
    public int ProductId { get; set; }
    public int QuantityAvailable { get; set; }
    public DateTime UpdatedAt { get; set; }
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();

    public Product Product { get; set; } = null!;
}
