# Gợi ý món trong Drink Management POS

WebAPI nhúng AlsItems.json từ dự án Persistence. File chỉ chứa vector món đã chuẩn hóa và điểm dự đoán trung bình theo từng model. Không cần chạy Python khi mở API.

- GET /api/recommendations/suggestions?topN=5 trả về xếp hạng chung.
- GET /api/recommendations/suggestions?productId=27&topN=5 trả về món tương tự. Thay 27 bằng ID từ /api/products trên máy đang dùng.
- GET /api/recommendations/for-you yêu cầu Bearer token. API lấy người dùng từ JWT, dùng số lượng món trong đơn hoàn tất làm trọng số. Nếu có cấu hình AlsRecommendationsPath cho đúng cơ sở dữ liệu, danh sách theo người dùng trong file đó được ưu tiên.

Điểm tương tự là trung bình cosine theo các model có vector khác 0 cho cả hai món. Điểm chung dùng trung bình dự đoán trên người dùng train, chia cho giá trị lớn nhất trong mỗi model. Các điểm này không phải xác suất. Món ngừng bán bị loại khi truy vấn. Món chưa có vector hữu ích vẫn có thể xuất hiện qua các gợi ý dự phòng của trang cá nhân.

## Cập nhật

1. Đồng bộ catalog trên DB phát triển bằng dotnet run --project src/Presentation/BobaShop.WebAPI --launch-profile http -- --sync-catalog. Kiểm tra ID trước khi train.
2. Train cả hai model theo ml/README.md. Tạo catalog.txt UTF-8 từ truy vấn SELECT "ProductID", "ProductName" FROM "Products" bằng psql -At trên DB khớp với product_mapping.json lúc train. Mỗi dòng có dạng ID|Tên món.
3. Từ thư mục gốc, chạy lệnh dưới đây với thư mục chứa bobashop và coffee_sales. Build lại WebAPI rồi kiểm tra bằng PowerShell.

```powershell
ml/.venv/Scripts/python.exe ml/src/export_item_models.py ml/artifacts catalog.txt src/Infrastructure/BobaShop.Persistence/Services/AlsItems.json
./scripts/check-recommendations.ps1
```
