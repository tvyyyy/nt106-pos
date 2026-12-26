# BobaShop · Đối chiếu giao diện giai đoạn 0

Mở trực tiếp các file HTML bằng Edge hoặc Chrome trong bản checkout này. Không cần server, Node hay Internet. Mỗi bản minh họa cùng một giỏ có hai ly và đơn #1048. Tên, giá và trạng thái trong bản vẽ chỉ minh họa bố cục. Các thao tác mua hàng và quản lý chưa được nối.

| Hướng | CustomerApp | AdminApp | Đánh đổi tại 1024 × 640 |
|---|---|---|---|
| A · Trà dâu | [Thực đơn](a-customer.html) | [Đơn hàng](a-admin.html) | Điều hướng ngang, ba món mỗi hàng. Giỏ chi tiết mở theo yêu cầu. Danh sách đơn rộng hơn chi tiết. |
| B · Xanh trà | [Thực đơn](b-customer.html) | [Đơn hàng](b-admin.html) | Điều hướng dọc, hai món mỗi hàng và giỏ cạnh thực đơn. Admin có thêm chiều ngang để đọc chi tiết. |

Ảnh lấy từ CustomerApp/Resources/Products, font từ ClientNetworkLogic/Theme/Fonts, SVG nằm trong HTML. Hai phương án dùng chung pos.css. Giữ cấu trúc thư mục khi mở. Mỗi app có thể chọn một hướng khác nhau.

## Bố cục và quy tắc trình bày

```text
A  BobaShop   Thực đơn   Khám phá   Đơn của tôi    Tài khoản
   Tên màn                            Tìm kiếm       Giỏ hàng
   Danh mục                  hoặc    Trạng thái
   Ly lớn     Ly lớn     Ly lớn      Danh sách  |  Chi tiết

B  BobaShop | Tên màn                  Tìm kiếm
   Điều     | Danh mục                  | Phiếu tính tiền
   hướng    | Ảnh món      Ảnh món      | Dòng món
   dọc      | Ảnh món      Ảnh món      | Tổng và thao tác chính
```

- Nền sữa #fffaf2, giấy #fffefa, chữ cacao #352523, đường kẻ #e7dfd5. Mỗi bản chỉ dùng một màu nhấn, dâu #a32750 hoặc xanh trà #135541.
- Be Vietnam Pro cho nhãn, giá và nội dung. Baloo 2 đậm cho thương hiệu và tiêu đề A. Tên món canh trái, tiền trên phiếu canh phải, số dùng độ rộng đồng nhất.
- A dùng vòm ảnh làm dấu nhận diện, bỏ khung bao từng thẻ. B dành màu đậm cho thanh điều hướng và dùng mép giấy xé để xác định vùng hóa đơn. Tránh lặp lại viền và bóng trên từng món.

## Đối chiếu CustomerApp

Đường dẫn tính từ src/Presentation/Clients/BobaShop.CustomerApp. Các đường API bên dưới tính từ /api. Cột cuối là giai đoạn dự kiến.

