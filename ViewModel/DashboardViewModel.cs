using NhaSachOnline.Models;

namespace NhaSachOnline.ViewModel;

public class DashboardViewModel
{
    public int TotalProducts { get; set; }
    public long TotalStock { get; set; }
    public int TotalCustomers { get; set; }
    public int TotalAdmins { get; set; }
    public int LowStockProducts { get; set; }
    public decimal TotalInventoryValue { get; set; }
    public int Pending { get; set; }
    public decimal Revenue { get; set; }
    public List<Product> LowStockProductList { get; set; } = [];
    public List<Order> LatestOrders { get; set; } = [];
}
