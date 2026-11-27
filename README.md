# NhaSachOnline
Giải thích một số thành phần trong cây thư mục của project:
Properties: Thư mục chứa các file cấu hình của ứng dụng, như launchSettings.json, appsettings.json.
wwwroot: Thư mục chứa các file tĩnh như css, js, file hình ảnh.
Controllers: Thư mục chứa các class xử lý các yêu cầu từ người dùng và gọi đến các model và view tương ứng.
Data: Thư mục chứa các file liên quan đến cơ sở dữ liệu.
Models: Thư mục chứa các class đại diện cho các đối tượng trong project.
Views: Thư mục chứa các file Razor (tức là các file có đuôi .cshtml) hiển thị giao diện người dùng. Và chứa các thư mục con tương ứng với các controller.

 

Chuỗi kết nối connection string sử dụng trong project:

"Server=DESKTOP-EJIF44V;
Database=NhaSachOnline;
Trusted_Connection=True;
TrustServerCertificate=true;
MultipleActiveResultSets=true"
Server=DESKTOP-EJIF44V: tên máy chủ hoặc địa chỉ IP của máy chủ SQL Server.
Database=NhaSachOnline: tên cơ sở dữ liệu của bạn.
Trusted_Connection=True: sử dụng Windows Authentication để xác thực với máy chủ SQL Server.
TrustServerCertificate=true: tin tưởng vào chứng chỉ của máy chủ SQL Server khi sử dụng SSL để mã hóa kết nối. Nếu chuỗi kết nối không có TrustServerCertificate=true sẽ gặp lỗi xác thực.
MultipleActiveResultSets=true: cho phép thực hiện nhiều truy vấn trong một kết nối.

 
