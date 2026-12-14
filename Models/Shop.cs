using System.Globalization;

namespace NhaSachOnline.Models;

public static class Shop
{
    private static readonly CultureInfo MoneyCulture = CultureInfo.GetCultureInfo("vi-VN");

    public static string Money(decimal? price) => price.HasValue
        ? price.Value.ToString("N0", MoneyCulture) + " ₫" : "Chưa có giá";

    public static string Status(string status) => status switch
    {
        "Pending" => "Chờ xác nhận",
        "Confirmed" => "Đã xác nhận",
        "Shipping" => "Đang giao",
        "Completed" => "Hoàn thành",
        "Cancelled" => "Đã hủy",
        _ => status
    };

    public static string Cover(string? url)
    {
        var path = url?.Trim();
        if (string.IsNullOrEmpty(path)) return "/images/cover.svg";
        if (path.StartsWith("~/")) path = path[1..];
        if (path.StartsWith("/images/", StringComparison.OrdinalIgnoreCase)
            && !path.Contains("..") && !path.Contains('\\')) return path;
        if (Uri.TryCreate(path, UriKind.Absolute, out var uri) &&
            uri.Scheme == Uri.UriSchemeHttps && string.IsNullOrEmpty(uri.UserInfo))
            return uri.AbsoluteUri;
        return "/images/cover.svg";
    }
}
