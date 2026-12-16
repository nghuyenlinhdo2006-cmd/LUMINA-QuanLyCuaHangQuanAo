# BÁO CÁO KIỂM THỬ – LUMINA (Hệ thống quản lý cửa hàng thời trang)

## 1. Tổng quan hệ thống
- WinForms, .NET 10 (`net10.0-windows`), EF Core 10, SQL Server `LuminaDB`; kiến trúc GUI → BLL → DAL → Entities/DTO.
- ~11.800 dòng C# (không tính Designer). 16 bảng, 22 khóa ngoại, 7 CHECK, các UNIQUE (SĐT khách/NCC, email/tên đăng nhập, biến thể màu–cỡ).
- 4 vai trò: Admin, Nhân viên bán hàng, Nhân viên kho, Kế toán; phân quyền kiểm tra ở tầng BLL (`PhienDangNhap.YeuCauQuyen/Ghi`).
- Mật khẩu: PBKDF2-SHA256, 210.000 vòng, có salt. Truy vấn tham số hóa (EF + `ExecuteSqlInterpolated`).
- Module: Đăng nhập, Tổng quan, Sản phẩm (biến thể màu–cỡ), Danh mục, Nhà cung cấp, Nhập kho, Tồn kho/kiểm kê, Bán hàng, Đơn hàng, Đổi hàng, Khách hàng, Báo cáo (PDF/Excel), Người dùng.
- **Không có** module Khuyến mãi (chỉ có "giảm giá" trên từng hóa đơn) và không có module Nhân viên riêng (nhân viên = tài khoản).

## 2. Kết quả (đã thực thi, `dotnet test`)
| Chỉ số | Số lượng |
|---|---|
| Test tự động (xUnit, DB `LuminaTest` sao lưu từ LuminaDB) | 72 |
| PASS | 72 |
| FAIL | 0 (sau khi sửa) |
| Lỗi phát hiện | 9 thật + 2 do dữ liệu mẫu/test |
| CRITICAL / HIGH / MEDIUM / LOW | 0 / 2 / 5 / 2 |
- 25 test nghiệp vụ có sẵn + 47 test QA mới (`LuminaApp.Tests/QaTests.cs`, mã TC_AUTH, TC_PQ, TC_SP, TC_DM, TC_KH, TC_NCC, TC_ND, TC_BH, TC_KHO, TC_BC, TC_DB, TC_PF).
- Build `LuminaApp` thành công.
- **BLOCKED / NOT RUN:** kiểm thử tương tác UI trực tiếp trên từng Form lần này (chỉ có ảnh chụp UI từ các vòng trước); xuất PDF/Excel thực tế; mất kết nối DB; chạy đồng thời 2 máy. Kiểm thử đồng thời 2 luồng đã có test cũ `BanDongThoi_TonChiDuMotDon_ChiMotThanhCong` (PASS).

## 3. Kiểm tra toàn vẹn dữ liệu thật (LuminaDB, chỉ đọc)
Tồn âm = 0; chi tiết bán mồ côi = 0; hóa đơn lệch tổng tiền = 0; mật khẩu 100% dạng băm.
Hiệu năng (DB test, 3.000 sản phẩm thêm): tìm kiếm & tải danh sách < 3 s; lưu hóa đơn 20 dòng < 3 s (số ms ghi trong output test).

