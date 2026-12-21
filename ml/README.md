# BobaShop Recommendation System (ML)

Thư mục phục vụ huấn luyện, đánh giá và xuất gợi ý (Implicit ALS) cho BobaShop.

## Cài đặt môi trường (Windows)

```powershell
py -3.11 -m venv ml\.venv
ml\.venv\Scripts\python.exe -m pip install -r ml\requirements.txt
```

## Giai đoạn 1: Tải dữ liệu & EDA Coffee Sales

```powershell
ml\.venv\Scripts\python.exe ml\src\download_data.py
ml\.venv\Scripts\python.exe ml\src\eda.py
ml\.venv\Scripts\python.exe ml\src\catalog_mapping.py
```

Chạy từ thư mục gốc. Để chọn PostgreSQL demo, đặt PGDATABASE, PGHOST, PGPORT, PGUSER và PGPASSWORD trong môi trường tiến trình. Khi thiếu PGDATABASE, script đọc User Secrets của WebAPI. Mã thoát 2 cho biết còn món thiếu hoặc trùng. Chỉ dùng file `ml/data/processed/product_id_mapping.csv` sau khi chạy thành công với đúng database.

### Đồng bộ catalog ngày 16/12/2026

Trước đồng bộ, database demo `bobashop-demo-20261215` có 601 đơn, 6 danh mục và 37 món. Cappuccino (ID 21) khớp 501 giao dịch, trong đó 486 giao dịch có mã thẻ. Trà sữa trân châu và Trà vải chỉ có trong database. Bổ sung bảy món còn thiếu sẽ đưa tổng số lên 44 món thuộc 7 danh mục.

Đã đồng bộ 7 món, đạt 44 món (42 đang bán). Chạy lại thêm 0 dòng. Xem [kết quả kiểm tra](reports/phase1b.md).

Để kiểm tra một database Development đã có schema, cấu hình ConnectionStrings__DefaultConnection cho đúng database và chạy từ gốc repository:

```powershell
dotnet run --project src/Presentation/BobaShop.WebAPI -- --sync-catalog --dry-run
```

Sau khi đối chiếu và sao lưu, bỏ `--dry-run` để thêm các dòng thiếu. Lệnh đồng bộ chạy riêng, bỏ qua migration và seed tự động.

Xem [phân tích giao dịch](reports/eda.md), [catalog](reports/catalog_analysis.md) và [độ phủ](reports/product_mapping_report.md). Cột mapping_status trong [bảng quy đổi](config/product_mapping.csv) mô tả quy tắc đã khai báo. Báo cáo độ phủ kiểm tra tên, danh mục và ProductID thực tế.

### Thiết kế thí nghiệm cho giai đoạn sau

- A dùng các dòng có mã thẻ trong index_1.csv. Chỉ dùng index_2.csv cho thống kê vì thiếu định danh.
- B dùng đơn Completed của BobaShop. Đánh giá riêng trên dữ liệu mô phỏng và giao dịch thực nếu có.
- C dùng chung chỉ số món cho tám cặp đã xác minh. Tách người dùng theo nguồn `coffee:`, `boba:` và `synthetic:`. Chọn trọng số từng nguồn trên tập validation và theo dõi tỷ trọng cà phê trong top K.

So sánh B và C với cùng thời điểm cắt, tập khách, món ứng viên và đơn kiểm thử BobaShop. Khi tính vector cho khách mới bằng fold-in, giữ cố định item factors và chỉ dùng đơn trước thời điểm dự đoán. Dùng gợi ý theo luật cho khách thiếu lịch sử và món chưa có tương tác. Chỉ xuất kết quả cho tài khoản BobaShop đã xác minh.

## Giai đoạn 2

Sau khi mapping thành công, dùng cùng cấu hình PostgreSQL cho lệnh xuất. Dừng nếu bất kỳ lệnh nào trả mã lỗi.

```powershell
ml\.venv\Scripts\python.exe ml\src\export_bobashop.py
ml\.venv\Scripts\python.exe ml\src\generate_synthetic.py --users 1000 --orders 15000 --seed 42 --end 2026-12-16
ml\.venv\Scripts\python.exe ml\src\preprocess.py --alpha 10
```

Xem [thống kê và quy ước chia tập](reports/preprocessing.md). Dữ liệu trong `ml/data/processed/<nguồn>/` gồm mapping khách/món và hai thư mục `temporal`, `last_order`. Dùng mapping cùng phiên bản với ma trận. Dữ liệu mô phỏng dựa trên menu đang bán tại lúc xuất, không mô tả ngày ra mắt thực tế của món.

## Giai đoạn 3: Train & Đánh giá Implicit ALS

Chạy từ thư mục `ml/`:

```powershell
.\.venv\Scripts\python.exe -m src.train --dataset coffee_sales
.\.venv\Scripts\python.exe -m src.train --dataset bobashop
.\.venv\Scripts\python.exe -m src.evaluate --dataset all --report
```

Model và metadata được lưu tại `ml/artifacts/<dataset>/`, báo cáo và biểu đồ lưu tại `ml/reports/model_evaluation.md` và `ml/reports/figures/`.
