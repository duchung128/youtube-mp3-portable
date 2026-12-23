# YouTube MP3 Portable

Ứng dụng Windows 10/11 x64 với giao diện tiếng Việt. Tải [YouTubeMP3-Portable.exe](https://github.com/duchung128/youtube-mp3-portable/releases/latest/download/YouTubeMP3-Portable.exe) từ GitHub Releases.

## Sử dụng

1. Mở file EXE. Lần đầu cần khoảng 800 MB trống trên ổ chứa thư mục người dùng.
2. Dán mỗi link video vào một dòng. Hỗ trợ YouTube, Shorts, YouTube Music và youtu.be. Link kèm playlist chỉ xử lý video được chọn.
3. Chọn thư mục và mức 128, 192, 256 hoặc 320 kbps. Mặc định là 192 kbps.
4. Bấm **Tải MP3**. Chương trình tải lần lượt và bỏ qua link trùng trong cùng lượt. Chọn **Mở thư mục** để xem kết quả.

Chỉ tải nội dung bạn có quyền sử dụng. Tăng bitrate không khôi phục chất lượng đã mất ở nguồn. Một số video yêu cầu đăng nhập có thể không tải được.

Các công cụ được lưu ở %LOCALAPPDATA%\H3M-YouTubeMP3. Lựa chọn thư mục lưu nằm ở %LOCALAPPDATA%\YoutubeMP3-H3M.txt.

## Biên dịch

Chạy .\build.ps1 trong PowerShell trên Windows x64 có .NET Framework 4.8 và 7-Zip. Đặt bốn file x64 trong thư mục deps trước khi chạy. Bản dựng sử dụng các phiên bản sau.

- [Node.js 24.24.0](https://nodejs.org/) (node.exe)
- [yt-dlp 2026.12.12](https://github.com/yt-dlp/yt-dlp/releases/tag/2026.12.12) (yt-dlp.exe)
- [FFmpeg 9.1 full build từ Gyan](https://www.gyan.dev/ffmpeg/builds/) (ffmpeg.exe và ffprobe.exe)
- [7-Zip 25.00](https://www.7-zip.org/) (7z.exe và 7z.dll từ thư mục cài đặt)

Khi đổi phiên bản công cụ, cập nhật kích thước trong Ready() và tên thư mục bộ nhớ đệm trong Portable.cs. Các thành phần bên thứ ba có giấy phép riêng.
