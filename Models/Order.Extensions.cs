using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
namespace NhaSachOnline.Models;

public partial class Order
{
    public Guid? CheckoutKey { get; set; }
    public ICollection<OrderStatusEntry> History { get; set; } = new List<OrderStatusEntry>();
}

public partial class OrderLine
{
    [StringLength(200)]
    public string? BookName { get; set; }
}

[Table("OrderStatusHistory")]
public class OrderStatusEntry
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    [StringLength(50), Unicode(false)]
    public string Status { get; set; } = "";
    public DateTime ChangedAt { get; set; }
}
