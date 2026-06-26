# BVMN Screen Guard

Ứng dụng Windows che màn hình **phía người ngồi tại máy** khi bị điều khiển từ xa, trong khi người remote vẫn thấy và điều khiển desktop bình thường.

## Yêu cầu hệ thống

- Windows 10 version 2004 trở lên (build 19041+)
- 64-bit (win-x64)

## Cách dùng

1. Chạy `BVMNScreenGuard.exe`
2. Ứng dụng ẩn vào **khay hệ thống** (system tray)
3. Bật/tắt lớp phủ bằng một trong các cách:
   - Phím tắt mặc định: **Ctrl + Alt + P** (có thể đổi trong menu)
   - Click đúp biểu tượng khay hệ thống
   - Menu chuột phải: **Bật lớp phủ** / **Tắt lớp phủ**
   - Menu chuột phải: **Đổi phím tắt...** để tùy chỉnh

### Khi lớp phủ bật

| Vị trí | Hiển thị |
|--------|----------|
| Người ngồi tại máy | Màn hình đen, thông báo "Màn hình đang được bảo vệ" |
| Người remote | Desktop bình thường, điều khiển được |

## Nguyên lý hoạt động

Ứng dụng tạo cửa sổ fullscreen trên mọi màn hình và gọi Win32 API `SetWindowDisplayAffinity(WDA_EXCLUDEFROMCAPTURE)`. Cửa sổ hiển thị trên monitor vật lý nhưng bị loại khỏi luồng capture (DXGI / Windows Graphics Capture) mà đa số phần mềm remote hiện đại sử dụng.

## Tương thích phần mềm remote

| Phần mềm | Tương thích dự kiến | Ghi chú |
|----------|---------------------|---------|
| TeamViewer | Cao | Phiên bản mới dùng capture hiện đại |
| Remote Desktop (RDP) | Trung bình–cao | Windows thường tách session console và remote; lớp phủ bổ sung khi cùng session |
| UltraVNC | Thấp–trung bình | Phiên bản cũ dùng BitBlt có thể vẫn thấy lớp phủ; nên dùng mirror driver hoặc chế độ privacy tích hợp |
| AnyDesk, Parsec, RustDesk | Trung bình | Phụ thuộc phương thức capture của từng phiên bản |

**Lưu ý:** Hãy kiểm tra trên môi trường thực tế trước khi tin tưởng hoàn toàn. Nếu remote vẫn thấy lớp phủ, công cụ đó có thể không tôn trọng `WDA_EXCLUDEFROMCAPTURE`.

## Build từ mã nguồn

```powershell
cd BVMNScreenGuard
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

File exe: `bin\Release\net8.0-windows\win-x64\publish\BVMNScreenGuard.exe`

## Log lỗi

Log được ghi tại:

```
%AppData%\BVMNScreenGuard\app.log
```

Cài đặt phím tắt được lưu tại:

```
%AppData%\BVMNScreenGuard\settings.json
```

## Tự khởi động cùng Windows

Trong menu khay hệ thống, tích **Chạy cùng Windows** để bật/tắt. Cài đặt được lưu trong Registry và `settings.json`.

## Giới hạn phiên bản 1

- Không tích hợp SDK riêng TeamViewer/UltraVNC
- Không tùy chỉnh phím tắt hoặc giao diện lớp phủ
- Không làm mờ màn hình

## Cấu trúc mã nguồn

```
BVMNScreenGuard/
  Program.cs              # Entry, single-instance
  AppTrayContext.cs       # Khay hệ thống, menu
  OverlayManager.cs       # Quản lý lớp phủ đa màn hình
  OverlayForm.cs          # Cửa sổ lớp phủ + display affinity
  HotkeyService.cs        # Phím tắt toàn cục
  NativeMethods.cs        # P/Invoke Win32
  RemoteSessionDetector.cs
  AppLogger.cs
```
