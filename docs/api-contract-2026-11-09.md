# Hợp đồng API cho phạm vi giữa kỳ

Tài liệu này chốt API đăng ký, đăng nhập, đặt lại mật khẩu và trang chủ khách hàng. Các ứng dụng WinForms chỉ gọi Web API. Ví dụ dùng JSON và địa chỉ phát triển hiện tại `http://localhost:5227`.

## Cấu trúc phản hồi chung

Phản hồi thành công:

```json
{
  "success": true,
  "message": "...",
  "data": {}
}
```

Lỗi dùng cùng cấu trúc, `success: false` và `data: null`. Thời gian theo ISO 8601 UTC. OTP 6 chữ số truyền dưới dạng chuỗi để giữ được số 0 ở đầu.

## Xác thực

### `POST /api/auth/register`

Request:

```json
{
  "fullName": "Nguyen Van A",
  "phone": "0901234567",
  "email": "a@example.com",
  "password": "Example123!"
}
```

Trả `201 Created`, `data` gồm `userId`, `fullName`, `phone` và `email`. Sau khi đăng ký, client mở màn đăng nhập; đăng ký chưa tạo phiên đăng nhập.

### `POST /api/auth/login`

Request:

```json
{
  "email": "a@example.com",
  "password": "Example123!"
}
```

Trả `200 OK`, `data` gồm `accessToken`, `tokenType` (`Bearer`), `expiresAt` và `user` (`userId`, `fullName`, `email`, `role`). JWT có claim vai trò; giá trị hiện có là `Customer` và `Admin`.

### `POST /api/auth/forgot-password`

Request:

```json
{
  "email": "a@example.com"
}
```

Luôn trả `200 OK` với cùng thông báo, bất kể email có tồn tại hay không: `Nếu email tồn tại, mã xác nhận sẽ được gửi.` Với tài khoản hợp lệ, gửi OTP 6 chữ số, hết hạn sau 10 phút, chỉ lưu hash, chỉ dùng một lần và giới hạn gửi lại 60 giây. Trong Development có thể dùng LogEmailSender để ghi OTP ra log phục vụ demo.

### `POST /api/auth/reset-password`

Request:

```json
{
  "email": "a@example.com",
  "otp": "012345",
  "newPassword": "NewExample123!"
}
```

Trả `200 OK` khi thành công. Mã sai, hết hạn, đã dùng hoặc không tồn tại trả `400 Bad Request` với thông báo an toàn cho người dùng. Khi đặt lại thành công, đánh dấu token đã dùng và thay password hash.

## Trang chủ khách hàng

### `GET /api/categories`

Trả `200 OK`, `data` là mảng `{ "categoryId": 1, "categoryName": "Trà sữa" }`.

### `GET /api/products?featured=true`

Trả `200 OK`, `data` là mảng `{ "productId": 1, "categoryId": 1, "productName": "Trà sữa trân châu", "price": 35000, "imageUrl": null }`. Chỉ trả món đang bán. ERD hiện chưa có cờ đánh dấu món nổi bật; đến khi nhóm thêm cờ hoặc thống nhất quy tắc chọn món, `featured=true` trả danh sách món đang bán theo `productId` tăng dần để giao diện hiển thị ở khu vực nổi bật.

### `GET /api/promotions`

Trả danh sách banner ưu đãi được tạo từ voucher đang hoạt động, còn lượt sử dụng và chưa hết hạn. `data` gồm `{ "promotionId": 1, "title": "Ưu đãi BOBA10", "description": "Giảm 10% cho đơn từ 50000đ. Nhập mã BOBA10 khi đặt món.", "code": "BOBA10", "expiresAt": "2026-12-31T00:00:00Z" }`. Nếu chưa có voucher hợp lệ, trả mảng rỗng.

## Cấu hình email trong Development

Mặc định `appsettings.Development.json` chọn `Email:Provider=Log` để demo OTP trong log. Để gửi Gmail thật, đặt `Email:Provider=Smtp` qua User Secrets rồi lưu `Email:Username`, `Email:Password` (Google App Password) và `Email:FromAddress` bằng User Secrets. Không commit các giá trị này. SMTP dùng `smtp.gmail.com:587` với STARTTLS.

```powershell
dotnet user-secrets set "Email:Provider" "Smtp" --project src/Presentation/BobaShop.WebAPI
dotnet user-secrets set "Email:Username" "your-address@gmail.com" --project src/Presentation/BobaShop.WebAPI
dotnet user-secrets set "Email:Password" "your-google-app-password" --project src/Presentation/BobaShop.WebAPI
dotnet user-secrets set "Email:FromAddress" "your-address@gmail.com" --project src/Presentation/BobaShop.WebAPI
```

## Quy ước lỗi và client

