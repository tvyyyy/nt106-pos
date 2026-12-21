# Kiểm tra mở rộng menu ngày 16/12/2026

Kiểm tra trên PostgreSQL demo cổng 55432 và Web API local cổng 55227. Đã đọc toàn bộ bản sao lưu bằng pg_restore xuất SQL vào /dev/null. Chưa phục hồi thử lên database khác.

| Test | Kết quả | Quan sát |
|---|---|---|
| TC01–02 CSV | PASS | 3.636 và 262 dòng, 8 và 30 tên món chuẩn hóa |
| TC03 Cappuccino | PASS | Giữ ID 21 |
| TC04–06 Đồng bộ | PASS | Lần đầu thêm 7 món và 1 danh mục. Lần hai không thêm dòng nào. MenuPage lọc danh mục mới trả đúng ID 43 và 44 |
| TC07 Đơn cũ | PASS | Dấu kiểm tra toàn bộ 601 đơn và 822 chi tiết trùng nhau trước và sau |
| TC08–09 Mapping | PASS | 8/8 món, 3.636/3.636 giao dịch, 3.547/3.547 giao dịch có định danh |
| TC10–12 Menu | PASS | API và MenuPage tải 42 món đang bán. Tìm được cả 7 món mới theo tên và kiểm tra giá size S |
| TC13–15 Chi tiết và giỏ | PASS | Gọi API chi tiết và khởi tạo form cho từng món thiếu ảnh. Handler thêm vào giỏ tạo 7 dòng size M, mỗi dòng cộng 5.000đ. CartForm render được |
| TC16 Gợi ý | PASS | Popular và New trả HTTP 200. Chưa kiểm thử endpoint cá nhân hóa bằng JWT |
| TC17 Build | PASS | Boba.slnx có 0 lỗi, 30 cảnh báo |
| TC18 Git | PASS | Không có tệp stage. Dump, CSV giao dịch, mapping ID và ma trận được Git bỏ qua |

Kiểm thử WinForms ở mức control trong tiến trình thử nghiệm. Chưa kiểm tra bố cục trực quan ở các mức DPI hoặc gửi đơn thanh toán.
