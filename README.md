# HR Management Mobile

Ứng dụng Android quản lý nhân sự được xây dựng bằng .NET MAUI, C# và XAML. Dự án mobile dùng chung các lớp nghiệp vụ và dữ liệu của hệ thống HR Management, nhưng có giao diện dành riêng cho điện thoại.

## Tính năng

- Tạo tài khoản quản trị ban đầu và đăng nhập.
- Xem tổng quan nhân sự.
- Quản lý nhân viên: tạo, chỉnh sửa, xem hồ sơ, tìm kiếm và lọc.
- Quản lý phòng ban và chức danh.
- Theo dõi thông tin tổ chức và quá trình công tác của nhân viên.

## Công nghệ và cấu trúc

- .NET MAUI, C#, XAML và MVVM.
- Dữ liệu cục bộ lưu bằng SQLite trong vùng dữ liệu riêng của ứng dụng Android.
- Không đồng bộ dữ liệu với ứng dụng Desktop.
- Dự án sử dụng các project dùng chung nằm cạnh thư mục này: `HrManagement.Domain`, `HrManagement.Application` và `HrManagement.Infrastructure`.

## Yêu cầu để build

- .NET 9 SDK và workload `maui-android`.
- Android SDK và Java JDK.
- Mở terminal tại thư mục gốc của solution/repository để chạy lệnh build.

Nếu Android SDK/JDK của bạn nằm ở vị trí khác, hãy thay các đường dẫn trong lệnh bên dưới.

## Build APK

Trong PowerShell:

```powershell
dotnet publish .\HrManagement.Mobile\HrManagement.Mobile.csproj `
  -f net9.0-android `
  -c Release `
  -p:AndroidPackageFormats=apk `
  -p:AndroidSdkDirectory=C:\android-sdk `
  -p:JavaSdkDirectory=C:\jdk
```

APK được tạo tại:

```text
HrManagement.Mobile\bin\Release\net9.0-android\publish\com.quocdat247.hrmanagement.mobile-Signed.apk
```

APK dùng để cài thử trên Android. Khi cài qua file tải về, Android có thể yêu cầu cho phép cài ứng dụng từ nguồn đó.
