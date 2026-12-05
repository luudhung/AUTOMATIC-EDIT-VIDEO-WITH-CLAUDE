# Dinh Hung Luu

[English](README.md) · **Tiếng Việt**

Dinh Hung Luu là ứng dụng dựng video chạy trên máy. Giao diện mở bằng tiếng Anh mặc định. Chọn **Tiếng Việt** ở thanh bên hoặc trong **Settings → Appearance** để đổi ngôn ngữ. Bạn có thể nhập clip, dựng trên timeline, lưu dự án và xuất video. Claude và ChatGPT/Codex là hai lựa chọn hỗ trợ viết kịch bản và dựng tự động.

![Trang Dự án với nút tạo dự án, các lựa chọn AI và điều hướng công cụ](docs/anh/01-trang-du-an.png)

## Cài đặt và mở ứng dụng

Nếu đã có bản Windows với tệp `Dinh Hung Luu.exe`, mở tệp đó trong thư mục ứng dụng. Nếu tải mã nguồn từ GitHub, hãy mở PowerShell tại thư mục bạn muốn lưu dự án rồi làm theo các bước sau.

1. Cài [Node.js](https://nodejs.org/en/download) và [FFmpeg](https://ffmpeg.org/download.html). Bản đã kiểm tra dùng Node.js 26.14.0 và FFmpeg 9.0.2. Để dùng FFmpeg từ dòng lệnh, chạy `ffmpeg -version` và `ffprobe -version` để kiểm tra hai chương trình đã có trong `PATH`.
2. Tải mã nguồn và cài các phụ thuộc giao diện, máy chủ và bộ xuất video. HyperFrames dùng trình duyệt Chromium để kết xuất. Có thể dùng bản Chrome hoặc Edge đã cài trên Windows.

   ```powershell
   git clone https://github.com/luudhung/AUTOMATIC-EDIT-VIDEO-WITH-CLAUDE.git
   cd AUTOMATIC-EDIT-VIDEO-WITH-CLAUDE
   npm.cmd ci --prefix .\ma-nguon\app
   npm.cmd install --prefix .\ma-nguon\tools\node --no-save hyperframes@0.10.11
   ```

3. Khởi động máy chủ local rồi mở [Dinh Hung Luu trên máy này](http://127.0.0.1:8765/). Giữ cửa sổ PowerShell mở trong lúc dựng hoặc xuất video.

   ```powershell
   node .\ma-nguon\app\server.mjs --port 8765
   ```

Máy chủ lắng nghe trên địa chỉ loopback và lưu tệp trong thư mục ứng dụng. Bạn có thể dựng thủ công mà không cần đăng nhập. Các tính năng giọng đọc, nhận dạng tiếng nói và trợ lý chạy trên máy dùng thêm các bộ máy hoặc mô hình riêng như Piper, Whisper và mô hình AI local.

### Font giao diện FZ Poppins

Nếu có bộ FZ Poppins, chép bốn tệp dưới đây vào `ma-nguon/app/fonts/` rồi tải lại ứng dụng. Giao diện dùng Segoe UI khi thiếu các tệp FZ Poppins.

| Tệp gốc | Tên tệp trong ứng dụng |
| --- | --- |
| `FZ Poppins-Regular.ttf` | `fz-poppins-regular.ttf` |
| `FZ Poppins-Medium.ttf` | `fz-poppins-medium.ttf` |
| `FZ Poppins-SemiBold.ttf` | `fz-poppins-semibold.ttf` |
| `FZ Poppins-Bold.ttf` | `fz-poppins-bold.ttf` |

## Dựng video đầu tiên

1. Tại **Trang chủ**, bấm **Tạo dự án mới**. Đặt tên dự án ở thanh trên.
2. Chọn **Phương tiện**. Bấm vùng nhập hoặc kéo thả video, ảnh hay nhạc vào đó. Bấm vào thẻ clip để đưa clip xuống timeline.
3. Chọn một clip trên timeline. Chỉnh điểm đầu, điểm cuối, tốc độ và âm lượng ở cột phải. Dời đầu phát đến vị trí cần cắt rồi bấm **Tách**.
4. Dùng các mục **Âm thanh**, **Văn bản**, **Phụ đề**, **Chuyển cảnh** và **Bộ lọc** ở thanh bên. Nhấn **Space** để xem lại và **Ctrl+Z** để hoàn tác.
5. Khi thanh trên hiện **Đã lưu**, bạn có thể trở về **Trang chủ** và mở lại video trong **Dự án đã lưu**. Giữ các clip nguồn trong thư viện ứng dụng nếu dự án còn sử dụng chúng.

![Trình dựng với thư viện clip, khung xem trước, thông số clip và timeline](docs/anh/02-trinh-dung.png)

## Dùng Claude hoặc ChatGPT/Codex

**Claude qua API:** Mở **Cài đặt**, chọn chế độ API, nhập key từ [Anthropic Console](https://console.anthropic.com/settings/keys) rồi lưu. Đây là cách Anthropic hướng dẫn cho phần tích hợp của ứng dụng bên thứ ba. Bảng đăng nhập Claude Code của bản local mở lệnh `claude auth login` trong Claude Code CLI. Claude Code xử lý đăng nhập bằng tài khoản của người dùng. [Tài liệu xác thực của Anthropic](https://code.claude.com/docs/en/legal-and-compliance)

**ChatGPT/Codex:** Mở **Cài đặt → Kết nối ChatGPT**. Chọn **Gói ChatGPT** để kết nối bằng Codex CLI được cài và đăng nhập trên máy, hoặc chọn **API key OpenAI** và nhập key của bạn. Chọn **ChatGPT / Codex** ở Trang chủ, chọn clip và nhập yêu cầu dựng. Hai phương thức dùng thông tin đăng nhập và hạn mức của tài khoản tương ứng.

Các yêu cầu dùng Claude hoặc ChatGPT cần kết nối mạng. Tệp cài đặt local chứa cấu hình và API key nên nằm ngoài Git.

## Viết kịch bản và tạo giọng đọc

- **Kịch bản AI** mở biểu mẫu nhập sản phẩm hoặc chủ đề. Chọn kiểu video, tông cảm xúc và nhà cung cấp AI rồi bấm **Viết kịch bản**. Kết quả có thể dùng làm lời thoại, tiêu đề và nội dung đăng.
- **Giọng đọc AI** cho phép dán lời thoại, chọn giọng và bấm **Tạo giọng đọc**. Nghe lại kết quả trước khi lưu tệp hoặc đưa vào video. Nếu ứng dụng báo thiếu giọng, cài bộ giọng tương ứng khi có mạng.
- Khi dùng AI để dựng video, ghi rõ mục tiêu. Ví dụ, yêu cầu video dọc khoảng 20 giây, giữ phần giải thích chính và thêm phụ đề tiếng Việt. Sau khi dựng, kiểm tra lại các điểm cắt và phụ đề trên timeline.

## Xuất và tìm video

1. Bấm **Xuất video** ở góc trên của trình dựng.
2. Đặt tên tệp và chọn thư mục đích. Dùng **MP4 · H.264 · 1080p · 30 fps** cho bản xuất thông thường. Có thể chọn thêm tệp âm thanh, GIF hoặc phụ đề nếu dự án có nội dung tương ứng.
3. Bấm **Xuất** và chờ kết xuất. Mục **Video đã xuất** sẽ mở thư mục đích. Thư mục mặc định là `ma-nguon/app/xuat/`.

![Bảng Xuất video với tùy chọn MP4, H.264, 1080p và 30 fps](docs/anh/03-xuat-video.png)

## Dữ liệu và xử lý lỗi

| Trường hợp | Cách xử lý |
| --- | --- |
| Trang local chưa mở được | Xem lỗi ở cửa sổ PowerShell. Nếu cổng 8765 đang bận, chạy lại máy chủ với `--port 8766` rồi mở `http://127.0.0.1:8766/`. |
| Thiếu FFmpeg hoặc xuất báo lỗi trình duyệt | Kiểm tra `ffmpeg` và `ffprobe` từ PowerShell. Chạy lại bước cài HyperFrames và bảo đảm Chrome hoặc Edge có thể chạy. |
| Claude hoặc Codex yêu cầu đăng nhập | Mở **Cài đặt** và kiểm tra phương thức kết nối đã chọn. API key và gói thuê bao là hai cách kết nối riêng. |
| Dự án báo thiếu clip | Khôi phục tệp nguồn vào `ma-nguon/app/media/` hoặc thay clip đó trong timeline. |

Dự án được lưu trong `ma-nguon/app/du-an/`, tệp nhập trong `ma-nguon/app/media/` và tệp xuất trong `ma-nguon/app/xuat/` theo mặc định. Khi chuyển máy, sao lưu dự án cùng clip nguồn.

Mã giao diện và máy chủ nằm trong `ma-nguon/app/`. Mã cửa sổ Windows và công cụ hệ thống LDH nằm trong `ma-csharp/`. Kho GitHub chứa mã nguồn và tài nguyên đi kèm. Bộ cài Windows, bộ công cụ đóng gói, mô hình AI tải về, font FZ Poppins và dữ liệu cá nhân được lưu riêng. [Giấy phép các thành phần đi kèm](ma-nguon/app/giay-phep/GIAY-PHEP-BEN-THU-BA.txt)