## 4. Danh sách lỗi
| Mã | Mức | Lỗi | Nguyên nhân | Trạng thái |
|---|---|---|---|---|
| BUG-01 | HIGH | Bán được biến thể của **sản phẩm đã ngừng bán** | `BanHangRepository` chỉ kiểm tra trạng thái biến thể, không kiểm tra sản phẩm | Đã sửa |
| BUG-02 | HIGH | Nhà cung cấp **không có kiểm tra dữ liệu**: tên trống, SĐT/email sai, trùng SĐT lọt xuống DB (lỗi DbUpdateException) | `SupplierService.Add/Update` không validate | Đã sửa |
| BUG-03 | MEDIUM | Khách hàng: SĐT có khoảng trắng ("09000 00013") qua mặt kiểm tra trùng, tạo bản ghi trùng | Lưu SĐT chưa chuẩn hóa | Đã sửa |
| BUG-04 | MEDIUM | Tên khách > 100 ký tự → lỗi DB thô | Thiếu kiểm tra độ dài (cột nvarchar(100)) | Đã sửa (tên/địa chỉ/email) |
| BUG-05 | MEDIUM | Cập nhật khách hàng không tồn tại: im lặng báo thành công | `CustomerRepository.UpdateAsync` bỏ qua khi null | Đã sửa |
| BUG-06 | MEDIUM | Lập đơn với mã khách không tồn tại → DbUpdateException (FK) | Không kiểm tra trước | Đã sửa |
| BUG-07 | MEDIUM | Phương thức thanh toán tùy ý được lưu xuống DB | Không kiểm tra giá trị | Đã sửa (chỉ TienMat/ChuyenKhoan/The) |
| BUG-08 | LOW | `DangNhapAsync(null, null)` ném NullReference | Thiếu kiểm tra null | Đã sửa |
| BUG-09 | LOW | Giá không có trần (cho nhập tới 14 chữ số) | Thiếu giới hạn | Đã sửa (≤ 1.000.000.000 ₫) |

File đã sửa: `DAL/Repositories/BanHangRepository.cs`, `DAL/Repositories/CustomerRepository.cs`, `BLL/BanHangService.cs`, `BLL/CustomerService.cs`, `BLL/SupplierService.cs`, `BLL/AuthService.cs`, `BLL/SanPhamService.cs`.

Không phải lỗi (nguyên nhân là môi trường test): mật khẩu `admin` ở DB thật đã bị đổi khác mặc định → test tự đặt lại trên DB test; 20 biến thể mẫu có tồn không khớp lịch sử kho do dữ liệu mẫu nạp trực tiếp.

## 5. Rủi ro/hạn chế còn lại (chưa sửa, cần quyết định nghiệp vụ)
1. Không có khóa tạm sau nhiều lần đăng nhập sai (TC_AUTH_06 ghi nhận) – nguy cơ dò mật khẩu. MEDIUM.
2. Đơn "Chờ xác nhận" chưa giữ hàng; phiếu nhập đã xác nhận còn sửa/hủy chưa chặt. MEDIUM.
3. Không có module Khuyến mãi/mã giảm giá theo thời gian, không in hóa đơn nhiệt/mã vạch. MEDIUM (ngoài phạm vi code hiện tại).
4. Trùng tên sản phẩm vẫn được tạo (test ghi log). LOW.
5. Xuất PDF/Excel và các Form chưa được chạy tương tác lại trong đợt này.
6. 5 thương hiệu cũ chưa gán NCC; thành viên khác phải chạy `Database/Patch_ThuongHieu_NhaCungCap.sql`.
7. Còn dữ liệu đơn test DH-0004..0008 trong DB thật.

## 6. Đánh giá
- Nghiệp vụ lõi (tiền – hóa đơn – tồn kho) đúng: transaction nguyên tử, chặn bán quá tồn kể cả hai dòng cùng biến thể, rollback khi lỗi giữa chừng, giá lấy từ DB không tin giao diện, hủy đơn/đổi hàng hoàn kho đúng.
- Code: tách lớp rõ, phân quyền ở BLL, băm mật khẩu tốt; điểm yếu là validate không đồng đều giữa module (module khách hàng/NCC do thành viên khác viết thiếu nhiều) – đã bổ sung.
- Kết luận: đủ dùng cho cửa hàng nhỏ sau khi xử lý mục 5.1–5.2; chưa nên triển khai thật nếu cần khuyến mãi và in hóa đơn.
