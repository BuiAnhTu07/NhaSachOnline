using Microsoft.EntityFrameworkCore;

namespace NhaSachOnline.Models;

public partial class NhaSachOnlineContext
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Author> Authors => Set<Author>();
    public DbSet<OrderStatusEntry> OrderStatusHistory => Set<OrderStatusEntry>();

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>().HasIndex(x => x.Name).IsUnique();
        modelBuilder.Entity<Product>().HasOne(p => p.Category).WithMany(c => c.Products)
            .HasForeignKey(p => p.CategoryId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Product>().HasOne(p => p.Author).WithMany(a => a.Products)
            .HasForeignKey(p => p.AuthorId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Order>().Property(o => o.Status).IsConcurrencyToken();
        modelBuilder.Entity<Order>().HasIndex(o => o.CheckoutKey).IsUnique()
            .HasFilter("[CheckoutKey] IS NOT NULL");
        modelBuilder.Entity<Order>().HasMany(o => o.History).WithOne()
            .HasForeignKey(x => x.OrderId).OnDelete(DeleteBehavior.Restrict);
    }

    // Ghi lịch sử cùng giao dịch với đơn và kho, cho cả khách hàng lẫn quản trị.
    private void RecordOrderChanges()
    {
        var changes = ChangeTracker.Entries<Order>().Where(e =>
            e.State == EntityState.Added ||
            (e.State == EntityState.Modified && e.Property(o => o.Status).IsModified)).ToList();
        foreach (var entry in changes)
        {
            var order = entry.Entity;
            if (order.History.Any(h => h.Status == order.Status && Entry(h).State == EntityState.Added))
                continue;
            order.History.Add(new OrderStatusEntry { Status = order.Status, ChangedAt = DateTime.Now });
        }
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        RecordOrderChanges();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        RecordOrderChanges();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }
}
