namespace NhaSachOnline.ViewModel;

public class CartItemViewModel
{
    public int ProductId { get; init; }
    public string Name { get; init; } = string.Empty;
    public string? Images { get; init; }
    public decimal Price { get; init; }
    public int Quantity { get; init; }
    public int Stock { get; init; }
    public decimal Total => Price * Quantity;
    public bool Available => Price > 0 && Quantity > 0 && Quantity <= Stock;
}
