# Báo cáo EDA — Coffee Sales Dataset (`ihelon/coffee-sales`)

## 1. Tổng quan & đối chiếu với `docs/data/coffee-sales-b2-eda.md`

| Chỉ số | `index_1.csv` | `index_2.csv` | Đối chiếu `coffee-sales-b2-eda.md` |
|---|---:|---:|---|
| Số dòng (giao dịch) | 3,636 | 262 | Khớp (3.636 / 262) |
| Số cột | 6 | 5 | Khớp (`index_1` có thêm `card`) |
| Khoảng thời gian | 01/03/2024 – 23/03/2025 | 08/02/2025 – 23/03/2025 | Khớp |
| Thanh toán tiền mặt (`cash`) | 89 | 80 | Khớp (89 / 80) |
| Thanh toán thẻ (`card`) | 3,547 | 182 | Khớp (3.547 / 182) |
| Số dòng thiếu `card` | 89 | N/A | Khớp |
| Dòng trùng hoàn toàn / trùng khóa | 0 / 0 | 2 / 2 | Khớp (0/0 và 2/2) |
| Số món sau chuẩn hóa | 8 | 30 | Khớp (8 / 30; giao nhau 5 món) |
| `money` lỗi / `datetime` lỗi | 0 / 0 | 0 / 0 | Khớp (0 / 0) |

> **Quy tắc ẩn danh:** `card` chỉ là định danh đại diện cho khách hàng trong `index_1.csv`. Không in mã thẻ gốc, không gán khách vãng lai (`cash`) thành một user, không nhập trực tiếp vào DB BobaShop.

## 2. Schema và kiểu dữ liệu

- **`index_1.csv`**: `date` (object), `datetime` (object), `cash_type` (object), `card` (object), `money` (float64), `coffee_name` (object)
- **`index_2.csv`**: `date` (object), `datetime` (object), `cash_type` (object), `money` (float64), `coffee_name` (object)

## 3. Phân tích hành vi khách hàng & Collaborative Filtering (`index_1.csv`, giao dịch có `card`)

| Chỉ số | Giá trị thực đo |
|---|---:|
| Số giao dịch có `card` | 3,547 |
| Số khách hàng định danh (`card` distinct) | 1,316 |
| Số sản phẩm | 8 |
| Số cặp `(user, item)` duy nhất | 1,792 / 10,528 |
| **User-Item Matrix Density** | **17.02%** |
| **Matrix Sparsity** | **82.98%** |
| Giao dịch / khách (min / median / mean / p90 / max) | 1 / 1.0 / 2.70 / 4.0 / 129 |
| Repeat purchase rate (theo khách hàng `>= 2` lần) | 41.4% (545 / 1,316) |
| Tỷ lệ giao dịch quay lại (sau lần đầu) | 62.9% |
| Khách mua `>= 2` giao dịch | 545 (41.4%) |
| Khách mua `>= 3` giao dịch | 251 (19.1%) |
| Khách mua `>= 5` giao dịch | 121 (9.2%) |
| Khách mua `>= 10` giao dịch | 52 (4.0%) |
| Khách chỉ mua 1 loại đồ uống | 978 (74.3%) |
| Khách mua nhiều loại đồ uống (`>= 2`) | 338 (25.7%) |
| Số món khác nhau trung bình / khách | 1.36 |
| Khoảng cách giữa 2 lần mua (median / mean / p90 / max ngày) | 1.40 / 9.18 / 21.16 / 339.9 |

## 4. Phân phối sản phẩm bán chạy

### `index_1.csv` (toàn bộ 8 món)
| Món | Số giao dịch | Tỷ lệ |
|---|---:|---:|
| Americano with Milk | 824 | 22.7% |
| Latte | 782 | 21.5% |
| Americano | 578 | 15.9% |
| Cappuccino | 501 | 13.8% |
| Cortado | 292 | 8.0% |
| Hot Chocolate | 282 | 7.8% |
| Cocoa | 243 | 6.7% |
| Espresso | 134 | 3.7% |

### `index_2.csv` (Top 10 / 30 món)
| Món | Số giao dịch | Tỷ lệ |
|---|---:|---:|
| Americano with milk | 44 | 16.8% |
| Latte | 24 | 9.2% |
| Irish whiskey | 21 | 8.0% |
| Espresso | 18 | 6.9% |
| Coffee with Irish whiskey | 16 | 6.1% |
| Cappuccino | 16 | 6.1% |
| Tea | 16 | 6.1% |
| Irish whiskey with milk | 15 | 5.7% |
| Americano | 15 | 5.7% |
| Double Irish whiskey | 12 | 4.6% |

## 5. Biểu đồ trực quan (`ml/reports/figures/`)

- `product_popularity.png`
- `purchase_frequency.png`
- `repeat_purchase_distribution.png`
- `transactions_over_time.png`
- `user_item_heatmap.png`
- `customer_activity_distribution.png`

## 6. Kết luận khả năng dùng cho ALS

- `index_1.csv` đủ tín hiệu collaborative filtering cho **Model A** (benchmark & nghiên cứu): 1,316 user, 1,792 cặp tương tác, 338 user mua nhiều hơn 1 món.
- Do catalog `index_1.csv` chỉ có 8 món và 74.3% khách chỉ mua 1 loại đồ uống, Model A cần đánh giá tại `K = 3, 5` với `factors` nhỏ (`2, 4, 8`).
- `index_2.csv` thiếu `card`, chỉ dùng cho EDA/popularity.
