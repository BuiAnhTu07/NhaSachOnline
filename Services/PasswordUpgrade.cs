using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NhaSachOnline.Models;
using System.Data;

namespace NhaSachOnline.Services;

// Chỉ dùng một lần với dữ liệu Password dạng văn bản của phiên bản gốc.
public static class PasswordUpgrade
{
    public static async Task RunAsync(NhaSachOnlineContext db, IPasswordHasher<User> hasher)
    {
        await using var tx = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        var users = await db.Users.Where(u => !u.IsPasswordHashed &&
            u.Password != null && u.Password != "").ToListAsync();
        var originals = users.ToDictionary(u => u.Id, u => u.Password!);
        foreach (var user in users)
        {
            user.Password = hasher.HashPassword(user, user.Password!);
            user.IsPasswordHashed = true;
            user.SessionVersion = Guid.NewGuid();
        }
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();
        foreach (var pair in originals)
        {
            var row = await db.Users.AsNoTracking().SingleAsync(u => u.Id == pair.Key);
            if (!row.IsPasswordHashed || hasher.VerifyHashedPassword(row, row.Password!, pair.Value)
                    == PasswordVerificationResult.Failed)
                throw new InvalidOperationException("Xác minh mật khẩu thất bại. Hoàn tác giao dịch.");
        }
        await tx.CommitAsync();
        Console.WriteLine($"Đã chuyển đổi và xác minh {users.Count} tài khoản.");
    }
}
