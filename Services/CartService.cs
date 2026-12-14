using Microsoft.EntityFrameworkCore;
using NhaSachOnline.Models;
using NhaSachOnline.ViewModel;
using System.Text.Json;

namespace NhaSachOnline.Services;

public class CartService(NhaSachOnlineContext context, IHttpContextAccessor accessor)
{
    private ISession Session => accessor.HttpContext!.Session;

    // Tương thích giỏ cũ: JSON gồm mã sản phẩm và số lượng.
    public Dictionary<int, int> GetCart()
    {
        var json = Session.GetString("Cart");
        return string.IsNullOrEmpty(json)
            ? []
            : JsonSerializer.Deserialize<Dictionary<int, int>>(json) ?? [];
    }

    public int Count() => GetCart().Values.Sum();

    public void SaveCart(Dictionary<int, int> cart)
    {
        Session.SetString("Cart", JsonSerializer.Serialize(cart));
        InvalidateCheckout();
    }

    public void Remove(int id)
    {
        var cart = GetCart();
        if (cart.Remove(id)) SaveCart(cart);
    }

    public void Clear()
    {
        Session.Remove("Cart");
        InvalidateCheckout();
    }

    private void InvalidateCheckout()
    {
        Session.Remove("CheckoutKey");
        Session.Remove("CheckoutSnapshot");
    }

    public async Task<List<CartItemViewModel>> GetItemsAsync()
    {
        var cart = GetCart();
        if (cart.Count == 0) return [];

        var ids = cart.Keys.ToArray();
        var products = await context.Products.AsNoTracking()
            .Where(p => ids.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id);

        return BuildItems(cart, products);
    }

    // Giữ cả dòng đã bị xóa khỏi kho để khách thấy thay đổi và có thể gỡ sách.
    public static List<CartItemViewModel> BuildItems(
        Dictionary<int, int> cart, Dictionary<int, Product> products)
    {
        var items = new List<CartItemViewModel>(cart.Count);
        foreach (var (id, quantity) in cart)
        {
            products.TryGetValue(id, out var product);
            items.Add(new CartItemViewModel
            {
                ProductId = id,
                Name = product == null ? "Sách đã ngừng bán" : product.Name ?? $"Sách #{id}",
                Images = product?.Image,
                Price = decimal.Round(product?.Price ?? 0m, 2, MidpointRounding.AwayFromZero),
                Quantity = quantity,
                Stock = product?.Quantity ?? 0
            });
        }
        return items;
    }

    public Guid BeginCheckout(List<CartItemViewModel> items)
    {
        var snapshot = Snapshot(items);
        if (Session.GetString("CheckoutSnapshot") == snapshot
            && Guid.TryParse(Session.GetString("CheckoutKey"), out var previous))
        {
            return previous;
        }

        var key = Guid.NewGuid();
        Session.SetString("CheckoutKey", key.ToString());
        Session.SetString("CheckoutSnapshot", snapshot);
        return key;
    }

    // Nếu tên, giá hay số lượng đổi, yêu cầu khách xác nhận lại giỏ.
    public bool IsValidCheckout(Guid key, List<CartItemViewModel> items) =>
        key != Guid.Empty &&
        Session.GetString("CheckoutKey") == key.ToString() &&
        Session.GetString("CheckoutSnapshot") == Snapshot(items);

    private static string Snapshot(List<CartItemViewModel> items) =>
        JsonSerializer.Serialize(items.OrderBy(i => i.ProductId)
            .Select(i => new { i.ProductId, i.Name, i.Quantity, i.Price }));
}
