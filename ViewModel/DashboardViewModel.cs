using NhaSachOnline.Models;

namespace NhaSachOnline.ViewModel
{
    public class DashboardViewModel
    {
        public int TotalProducts { get; set; }

        public int TotalStock { get; set; }

        public int TotalCustomers { get; set; }

        public int TotalAdmins { get; set; }

        public int LowStockProducts { get; set; }

        public decimal TotalInventoryValue { get; set; }

        public List<Product> LowStockProductList { get; set; } = new List<Product>();
    }
}