# Tinh chỉnh phân loại khẩu vị cho Ollama

Dùng Qwen3 1.7B đang chạy tại localhost:11434 để tạo vector 2048 chiều qua /api/embed. Giữ nguyên trọng số Qwen3, khởi tạo lớp phân loại bằng vector mô tả của bảy nhóm, sau đó tối ưu cross-entropy có điều chuẩn bằng NumPy trong 160 bước. Không cập nhật trọng số sinh văn bản, không tạo model Ollama mới. Không gửi lịch sử thật để train.

- taste.tsv gồm nhãn, mô tả khởi tạo, rồi chín câu train cho mỗi nhãn.
- holdout.tsv gồm ba câu kiểm tra riêng cho mỗi nhãn. Đừng dùng chúng để điều chỉnh trọng số.
- Bộ 30 câu trong tests là bộ hồi quy toàn ứng dụng. Các quy tắc truy vấn đã được chỉnh theo lỗi của bộ này nên kết quả không đo khả năng tổng quát hóa.

Chạy từ thư mục gốc khi đã cài requirements của ml và đã tải qwen3:1.7b. Dùng PowerShell.

    ml/.venv/Scripts/python.exe ml/chat/tune.py artifacts/BobaDeploy/fit

Đọc holdout.json trước khi thay tệp. Nếu chọn bản mới, sao chép TasteHead.json vào src/Infrastructure/BobaShop.Infrastructure/AI rồi build lại WebAPI. Chọn đúng phiên bản Qwen3 dùng lúc train. Khi đổi model, lớp phân loại sẽ được bỏ qua. Đổi trọng số dưới cùng tag đòi hỏi train lại.

Điểm macro-precision tính trung bình precision từng nhãn với zero_division=0, dựa trên nhãn argmax. Lúc chạy thật, API có thể bỏ qua dự đoán không chắc chắn hoặc nhãn other, và chỉ dùng ý định như một tín hiệu xếp hạng bên cạnh giá, danh mục, mô tả và tìm kiếm ngữ nghĩa.