- Lỗi kiểm tra dữ liệu trả `400 Bad Request`; email hoặc số điện thoại đăng ký bị trùng trả `409 Conflict`.
- Sai thông tin đăng nhập trả `401 Unauthorized` với thông báo chung.
- Client lưu token sau đăng nhập và gửi header `Authorization: Bearer <accessToken>` khi gọi API cần xác thực.
- Màn đăng ký và đặt lại mật khẩu không cần token. API quên mật khẩu không tiết lộ email có tài khoản hay không.
 
## Trợ lý thực đơn

POST /api/chat yêu cầu Authorization Bearer của khách đã đăng nhập. Mỗi tài khoản có 10 lượt mỗi phút, không xếp hàng.

    {"sessionId":"fb80f3f5-fe83-4329-a561-4557eeb24914","message":"Món nào giống Latte?"}

Gửi cùng GUID cho câu hỏi nối tiếp. Tạo GUID mới khi đổi tài khoản. Tin nhắn dài 1–300 ký tự. Phản hồi là ApiResponse<ChatReply>, nội dung hiển thị ở data.text.

    {"success":true,"message":"OK","data":{"text":"..."}}

- 400 nếu tin hoặc GUID không hợp lệ, 401 khi thiếu JWT, 429 khi vượt giới hạn.
- 503 nếu nhà cung cấp lỗi hoặc quá 25 giây. Client dành phần còn lại trong 30 giây cho DrinkAdvisor. Không chuyển 401 hoặc 429 sang gợi ý cục bộ.
- Phiên lưu tối đa 10 tin hỏi đáp trong bộ nhớ theo tài khoản và GUID, hết hạn sau 30 phút không hoạt động. Khởi động lại API sẽ mất phiên. Nội dung công cụ không lưu trong phiên.
- Chỉ dùng search_menu, get_product, get_toppings và get_suggestions. Tối đa 5 lượt model và 4 lần gọi công cụ. Giá gốc chưa gồm phụ phí cỡ và topping. Không có công cụ ghi đơn.
- Câu hỏi về thành phần, caffeine hay dị ứng được chuyển cho nhân viên. Không dùng chatbot để xác nhận an toàn thực phẩm.

### Chạy Ollama

Docker Desktop chạy Linux containers. Chạy từ PowerShell trên máy WebAPI.

    docker run -d --name nt106-ollama -p 127.0.0.1:11434:11434 -v nt106-ollama:/root/.ollama -e OLLAMA_NUM_PARALLEL=1 -e OLLAMA_CONTEXT_LENGTH=4096 ollama/ollama:0.11.10
    docker exec nt106-ollama ollama pull qwen3:1.7b
    docker exec nt106-ollama ollama pull all-minilm

Nếu đã có container, chỉ cần docker start nt106-ollama. Chat:Provider=Ollama dùng endpoint loopback tương thích OpenAI, không cần API key. Chat:Model và Chat:EmbeddingModel phải trùng tên model đã tải. Khi tìm theo vị, tên món, danh mục và mô tả được nhúng trong RAM, so sánh cosine. Không cần migration. Tên và mô tả mới được cập nhật ở lần tìm ngữ nghĩa tiếp theo.

Tùy chọn OpenAI dùng Chat:Provider=OpenAI, Chat:Model=gpt-4.1-mini và Chat:EmbeddingModel=text-embedding-3-small. Cấu hình OpenAI:ApiKey qua user-secrets của WebAPI. Khi chọn dịch vụ ngoài, tin nhắn và dữ liệu món có thể rời máy và phát sinh chi phí. Không có chuyển tự động từ Ollama lên cloud.

### Đánh giá

Chạy dotnet test tests/BobaShop.Chat.Tests. Dùng PowerShell 7 chạy tests/BobaShop.Chat.Tests/evaluate.ps1 với JWT thử nghiệm. Bộ 30 câu trong vietnamese-questions.json chia theo phiên. Đối chiếu thủ công kết quả với /api/products, giá, trạng thái bán, công cụ ALS, tính liên tục của hội thoại và phản hồi từ chối. HTTP 200 không đồng nghĩa trả lời đúng.

### Cách trả lời ở chế độ Ollama

Tra giá, topping, món rẻ nhất, câu hỏi theo thứ tự và các điều kiện xác định được xử lý trực tiếp từ dữ liệu đang bán. Gợi ý tương tự dùng ALS và ưu tiên cùng danh mục. Với câu hỏi khẩu vị, lớp phân loại trong [ml/chat](../ml/chat/README.md) dùng vector Qwen3 cùng điểm khớp mô tả và tìm kiếm ngữ nghĩa. Khi có nhiều ứng viên phù hợp, model có thể chọn vị trí ưu tiên. Không đưa văn bản tự sinh chưa kiểm tra trực tiếp vào giao diện. Câu hỏi còn mơ hồ dùng lựa chọn ID có cấu trúc. Phiên lưu ID theo đúng thứ tự đã hiển thị và ngân sách cho câu hỏi nối tiếp.
