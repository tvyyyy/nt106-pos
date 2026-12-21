# Báo cáo khảo sát Catalog BobaShop

- **Nguồn dữ liệu khảo sát:** `postgresql`
- Chỉ có trong DB: Trà sữa trân châu, Trà vải
- Thiếu so với seed: Không
- Dự kiến thêm 0 danh mục và 0 món, tổng 44 món.
- **Tổng số danh mục:** 7
- **Tổng số sản phẩm:** 44
- **Sản phẩm trùng tên chuẩn hóa trong catalog:** 0

## Phân bổ theo danh mục
| Danh mục | Số sản phẩm |
|---|---:|
| Chocolate & Ca cao | 2 |
| Cà phê | 11 |
| Sữa chua & đặc biệt | 5 |
| Trà nguyên bản | 4 |
| Trà sữa | 9 |
| Trà trái cây | 7 |
| Đá xay | 6 |

## Danh sách sản phẩm hiện tại
| ProductID | Mã seed | ProductName | CategoryID | CategoryName | Price (VNĐ) | IsAvailable | ImageURL |
|---:|---|---|---:|---|---:|:---:|---|
| 1 | — | Trà sữa trân châu | 1 | Trà sữa | 35,000 | True |  |
| 2 | TS04 | Trà sữa matcha | 1 | Trà sữa | 40,000 | True | /images/products/milktea-2.jpg |
| 3 | TT01 | Trà đào cam sả | 2 | Trà trái cây | 38,000 | True | /images/products/fruittea-1.jpg |
| 4 | — | Trà vải | 2 | Trà trái cây | 36,000 | True |  |
| 5 | TS01 | Trà sữa trân châu đường đen | 1 | Trà sữa | 35,000 | True | /images/products/milktea-1.jpg |
| 6 | TS02 | Trà sữa truyền thống | 1 | Trà sữa | 30,000 | True | /images/products/milktea-2.jpg |
| 7 | TS03 | Hồng trà sữa | 1 | Trà sữa | 32,000 | True | /images/products/milktea-1.jpg |
| 8 | TS05 | Trà sữa khoai môn | 1 | Trà sữa | 36,000 | True | /images/products/milktea-1.jpg |
| 9 | TS06 | Trà sữa Thái xanh | 1 | Trà sữa | 34,000 | True | /images/products/milktea-2.jpg |
| 10 | TS07 | Trà sữa oolong nướng | 1 | Trà sữa | 38,000 | True | /images/products/milktea-1.jpg |
| 11 | TS08 | Trà sữa socola | 1 | Trà sữa | 36,000 | False | /images/products/milktea-2.jpg |
| 12 | TT02 | Trà vải hoa hồng | 2 | Trà trái cây | 36,000 | True | /images/products/fruittea-2.jpg |
| 13 | TT03 | Trà dâu tằm | 2 | Trà trái cây | 36,000 | True | /images/products/fruittea-1.jpg |
| 14 | TT04 | Trà chanh dây | 2 | Trà trái cây | 34,000 | True | /images/products/fruittea-2.jpg |
| 15 | TT05 | Trà xoài nhiệt đới | 2 | Trà trái cây | 38,000 | True | /images/products/fruittea-1.jpg |
| 16 | TT06 | Trà ổi hồng | 2 | Trà trái cây | 38,000 | True | /images/products/fruittea-2.jpg |
| 17 | CF01 | Cà phê sữa đá | 3 | Cà phê | 29,000 | True | /images/products/coffee-1.jpg |
| 18 | CF02 | Cà phê đen đá | 3 | Cà phê | 25,000 | True | /images/products/coffee-1.jpg |
| 19 | CF03 | Bạc xỉu | 3 | Cà phê | 32,000 | True | /images/products/coffee-1.jpg |
| 20 | CF04 | Cà phê muối | 3 | Cà phê | 35,000 | True | /images/products/coffee-1.jpg |
| 21 | CF05 | Cappuccino | 3 | Cà phê | 42,000 | True | /images/products/coffee-1.jpg |
| 22 | CF06 | Cold brew cam | 3 | Cà phê | 45,000 | True | /images/products/coffee-1.jpg |
| 23 | DX01 | Matcha đá xay | 4 | Đá xay | 45,000 | True | /images/products/iceblended-1.jpg |
| 24 | DX02 | Socola đá xay | 4 | Đá xay | 45,000 | True | /images/products/iceblended-1.jpg |
| 25 | DX03 | Cookie & Cream đá xay | 4 | Đá xay | 48,000 | True | /images/products/iceblended-1.jpg |
| 26 | DX04 | Xoài đá xay | 4 | Đá xay | 42,000 | True | /images/products/iceblended-1.jpg |
| 27 | DX05 | Dâu đá xay | 4 | Đá xay | 42,000 | True | /images/products/iceblended-1.jpg |
| 28 | DX06 | Cà phê đá xay | 4 | Đá xay | 42,000 | True | /images/products/iceblended-1.jpg |
| 29 | TN01 | Trà đen | 5 | Trà nguyên bản | 22,000 | True | /images/products/puretea-1.jpg |
| 30 | TN02 | Trà xanh nhài | 5 | Trà nguyên bản | 22,000 | True | /images/products/puretea-1.jpg |
| 31 | TN03 | Oolong | 5 | Trà nguyên bản | 25,000 | True | /images/products/puretea-1.jpg |
| 32 | TN04 | Trà gạo lứt | 5 | Trà nguyên bản | 25,000 | False | /images/products/puretea-1.jpg |
| 33 | SC01 | Sữa chua trân châu | 6 | Sữa chua & đặc biệt | 35,000 | True | /images/products/yogurt-1.jpg |
| 34 | SC02 | Sữa chua dâu | 6 | Sữa chua & đặc biệt | 38,000 | True | /images/products/yogurt-1.jpg |
| 35 | SC03 | Sữa tươi trân châu đường đen | 6 | Sữa chua & đặc biệt | 38,000 | True | /images/products/special-1.jpg |
| 36 | SC04 | Yakult đào | 6 | Sữa chua & đặc biệt | 38,000 | True | /images/products/yogurt-1.jpg |
| 37 | SC05 | Sữa chua xoài | 6 | Sữa chua & đặc biệt | 38,000 | True | /images/products/yogurt-1.jpg |
| 38 | CF07 | Americano sữa | 3 | Cà phê | 39,000 | True |  |
| 39 | CF08 | Latte | 3 | Cà phê | 45,000 | True |  |
| 40 | CF09 | Americano | 3 | Cà phê | 35,000 | True |  |
| 41 | CF10 | Cortado | 3 | Cà phê | 42,000 | True |  |
| 42 | CF11 | Espresso | 3 | Cà phê | 30,000 | True |  |
| 43 | CC01 | Chocolate nóng | 7 | Chocolate & Ca cao | 45,000 | True |  |
| 44 | CC02 | Ca cao | 7 | Chocolate & Ca cao | 39,000 | True |  |
