# Hệ thống Quản lý Bình bầu Tín nhiệm

## Yêu cầu
- Windows 10/11
- SQL Server (Express) và SSMS
- Visual Studio 2019/2022 (.NET Framework 4.7.2)

## Cài đặt Database
1. Mở SSMS, kết nối SQL Server.
2. Mở file `Database/CreateDatabase.sql`, chạy toàn bộ script.
3. Cơ sở dữ liệu `BinhBauTinNhiem` sẽ được tạo tự động.

## Chạy ứng dụng
1. Mở file `BinhBauTinNhiem.sln` bằng Visual Studio.
2. Kiểm tra connection string trong `DAO/DataProvider.cs` (hoặc `App.config`).
3. Build (Ctrl+Shift+B) và chạy (F5).
4. Đăng nhập với tài khoản mẫu: `bantochuc01` / `Admin@123`.