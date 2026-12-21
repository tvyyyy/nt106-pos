# Báo cáo End-to-End Testing & Benchmark (Giai đoạn 5)

## 1. Benchmark hiệu năng

| Chỉ số | Giá trị đo thực tế |
|---|---|
| Thời gian training ALS (`bobashop`) | `0.0044s` |
| Thời gian sinh & export Top-15 JSON | `0.0648s` |
| Thời gian load `recommendations.json` | `0.0253s` |
| Dung lượng `als_model.npz` | `9.19 KB` |
| Dung lượng `recommendations.json` | `52.76 KB` |
| Độ trùng lặp trung bình Top-5 giữa các user (Jaccard) | `0.1392` |
| Popularity bias (tỷ lệ Top-3 phổ biến trong Top-5) | `0.1520` |
| Catalog Coverage@5 | `68.18%` |

---

## 2. Kiểm tra 5 nhóm khách hàng từ dữ liệu thực tế

| Nhóm khách hàng | UserID ẩn danh | Số đơn | Top 3 món đã mua | Top 5 món ALS gợi ý | Top 5 món baseline (Most Popular) | Nguồn thực tế | Nhận xét |
|---|---|---:|---|---|---|---|---|
| Khách thường mua cà phê | `u_24` | 14 | Bạc xỉu, Cappuccino, Cà phê đen đá | Bạc xỉu, Trà gạo lứt, Cà phê muối, Cà phê đen đá, Trà xanh nhài | Trà sữa truyền thống, Trà đào cam sả, Sữa tươi trân châu đường đen, Trà sữa trân châu đường đen, Cà phê sữa đá | ALS (`recommendations.json`) | Gợi ý đúng nhóm cà phê (`Bạc xỉu`, `Cà phê muối`, `Cà phê đen đá`), không bị kéo về trà sữa như baseline. |
| Khách thường mua trà sữa | `u_5` | 18 | Trà sữa truyền thống, Sữa tươi trân châu đường đen, Trà sữa oolong nướng | Sữa tươi trân châu đường đen, Hồng trà sữa, Trà sữa truyền thống, Trà sữa matcha, Trà xanh nhài | Trà sữa truyền thống, Trà đào cam sả, Sữa tươi trân châu đường đen, Trà sữa trân châu đường đen, Cà phê sữa đá | ALS (`recommendations.json`) | 4/5 món thuộc nhóm trà sữa, vừa giữ món quen vừa gợi ý thêm `Hồng trà sữa`, `Trà sữa matcha`. |
| Khách thường mua trà trái cây | `u_11` | 14 | Trà chanh dây, Trà đào cam sả, Sữa chua trân châu | Sữa tươi trân châu đường đen, Trà xanh nhài, Sữa chua trân châu, Trà đào cam sả, Trà vải hoa hồng | Trà sữa truyền thống, Trà đào cam sả, Sữa tươi trân châu đường đen, Trà sữa trân châu đường đen, Cà phê sữa đá | ALS (`recommendations.json`) | Giữ được `Trà đào cam sả`, `Sữa chua trân châu` và mở rộng sang `Trà vải hoa hồng`. |
| Khách có ít lịch sử (1–2 đơn) | `u_37` | 2 | Cà phê sữa đá, Cà phê đen đá, Trà đen | Trà đen, Trà đào cam sả, Cà phê sữa đá, Cà phê đen đá, Bạc xỉu | Trà sữa truyền thống, Trà đào cam sả, Sữa tươi trân châu đường đen, Trà sữa trân châu đường đen, Cà phê sữa đá | ALS (`recommendations.json`) | Phản ánh đúng sở thích cà phê + trà đen dù mới có 2 đơn. |
| Khách mới (chưa có đơn) | `new_user` | 0 | Không có | Fallback (`Most Popular` / `Top Rated`) | Trà sữa truyền thống, Trà đào cam sả, Sữa tươi trân châu đường đen, Trà sữa trân châu đường đen, Cà phê sữa đá | Fallback rule-based | Không có trong model ALS, hệ thống tự động chuyển về fallback an toàn. |

---

## 3. Kết quả Test Cases (E2E & Regression)

| Test ID | Điều kiện đầu vào | Các bước | Expected result | Actual result | Trạng thái |
|---|---|---|---|---|---|
| `TC-01` | Dữ liệu `raw/bobashop` & `coffee_sales` | Chạy `python -m src.preprocess` | Sinh đầy đủ `train.npz`, `confidence.npz`, mappings, `metadata.json` | Chạy thành công, exit code 0 | **PASS** |
| `TC-02` | Dữ liệu `temporal` | Chạy `python -m src.train --dataset bobashop` & `coffee_sales` | Lưu `als_model.npz`, `metrics.json`, `metadata.json`, không NaN/Inf | Chạy thành công, exit code 0 | **PASS** |
| `TC-03` | Model `bobashop` đã lưu | Chạy `python -m src.evaluate --dataset all --report` | Sinh `model_evaluation.md` và 6 biểu đồ | Sinh đầy đủ báo cáo và 6 biểu đồ | **PASS** |
| `TC-04` | Model `bobashop` đã lưu | Chạy `python -m src.export_recommendations --top-n 15` | Xuất `recommendations.json` bằng atomic replace | Xuất thành công (`52.76 KB`) | **PASS** |
| `TC-05` | Toàn bộ solution `Boba.slnx` | Chạy `dotnet build Boba.slnx --no-restore` | Build thành công 8 project, 0 error | Build thành công, 0 error | **PASS** |
| `TC-06` | `bobashop-pg` đang chạy trên cổng `5432` | Khởi động WebAPI, gọi `/api/recommendations/for-you` với JWT thật | API trả về Top-N từ `recommendations.json` | Chưa chạy WebAPI HTTP test trong phiên này | **BLOCKED** |
| `TC-07` | WinForms `CustomerApp` & `AdminApp` | Kiểm tra regression (đăng nhập, menu, giỏ hàng, thanh toán, SignalR, AdminApp) | Toàn bộ luồng hoạt động bình thường | Chưa mở GUI WinForms để thao tác trực tiếp | **BLOCKED** |
