# Dữ liệu đầu vào ALS

Ma trận CSR có hàng là khách, cột là món. Số cặp chỉ tính trên train. Khách đủ ngưỡng có ít nhất 3 đơn train và ít nhất một món test từng có trong train của toàn bộ khách.

| Nguồn | Cách chia | Kích thước | Cặp | Đơn train / validation / test | Khách test | Có lịch sử và món đã biết | Đủ ngưỡng | Khách mới | Món test mới |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|
| coffee_sales | temporal | 1316 × 8 | 1555 | 2837 / 355 / 355 | 120 | 12 | 4 | 108 | 0 |
| coffee_sales | last_order | 1316 × 8 | 1518 | 2751 / 251 / 545 | 545 | 545 | 121 | 0 | 0 |
| bobashop | temporal | 50 × 44 | 362 | 424 / 53 / 54 | 29 | 26 | 26 | 1 | 4 |
| bobashop | last_order | 50 × 44 | 377 | 457 / 35 / 39 | 39 | 36 | 32 | 0 | 2 |
| synthetic | temporal | 1000 × 44 | 6889 | 12000 / 1500 / 1500 | 532 | 520 | 488 | 12 | 0 |
| synthetic | last_order | 1000 × 44 | 7080 | 13515 / 700 / 785 | 785 | 785 | 624 | 0 | 0 |

## Quy ước

- Dùng temporal cho benchmark chính. Chia theo thời gian chung 80/10/10, giữ nguyên đơn và các mốc trùng nhau. last_order giữ đơn cuối cho khách có ít nhất 2 đơn, áp chót cho validation nếu có ít nhất 3. Cách thứ hai chỉ dùng để khảo sát vì khách khác có thể có dữ liệu muộn hơn.
- Coffee Sales dùng một giao dịch làm một sự kiện, giữ giờ gốc, loại 89 dòng thiếu card. Mã khách ẩn danh chỉ ổn định trong cùng snapshot. index_2 thiếu card nên không tham gia ALS.
- BobaShop là dữ liệu demo, chỉ lấy Customer và Completed tại thời điểm xuất. Thời gian chia dựa vào CreatedAt vì thiếu thời điểm hoàn tất. Các dòng cùng món trong một đơn được cộng số lượng.
- Synthetic là dữ liệu mô phỏng riêng theo catalog đang bán. Không dùng để kết luận hiệu quả trên khách thật.
- Mapping JSON theo thứ tự chỉ số bắt đầu từ 0. Cột trống hoặc hàng trống cần fallback. Các cờ trong validation/test đều đối chiếu với train.
- train.npz lưu tổng số lượng. confidence.npz lưu 1 + 10 × ln(1 + số lượng) cho ô có tương tác. Khi đưa ma trận confidence vào implicit, đặt alpha của thư viện bằng 1. Mỗi lần tuning phải tính lại từ train.npz.
