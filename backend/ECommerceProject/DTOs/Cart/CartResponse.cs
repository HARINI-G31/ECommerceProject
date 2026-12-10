namespace ECommerceProject.DTOs.Cart;

public class CartResponse
{
    public int CartId { get; set; }

    public List<CartItemResponse> Items { get; set; } = [];

    public int TotalItemCount { get; set; }

    public decimal CartSubtotal { get; set; }

    public decimal CartTotal { get; set; }
}
