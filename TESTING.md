# Kết quả kiểm thử BVMN Screen Guard

## Kiểm thử tự động (đã chạy)

| Mục | Kết quả |
|-----|---------|
| Build Release | Thành công |
| Publish single-file exe | Thành công (~68 MB) |
| Khởi động ứng dụng | Thành công |
| Đăng ký phím tắt Ctrl+Shift+B | Thành công (ghi trong app.log) |
| Single-instance mutex | Cần xác nhận thủ công khi chạy 2 lần |

## Kiểm thử thủ công (cần bạn xác nhận khi remote)

### 1. Không remote

- [ ] Chạy `BVMNScreenGuard.exe`, icon xuất hiện ở khay hệ thống
- [ ] Nhấn Ctrl+Shift+B: màn hình đen, không click được desktop
- [ ] Nhấn lại Ctrl+Shift+B: desktop hiện bình thường

### 2. TeamViewer

- [ ] Cho người khác kết nối TeamViewer vào máy bạn
- [ ] Bật lớp phủ: **bạn** thấy màn đen, **người remote** vẫn thấy desktop
- [ ] Người remote vẫn điều khiển chuột/bàn phím được

### 3. Remote Desktop (RDP)

- [ ] Cho người khác RDP vào máy bạn
- [ ] Bật lớp phủ trên máy local (console)
- [ ] Người RDP vẫn thấy và điều khiển desktop

### 4. UltraVNC

- [ ] Kết nối UltraVNC vào máy bạn
- [ ] Bật lớp phủ và kiểm tra người remote có thấy lớp phủ không
- [ ] Nếu thấy lớp phủ: dùng mirror driver UltraVNC hoặc chế độ privacy tích hợp

### 5. Đa màn hình

- [ ] Bật lớp phủ khi có 2+ màn hình: tất cả màn hình đều bị che

## Ghi chú kỹ thuật

- `WDA_EXCLUDEFROMCAPTURE` yêu cầu Windows 10 2004+
- UltraVNC phiên bản cũ (BitBlt) có thể không tôn trọng display affinity
- Log lỗi: `%AppData%\BVMNScreenGuard\app.log`
