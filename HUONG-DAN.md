# Nhà Sách Online · Hướng dẫn vận hành và đọc mã nguồn

Bản nâng cấp ngày 14/12/2026 · ASP.NET Core MVC .NET 10 · EF Core · SQL Server Express

## Mở website

- Bản xem thử đang dùng [trang chủ](https://localhost:7236/), [danh mục](https://localhost:7236/Products) và [quản trị](https://localhost:7236/Admin) trên chính máy này. Đây là bản Release riêng tại thời điểm nâng cấp. Bản này kết nối dữ liệu thật. Đặt hàng tại đây sẽ trừ kho.
- Mở `D:\NhaSachOnline\NhaSachOnline\NhaSachOnline.slnx` bằng Visual Studio, chọn cấu hình **https** và nhấn F5 để chạy mã nguồn đang chỉnh. Có thể dùng lệnh bên dưới trong thư mục dự án. Trang mặc định của cấu hình này là https://localhost:7136.
- Đăng nhập lại bằng mật khẩu hiện có. Hai tài khoản Admin cũ vẫn có quyền quản trị. Đăng ký mới chỉ tạo tài khoản khách. Không có mật khẩu mẫu trong database thật.
- Bản xem thử không tự khởi động lại khi tắt máy. Để dừng nó trong phiên hiện tại, mở Task Manager, kiểm tra tiến trình dotnet có PID 7868 chạy NhaSachOnline.dll tại thư mục work/preview và chỉ dừng đúng tiến trình đó. PID có thể thay đổi sau khi khởi động lại. Dùng F5 cho các lần chạy sau.

```powershell
Set-Location -LiteralPath 'D:\NhaSachOnline\NhaSachOnline'
dotnet run --launch-profile https
```

## Những việc thường làm

1. **Thêm sách** — Vào Admin → Thể loại và Tác giả, thêm dữ liệu còn thiếu. Mở Kho sách → Thêm sách, nhập tên, giá nguyên đồng, tồn kho, chọn thể loại và tác giả chính rồi lưu. Chỉ thể loại đã có sách mới hiện ở cửa hàng.
2. **Đổi ảnh bìa** — Lưu ảnh vào `wwwroot/images/books` rồi nhập `/images/books/ten-sach.jpg` hoặc dùng địa chỉ HTTPS. Bản phát hành riêng cần có cùng tệp ảnh. Website chưa có nút tải tệp lên máy chủ.
3. **Tìm sách** — Gõ `dac nhan tam` hoặc `nguyen nhat anh`, kết hợp bộ lọc còn hàng, tác giả và thể loại. Tìm kiếm phía cửa hàng cũng nhận ISBN chính xác nếu quản trị đã điền.
4. **Đặt hàng** — Khách có thể thêm sách trước khi đăng nhập. Đến bước xác nhận cần có tài khoản. Máy chủ đọc lại giá và kho, từ chối nếu giỏ thay đổi. Thanh toán khi nhận hàng (COD), phí vận chuyển đang đặt 0 đồng.
5. **Xử lý đơn** — Vào Admin → Đơn hàng → Xem chi tiết. Chuyển lần lượt Chờ xác nhận → Đã xác nhận → Đang giao → Hoàn thành. Chỉ chọn bước cuối khi đã thu đủ tiền. Doanh thu chỉ tính đơn hoàn thành đã thanh toán.
6. **Hủy đơn** — Khách được hủy đơn chờ xác nhận chưa thanh toán. Admin được hủy thêm ở bước đã xác nhận nếu chưa thanh toán. Mỗi lần hủy hợp lệ trả sách vào kho một lần. Không xóa đơn để sửa tồn kho.
7. **Ngừng bán** — Với sách đã từng xuất hiện trong đơn, đặt tồn kho bằng 0. Lịch sử vẫn giữ tên và giá khi mua. Không ghi đè giá trên OrderLines khi đổi giá niêm yết.

## Từ thao tác tới mã nguồn

- Trang danh mục đi từ `Controllers/ProductsController.cs` qua `BookListViewModel` đến `Views/Products/Index.cshtml` và `_BookCard.cshtml`. Đổi cách lọc ở controller, đổi giao diện thẻ ở partial.
- Khi thêm giỏ, `CartController` kiểm tra đầu sách và số lượng, `CartService` lưu cặp mã sách và số lượng trong session. Giỏ không giữ chỗ trong kho. Phiên hết hạn khi không hoạt động 30 phút, đăng xuất hoặc máy chủ khởi động lại sẽ mất giỏ.
- Khi xác nhận, `OrdersController` kiểm tra chủ tài khoản, mã xác nhận và ảnh chụp dữ liệu giỏ. EF Core ghi Orders, OrderLines, kho và mốc lịch sử trong cùng giao dịch. Nếu sách vừa đổi phiên bản, lần ghi thất bại và người mua phải kiểm tra lại.
- Hai controller cùng tên Products và Orders được phân biệt bằng Area. Đường dẫn `/Admin/Orders` xử lý tất cả đơn với quyền quản trị. Đường dẫn `/Orders` chỉ truy vấn đơn của người đang đăng nhập.
- Sửa bố cục toàn cửa hàng ở `Views/Shared/_Layout.cshtml` và `wwwroot/css/bookstore.css`. Sửa bố cục quản trị ở `Areas/Admin/Views/Shared/_AdminLayout.cshtml` và `wwwroot/css/management.css`.

## Cơ sở dữ liệu đã nâng cấp

Tên máy chủ là `localhost\SQLEXPRESS`, database `NhaSachOnline`, schema `dbo`. Kết nối LocalDB cũ không tham gia. Tại thời điểm bàn giao có 16 đầu sách, 403 cuốn, 9 thể loại, 16 tác giả, 3 tài khoản và 0 đơn. Có 5 thể loại đang gắn sách. Các trường nhà xuất bản, năm, số trang và ISBN chỉ hiện khi có dữ liệu.

```text
Categories (1) ── (n) Products (n) ── (1) Authors
Products   (1) ── (n) OrderLines
User       (1) ── (n) Orders
Orders     (1) ── (n) OrderLines
Orders     (1) ── (n) OrderStatusHistory
```

- **Categories** và **Authors** là hai bảng mới. Products có thể để trống hai khóa ngoại, mỗi sách có tối đa một thể loại và một tác giả chính. Thể loại và mô tả là gợi ý biên tập có thể sửa trong Admin.
- **OrderStatusHistory** là bảng mới thứ ba. Mỗi dòng chứa mã đơn, trạng thái và thời điểm hệ thống ghi nhận. Mốc này dùng giờ địa phương trên máy chủ.
- **Products** có BookVersion loại rowversion. **Orders** có CheckoutKey duy nhất khi khác NULL và kiểm tra Status trước khi cập nhật. **OrderLines** lưu thêm BookName.
- **User** có IsPasswordHashed và SessionVersion. Ba tài khoản cũ đã được chuyển đổi, đọc lại và kiểm tra trước khi chốt giao dịch. Không cần chạy lệnh nâng cấp lần nữa.
- Các SQL trong Database dành cho hệ thống đã có đủ bốn bảng cũ. Nếu di chuyển sang một máy khác, cần khôi phục bản sao database phù hợp. Khi nâng cấp một bản cũ khác, sao lưu trước, dừng phiên bản cũ, kiểm tra đúng nguồn dữ liệu rồi chạy 01 và 02 theo thứ tự. Chỉ dùng `dotnet run -- --upgrade-passwords` khi đã xác minh mật khẩu cũ chưa băm và cờ đánh dấu khớp. Không Scaffold đè các thuộc tính đã khai báo ở file Extensions.

## Kiểm thử, sao lưu và phạm vi

- Build dự án gốc và phát hành Release thành công. Đã kiểm tra HTTPS các trang công khai và chuyển hướng người chưa đăng nhập khỏi Admin. Đã xem bố cục máy tính và khung nhìn 390 px.
- Database thử chỉ có bản sao đầu sách và tài khoản giả. Đã thử thêm, sửa, xóa, lọc, đăng ký, đổi mật khẩu, chống gửi lại đơn, chặn xem đơn người khác, xử lý COD, mua đồng thời cuốn cuối, hủy đồng thời và thay đổi giá. Database thử đã được dọn.
- Bản sao mã nguồn trước nâng cấp nằm trong `NhaSachOnline-before.zip`, loại trừ .git, .vs, bin, obj. Bản SQL trước nâng cấp đã kiểm tra bằng RESTORE VERIFYONLY tại `C:\Program Files\Microsoft SQL Server\MSSQL16.SQLEXPRESS\MSSQL\Backup\NhaSachOnline_before_20261214_8134166.bak`. Bản SQL cũ chứa mật khẩu ở dạng có thể đọc. Giữ riêng và giới hạn truy cập, tuyệt đối không đưa vào kho mã.
- Nếu cần quay lại, sao lưu dữ liệu mới phát sinh trước. Khôi phục database cũ sang tên riêng để kiểm tra với mã cũ. Mã cũ không thể xác thực mật khẩu đã băm. Không ghi đè đơn mới bằng bản sao trước nâng cấp.
- Chưa triển khai Internet, cổng thanh toán trực tuyến, vận chuyển thực tế, email xác nhận, quên mật khẩu hoặc hoàn trả sau khi giao. Trước khi mở bán, rà soát giá và quyền dùng ảnh, phí vận chuyển, chính sách đổi trả và bảo mật, thông tin liên hệ, HTTPS tên miền, tài khoản SQL riêng có quyền tối thiểu và lịch sao lưu tự động. Cân nhắc kho phiên dùng chung nếu chạy nhiều máy chủ.
- Nguồn tham chiếu cho một số tên tác giả gồm [Thư viện Khoa học Tổng hợp TP.HCM về Totto-chan](https://phucvu.thuvientphcm.gov.vn/Item/ItemDetail/824426?siteid=15), [Tư duy phản biện](https://phucvu.thuvientphcm.gov.vn/Item/ItemDetail/714321) và [NXB Trẻ về Cà phê cùng Tony](https://www.nxbtre.com.vn/sach/ca-phe-cung-tony-146572.html).

## Cây thư mục

```text
NhaSachOnline/
├── Areas/Admin/
│   ├── Controllers/
│   ├── ViewModels/
│   └── Views/{Authors,Categories,Customers,Dashboard,Orders,Products,Shared}
├── Controllers/
├── Database/
├── Models/
├── Properties/
├── Services/
├── ViewModel/
├── Views/{Account,Cart,Home,Orders,Products,Shared}
├── wwwroot/{css,images,js,lib}
├── Program.cs
├── appsettings.json
└── NhaSachOnline.csproj
```

Phần tra cứu dưới đây bao gồm 105 file của dự án. Thư mục `wwwroot/lib` chứa thư viện bên thứ ba gồm Bootstrap cho giao diện, jQuery và hai thư viện kiểm tra biểu mẫu. Thư mục `.git` chứa lịch sử, `.vs` là dữ liệu Visual Studio, `bin` chứa kết quả biên dịch và `obj` là dữ liệu xây dựng trung gian.

## Cấu hình và khởi động

| File | Công dụng |
|---|---|
| `Program.cs` | Đăng ký MVC, EF Core, giỏ hàng và xác thực cookie. Kiểm tra quyền, phiên bản đăng nhập, mã chống giả mạo trên yêu cầu thay đổi dữ liệu và giới hạn tần suất cho tài khoản. Khai báo tuyến cửa hàng và Admin. |
| `NhaSachOnline.csproj` | Chọn .NET 10 và gói EF Core SQL Server 10.0.16. Các thư mục Areas/Admin/Models và Data bị loại trong cấu hình cũ, vì vậy kiểu dữ liệu riêng cho quản trị nằm tại Areas/Admin/ViewModels. |
| `NhaSachOnline.slnx` | Mở solution bằng Visual Studio, trỏ tới dự án MVC. |
| `NhaSachOnline.csproj.user` | Tùy chọn Visual Studio của riêng máy này. Không dùng để triển khai và không nên đưa lên Git. |
| `appsettings.json` | Lưu cấu hình ứng dụng. DefaultConnection trỏ đến SQL Express. Khóa NhaSachOnlineContext trỏ đến LocalDB khác và không được Program.cs chọn. |
| `appsettings.Development.json` | Điều chỉnh mức ghi log khi chạy môi trường phát triển. |
| `Properties/launchSettings.json` | Khai báo hai cấu hình HTTP và HTTPS khi chạy ứng dụng từ Visual Studio hoặc dotnet run. |
| `.gitignore` | Bỏ qua dữ liệu IDE, kết quả biên dịch và file cá nhân khi dùng Git. |

## Nâng cấp SQL Server

| File | Công dụng |
|---|---|
| `Database/01_UpgradeBookStore.sql` | Kiểm tra bốn bảng cũ, thêm ba bảng, cột, khóa ngoại, chỉ mục và chín thể loại. Dùng giao dịch để hoàn tác khi lỗi. Cần có sẵn cấu trúc gốc. |
| `Database/02_Catalog.sql` | Khớp theo tên sách, bổ sung tác giả, gán thể loại và ghi lời giới thiệu do mình soạn khi trường đang trống. Giữ giá, số lượng, ảnh và tên gốc. |

## Mô hình dữ liệu và quy ước hiển thị

| File | Công dụng |
|---|---|
| `Models/NhaSachOnlineContext.cs` | DbContext gốc do Scaffold tạo, ánh xạ bốn bảng và các quan hệ đơn hàng, khách hàng, sách. |
| `Models/NhaSachOnlineContext.Extensions.cs` | Mở rộng DbContext bằng partial class. Khai báo quan hệ mới, kiểm soát cập nhật đồng thời, thêm mốc lịch sử lúc tạo đơn hoặc thay đổi trạng thái trong cùng giao dịch. |
| `Models/Product.cs` | Đại diện một đầu sách, giữ tên, giá, tồn kho và địa chỉ ảnh từ bảng Products. |
| `Models/Product.Extensions.cs` | Bổ sung thể loại, tác giả chính, mô tả, ISBN, nhà xuất bản, số trang, năm in và BookVersion. SQL Server đổi BookVersion sau mỗi lần ghi để phát hiện dữ liệu cũ. |
| `Models/Category.cs` | Đại diện một thể loại có tên duy nhất, mô tả và tập sách thuộc loại đó. |
| `Models/Author.cs` | Đại diện một tác giả, tiểu sử và danh sách sách. Tên có thể trùng giữa những tác giả khác nhau. |
| `Models/User.cs` | Ánh xạ bảng User gốc, gồm mã, họ tên, email, mật khẩu, vai trò và ngày tạo. |
| `Models/User.Extensions.cs` | Đánh dấu mật khẩu đã băm, dùng SessionVersion để thu hồi phiên đăng nhập cũ sau khi đổi mật khẩu. |
| `Models/Order.cs` | Đơn hàng gốc, gồm người nhận, địa chỉ, ngày đặt, tổng tiền, phương thức và trạng thái thanh toán. |
| `Models/OrderLine.cs` | Một sách trong đơn, ghi số lượng và giá lúc mua. Khóa duy nhất ngăn trùng một sách trong cùng đơn. |
| `Models/Order.Extensions.cs` | Thêm CheckoutKey cho đơn, BookName cho dòng hàng và OrderStatusEntry cho lịch sử. Đổi tên sách về sau vẫn giữ được tên trên đơn cũ. |
| `Models/Shop.cs` | Định dạng tiền Việt, dịch trạng thái và chọn đường dẫn bìa hợp lệ hoặc bìa dự phòng. |
| `Models/ErrorViewModel.cs` | Chứa mã yêu cầu để tra lỗi khi khách liên hệ. |

## Dịch vụ dùng chung

| File | Công dụng |
|---|---|
| `Services/CartService.cs` | Đọc và lưu giỏ theo khóa Cart trong session, khớp với kho, tính số lượng và tạo mã xác nhận gắn với nội dung giỏ. Đổi giá, tên hoặc số lượng thì phải xác nhận lại. |
| `Services/PasswordUpgrade.cs` | Lệnh bảo trì một lần cho cơ sở dữ liệu cũ lưu mật khẩu trực tiếp. Ghi giá trị băm bằng PasswordHasher, đọc lại và xác minh từng tài khoản rồi mới commit. Không chạy mỗi lần mở web. |

## Dữ liệu giữa biểu mẫu và controller

| File | Công dụng |
|---|---|
| `ViewModel/LoginViewModel.cs` | Email, mật khẩu, ghi nhớ đăng nhập và đường dẫn quay lại sau xác thực. |
| `ViewModel/RegisterViewModel.cs` | Kiểm tra họ tên, email tối đa 50 ký tự và mật khẩu xác nhận. Form không nhận quyền Admin. |
| `ViewModel/ProfileViewModel.cs` | Cho sửa tên và đổi mật khẩu tùy chọn. Không nhận thay đổi email từ dữ liệu gửi lên. |
| `ViewModel/BookListViewModel.cs` | Gom sách, thể loại, tác giả, bộ lọc, thứ tự và số trang để trang chủ và danh mục sử dụng. |
| `ViewModel/BookFormViewModel.cs` | Giới hạn dữ liệu form quản lý sách. Gửi lại phiên bản bản ghi khi sửa để tránh ghi đè tồn kho mới. |
| `ViewModel/CartItemViewModel.cs` | Dòng giỏ hàng có giá, số lượng, tồn kho, thành tiền và điều kiện có thể mua. Thay cho Class.csCartItemViewModel.cs. |
| `ViewModel/CheckoutViewModel.cs` | Kiểm tra tên, số điện thoại Việt Nam, địa chỉ và ghi chú. Máy chủ tự tạo lại danh sách hàng và tổng tiền. |
| `ViewModel/CustomerViewModel.cs` | Chỉ cung cấp họ tên, email, ngày đăng ký và mã khách cho Admin. Không đưa mật khẩu ra giao diện. |
| `ViewModel/DashboardViewModel.cs` | Gom chỉ số doanh thu, tồn kho, số tài khoản, đơn chờ xử lý và danh sách gần nhất. |

## Xử lý phía cửa hàng

| File | Công dụng |
|---|---|
| `Controllers/HomeController.cs` | Lấy tối đa 12 sách mới theo mã, thể loại có sách, chuyển truy vấn tìm kiếm cũ, trả trang chính sách và trang lỗi. |
| `Controllers/ProductsController.cs` | Tìm theo tên sách, tác giả có hoặc không dấu và ISBN. Lọc, sắp xếp, phân trang 12 sách, trả chi tiết và sách cùng loại. |
| `Controllers/CartController.cs` | Thêm, đổi số lượng, xóa một sách hoặc xóa toàn bộ giỏ. Kiểm tra tồn kho và giá trước khi nhận. |
| `Controllers/AccountController.cs` | Đăng ký, đăng nhập, đăng xuất, hồ sơ và đổi mật khẩu. Chỉ cho quay lại địa chỉ nội bộ, cấp quyền theo tài khoản trong database. |
| `Controllers/OrdersController.cs` | Lấy mã người dùng từ phiên đăng nhập, kiểm tra giỏ, tạo đơn COD, trừ kho, xem lịch sử và cho khách hủy đơn chưa xác nhận. Chỉ truy vấn đơn thuộc tài khoản hiện tại. |

## Trang khách hàng

| File | Công dụng |
|---|---|
| `Views/_ViewImports.cshtml` | Khai báo namespace và Tag Helpers để Razor hiểu asp-for, asp-action và các thẻ partial. |
| `Views/_ViewStart.cshtml` | Chọn khung giao diện chung của cửa hàng. |
| `Views/Shared/_Layout.cshtml` | Thanh tìm kiếm, điều hướng, tài khoản, số sách trong giỏ, thông báo, chân trang và tài nguyên CSS, JS. |
| `Views/Shared/_Icons.cshtml` | Các biểu tượng SVG dùng nhiều lần trong cùng trang. |
| `Views/Shared/_BookCard.cshtml` | Thẻ sách dùng ở trang chủ, danh mục và gợi ý. Hiển thị bìa, tác giả, giá và nút thêm giỏ khi còn hàng. |
| `Views/Shared/_OrderDetails.cshtml` | Khối thông tin người nhận, lịch sử trạng thái, từng dòng và tổng tiền, dùng chung cho người mua và Admin đã được kiểm tra quyền. |
| `Views/Shared/_ValidationScriptsPartial.cshtml` | Nạp jQuery Validation và Unobtrusive Validation cho các biểu mẫu có kiểm tra tại trình duyệt. |
| `Views/Shared/Error.cshtml` | Thông báo lỗi và mã yêu cầu, không hiển thị thông tin kỹ thuật cho khách ở môi trường phát hành. |
| `Views/Shared/_Layout.cshtml.css` | CSS riêng của khung cũ, còn giữ để tham khảo. Khung mới không nạp gói CSS riêng này. |
| `Views/Home/Index.cshtml` | Trang chủ có hình minh họa, ba gợi ý đọc khi đủ sách, danh sách thể loại và sách mới. |
| `Views/Home/Privacy.cshtml` | Giải thích cách dùng dữ liệu tài khoản, phiên giỏ hàng, thông tin giao hàng và ảnh từ máy chủ bên ngoài. |
| `Views/Products/Index.cshtml` | Danh mục kèm bộ lọc, tìm kiếm và phân trang. Sửa tên cũ Products.cshtml để MVC tự tìm đúng view. |
| `Views/Products/Details.cshtml` | Bìa lớn, tác giả, số lượng, giới thiệu, thông số có dữ liệu và sách liên quan. |
| `Views/Cart/Index.cshtml` | Dòng giỏ hàng, cập nhật số lượng, loại bỏ sách, cảnh báo thiếu kho và tổng tiền. |
| `Views/Orders/Checkout.cshtml` | Nhập địa chỉ, điện thoại, kiểm tra giá và xác nhận COD. |
| `Views/Orders/Index.cshtml` | Liệt kê đơn của người đang đăng nhập theo thời gian, hỗ trợ phân trang. |
| `Views/Orders/Details.cshtml` | Hiển thị một đơn của khách và cho hủy khi còn chờ xác nhận, chưa thanh toán. |
| `Views/Account/Login.cshtml` | Biểu mẫu đăng nhập, liên kết đăng ký và quay lại bước mua hàng trước đó. |
| `Views/Account/Register.cshtml` | Biểu mẫu tạo tài khoản và thông báo lỗi theo từng trường. |
| `Views/Account/Profile.cshtml` | Hiển thị email, cho đổi tên và thay mật khẩu sau khi nhập đúng mật khẩu cũ. |
| `Views/Account/AccessDenied.cshtml` | Trang 403 cho tài khoản không đủ quyền. |

## Xử lý quản trị

| File | Công dụng |
|---|---|
| `Areas/Admin/Controllers/AdminController.cs` | Lớp cơ sở áp dụng quyền Admin, tắt cache dữ liệu quản trị và chia trang 15 dòng. |
| `Areas/Admin/Controllers/DashboardController.cs` | Tính doanh thu chỉ từ đơn Completed và Paid, tổng tồn, đơn chờ, danh sách đơn mới và sách còn tối đa năm cuốn. |
| `Areas/Admin/Controllers/ProductsController.cs` | Quản lý sách, tra cứu, kiểm tra giá và liên kết tác giả, thể loại. Chặn xóa sách từng có đơn, phát hiện thay đổi đồng thời. |
| `Areas/Admin/Controllers/CategoriesController.cs` | Thêm, đổi và xóa thể loại, kiểm tra trùng tên và ràng buộc sách đang sử dụng. |
| `Areas/Admin/Controllers/AuthorsController.cs` | Thêm và cập nhật tác giả, tiểu sử, ngăn xóa tác giả đã gắn với sách. |
| `Areas/Admin/Controllers/CustomersController.cs` | Lọc tài khoản khách, xem thông tin, số đơn và tổng tiền đã thanh toán cho đơn hoàn thành. |
| `Areas/Admin/Controllers/OrdersController.cs` | Lọc theo khách, mã, tên, điện thoại, trạng thái. Kiểm tra bước chuyển, hoàn kho khi hủy hợp lệ và ghi nhận COD khi giao thành công. |
| `Areas/Admin/ViewModels/CatalogEntry.cs` | Kiểu dữ liệu chung để hiển thị tên, ghi chú và số sách của từng thể loại hoặc tác giả. |

## Trang quản trị

| File | Công dụng |
|---|---|
| `Areas/Admin/Views/_ViewImports.cshtml` | Đưa kiểu dữ liệu của Admin và Tag Helpers vào Razor của khu vực quản trị. |
| `Areas/Admin/Views/_ViewStart.cshtml` | Chọn _AdminLayout cho toàn bộ trang trong khu vực này. |
| `Areas/Admin/Views/Shared/_AdminLayout.cshtml` | Menu quản trị, thanh tài khoản, đăng xuất, liên kết về cửa hàng và thông báo kết quả. |
| `Areas/Admin/Views/Shared/_AdminLayout.cshtml.cs` | PageModel cũ của Razor Pages còn giữ để đối chiếu. MVC không dùng lớp này để dựng layout. |
| `Areas/Admin/Views/Shared/_Catalog.cshtml` | Dùng chung form thêm, sửa, tìm kiếm và xác nhận xóa thể loại hoặc tác giả. |
| `Areas/Admin/Views/Shared/_Pager.cshtml` | Chuyển trang, giữ lại bộ lọc, hiển thị tổng số kết quả. |
| `Areas/Admin/Views/Dashboard/Index.cshtml` | Hiển thị chỉ số kinh doanh, đơn mới và liên kết nhanh tới sách sắp hết. |
| `Areas/Admin/Views/Products/Index.cshtml` | Bảng kho sách có tìm kiếm, lọc tồn và thao tác quản lý. |
| `Areas/Admin/Views/Products/_ProductForm.cshtml` | Form chung thêm, sửa sách với thông tin xuất bản và đường dẫn ảnh. |
| `Areas/Admin/Views/Products/Create.cshtml` | Mở form trống để tạo đầu sách. |
| `Areas/Admin/Views/Products/Edit.cshtml` | Mở form có dữ liệu và phiên bản sách đang sửa. |
| `Areas/Admin/Views/Products/Details.cshtml` | Xem chi tiết sách trong kho. |
| `Areas/Admin/Views/Products/Delete.cshtml` | Yêu cầu xác nhận trước khi xóa sách đủ điều kiện. |
| `Areas/Admin/Views/Authors/Index.cshtml` | Đặt tiêu đề và nạp khối quản lý tác giả. |
| `Areas/Admin/Views/Categories/Index.cshtml` | Đặt tiêu đề và nạp khối quản lý thể loại. |
| `Areas/Admin/Views/Customers/Index.cshtml` | Danh sách và tìm kiếm khách. Thay cho trang đặt nhầm trong Views/Account/Customers. |
| `Areas/Admin/Views/Customers/Details.cshtml` | Hiển thị thông tin khách, chi tiêu và đường dẫn xem các đơn tương ứng. |
| `Areas/Admin/Views/Orders/Index.cshtml` | Tìm kiếm và lọc đơn để xử lý. |
| `Areas/Admin/Views/Orders/Details.cshtml` | Xem tiến trình đơn và chọn bước tiếp theo hợp lệ, có xác nhận khi lưu. |

## Giao diện và tài nguyên

| File | Công dụng |
|---|---|
| `wwwroot/css/bookstore.css` | Màu sắc, bố cục, thẻ sách và kích thước đáp ứng màn hình của toàn bộ cửa hàng. |
| `wwwroot/css/management.css` | Bố cục và màu khu vực Admin, bảng, biểu mẫu, menu và giao diện di động. |
| `wwwroot/js/site.js` | Chuyển gợi ý đọc, xác nhận thao tác và vẽ bìa tạm theo tên khi ảnh thiếu hoặc lỗi. |
| `wwwroot/images/brand.svg` | Biểu trưng sách mở dùng trên đầu trang và tab trình duyệt. |
| `wwwroot/images/forest.svg` | Minh họa núi rừng ở trang chủ và biểu mẫu tài khoản. |
| `wwwroot/images/cover.svg` | Ảnh bìa dự phòng khi không có ảnh hợp lệ. |
| `wwwroot/favicon.ico` | Biểu tượng trang mặc định cũ. |

## CSS cũ được giữ để đối chiếu, không nạp trong layout mới

| File | Công dụng |
|---|---|
| `wwwroot/css/store-v2.css` | Thiết kế cửa hàng bạn đang chỉnh trước khi nâng cấp, vẫn giữ nguyên file gốc. |
| `wwwroot/css/site.css` | Kiểu dáng mặc định của mẫu ASP.NET. |
| `wwwroot/css/admin.css` | Khung quản trị cũ. |
| `wwwroot/css/Dashboard.css` | Bảng tổng quan cũ. |
| `wwwroot/css/products.css` | Danh sách sản phẩm cũ. |
| `wwwroot/css/create.css` | Trang thêm sản phẩm cũ. |
| `wwwroot/css/edit.css` | Trang sửa sản phẩm cũ. |
| `wwwroot/css/delete.css` | Trang xác nhận xóa sản phẩm cũ. |
| `wwwroot/css/details.css` | Trang chi tiết sản phẩm cũ. |
| `wwwroot/css/customers.css` | Danh sách khách hàng cũ. |
| `wwwroot/css/register.css` | Trang đăng ký cũ. |