| Màn hoặc dialog hiện tại | Chức năng cần giữ | Nguồn dữ liệu và xử lý C# | GĐ |
|---|---|---|---|
| Forms/Auth/LoginForm | Email, mật khẩu, kiểm tra lỗi, ghi nhớ hoặc bỏ nhớ, mở đăng ký và quên mật khẩu, điền lại email sau khi quay về | AuthService, POST auth/login, RememberedLogin dùng DPAPI. C# dùng mật khẩu đã lưu, không gửi lại mật khẩu sang trang | 1 |
| Forms/Auth/RegisterForm | Họ tên, email, điện thoại, mật khẩu, kiểm tra, báo kết quả, về đăng nhập | POST auth/register | 1 |
| Forms/Auth/ForgotPasswordForm | Nhập email, gửi OTP, thông báo kiểm tra thư, nhập mã và mật khẩu mới, quay về đăng nhập | POST auth/forgot-password và auth/reset-password | 1 |
| Forms/Main/CustomerMainForm | Mặc định thực đơn, tìm kiếm chuyển về thực đơn, khám phá, đơn của tôi, số món, hồ sơ, đăng xuất và xóa phiên | Program, SessionManager, CartChanged. Mở từng đích khi triển khai giai đoạn tương ứng | 1–3 |
| Forms/Menu/MenuPage | Tải danh mục, tất cả, lọc tên có chuẩn hóa dấu, số kết quả, cuộn danh mục hai chiều, chọn thẻ | MenuService, GET categories và products, ProductImages, SearchText | 1 |
| Controls/DrinkTile | Xem ảnh, mô tả, giá, mở rộng lựa chọn nhanh S/M/L, đường và đá 0/50/70/100%, tăng giảm, thêm, mở chi tiết | MenuProduct, CartService | 1–2 |
| Services/ProductDetailForm (lớp picProduct) | Ảnh, tên, cỡ, đường, đá, topping khả dụng, ghi chú, số ly, tính tiền, thêm giỏ | GET toppings, OrderApiService, CartService gộp dòng trùng cấu hình và ghi chú | 2 |
| Controls/BillPanel | Số lượng, chọn từng dòng, tăng giảm, tổng đã chọn, mở giỏ hoặc voucher, thanh toán nhanh | CartService.Current, CheckoutForm | 2 |
| Forms/CartForm và Services/CartItemRow | Chọn từng món hoặc tất cả, tăng giảm, xóa dòng, xác nhận xóa hết, cập nhật và quay lại, ghi chú chung, tổng và giảm giá | CartService, chỉ bỏ dòng đã thanh toán sau thành công | 2 |
| Áp mã trong CartForm | Nhập mã, báo lỗi, tính lại số tiền theo món đã chọn | GET vouchers/validate với code và orderAmount | 2 |
| Forms/CheckoutForm | Mang về hoặc tại quán, tải và chọn bàn, ghi chú, tiền mặt hoặc QR demo, kiểm tra đăng nhập, ngăn gửi lặp | GET tables, POST orders. Ghi chú chung hiện ghép vào món đầu | 2 |
| Forms/PaymentDialog.Simulate | Hiện QR, số tiền, hủy hoặc xác nhận mô phỏng trước khi tạo đơn | QRCoder chạy trong C#, VNPayDemo không chuyển tiền | 2 |
| Forms/PaymentDialog.Receipt | Hóa đơn trượt ra, mã, giờ, món và cỡ, giảm giá, tổng, tình trạng thanh toán, hoàn tất | OrderDto trả về sau tạo đơn | 2 |
| Forms/Home/HomePage | Món nổi bật, bán chạy, đánh giá cao, món mới, dành cho bạn, phân trang từng nhóm, chọn món, xem thực đơn | MenuService, RecommendationApiClient, GET recommendations/popular, top-rated, new, for-you và suggestions | 3 |
| Forms/OrderHistoryForm | Quay lại, tìm theo mã, tải lại, danh sách và chi tiết, thời gian, trạng thái, tùy chọn ly, tiền, xác nhận hủy đơn chờ | GET orders và orders/{id}, POST orders/{id}/cancel, OrderSignalRClient | 3 |
| Forms/Profile/ProfileForm | Avatar, tên, email, điện thoại, tuổi, ngày đăng ký, đóng | GET auth/me, IProfileService, chỉ đọc | 3 |
| Controls/MenuChat | Mở đóng, gửi tin, chờ trả lời, lịch sử phiên, gợi ý theo menu, xử lý chậm hoặc lỗi | POST chat, DrinkAdvisor dự phòng trong C# | 3 |

## Đối chiếu AdminApp

Đường dẫn tính từ src/Presentation/Clients/BobaShop.AdminApp.

