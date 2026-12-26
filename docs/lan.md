# Chạy BobaShop trong mạng LAN

Từ thư mục gốc, cấu hình PostgreSQL và JWT như khi chạy cục bộ. Trên máy chủ chạy

```powershell
dotnet run --project src/Presentation/BobaShop.WebAPI --launch-profile http --urls http://0.0.0.0:5227
```

Cho phép TCP 5227 từ mạng riêng cần dùng. Trên máy khách thay IP ví dụ bằng IP LAN của máy chủ.

```powershell
dotnet run --project src/Presentation/Clients/BobaShop.AdminApp -- --api http://192.168.1.10:5227
dotnet run --project src/Presentation/Clients/BobaShop.CustomerApp -- --api http://192.168.1.10:5227
```

Mặc định cả hai client dùng http://localhost:5227. Chỉ dùng HTTP trong mạng thử nghiệm tin cậy vì dữ liệu đăng nhập không được mã hóa trên đường truyền.