| Màn hoặc dialog | Chức năng cần giữ hoặc điều chỉnh theo yêu cầu backend | Nguồn | GĐ |
|---|---|---|---|
| Forms/Auth/AdminLoginForm | Email, mật khẩu, báo lỗi, kiểm tra vai trò. Quên mật khẩu hiện chỉ hướng dẫn liên hệ quản trị viên | AdminAuthService, POST auth/login | 1 |
| Forms/Main/AdminMainForm | Tên tài khoản, điều hướng đơn, thực đơn, bàn, báo cáo, đăng xuất về đăng nhập | Program, SessionManager | 1, 4 |
| Forms/AdminOrdersForm | Làm mới, lọc trạng thái, tìm mã đơn hoặc mã khách, chọn đơn, xem thông tin khách, thời gian, từng ly, topping, ghi chú, tổng, nhận pha chế và hoàn tất | GET manager/orders và manager/orders/{id}, PUT manager/orders/{id}/status, SignalR | 4 |
| PromptCancelReason | Nhập lý do không trống, xác nhận hoặc bỏ qua, cập nhật đơn và phản hồi lỗi | PUT cùng route trạng thái | 4 |
| AdminMenuForm.Designer.cs | Tab đồ uống và topping, tìm tên, lọc danh mục và tình trạng bán, làm mới, chọn, thêm, sửa tên, danh mục, giá, mô tả, ngừng và mở bán, xác nhận xóa | GET categories, GET/POST manager/products và manager/toppings, PUT/DELETE theo id | 4 |
| PickImageFile | Chọn ảnh cục bộ, xem trước, hủy chọn qua hộp thoại file. Không lưu đường dẫn máy admin lên server | OpenFileDialog trong host, không upload | 4 |
| Forms/AdminTablesForm | Đếm trạng thái, lọc khu vực và trạng thái, lưới bàn, thông tin đơn và khách, tạo sửa tên, khu vực, sức chứa, ghi chú, đặt trước hoặc trả trống, xác nhận xóa mềm | GET/POST manager/tables, PUT/DELETE theo id. Có khách do server tính từ đơn tại quán, bỏ thao tác tự đặt Occupied cũ | 4 |
| Forms/Main/AdminReportsForm | Hôm nay, 7 ngày, 30 ngày, tháng này, tùy chỉnh từ và đến, áp dụng, tổng thu, số đơn hoàn tất và hủy, biểu đồ, bảng từng ngày và xếp hạng món | GET manager/reports/revenue?from=yyyy-MM-dd&to=yyyy-MM-dd, ngày Việt Nam | 4 |
| ExportCsv | Chọn nơi lưu, hủy hoặc ghi CSV từ báo cáo đã tải | SaveFileDialog và ghi file trong C# | 4 |

## Thành phần dùng chung và phạm vi rà soát

- Cả hai app có thông báo lỗi, xác nhận, trạng thái bận và quay lại. Khi chuyển màn cần giữ dữ liệu cũ nếu yêu cầu thất bại, tách rõ đang tải, rỗng và lỗi. Skeleton, dialog và realtime sẽ được kiểm tra ở giai đoạn triển khai.
- ClientNetworkLogic giữ ApiClient, OrderApiService, OrderSignalRClient, RecommendationApiClient, ApiSettings và SessionManager. Kết nối /hubs/orders nhận OrderCreated và OrderStatusChanged theo quyền. C# giữ JWT, DPAPI, mạng, QR, file và nghiệp vụ. JS chỉ nhận dữ liệu hiển thị qua bridge có danh sách lệnh hợp lệ, kiểm tra nguồn và payload.
- CustomerApp/Form1 là cửa sổ thử gợi ý, AdminApp/OrdersForm là bảng đơn mẫu có làm mới và hủy cục bộ. Hai màn này không nằm trên luồng Program đang chạy. Không đưa thành mục điều hướng. Các control cũ, dịch vụ Fake, PromotionService và API promotions cần đối chiếu tham chiếu lại trước khi xóa ở giai đoạn 5. HomePage nhận promotionService nhưng không có luồng riêng để quản lý khuyến mãi.
- Nền kiểm kê là f2a2702. Đủ route manager trên nhánh này. Trước giai đoạn 4 cần hoàn tất bỏ fallback giả ở ba form cũ, tải category thật, sửa thao tác trạng thái bàn và kiểm thử nghiệp vụ backend. Việc gọi thử CRUD chưa chứng minh hoàn voucher đồng thời hoặc báo cáo với đơn thật.
