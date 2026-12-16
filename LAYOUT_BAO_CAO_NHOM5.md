# LAYOUT BÁO CÁO HOÀN CHỈNH – NHÓM 5
**Đề tài:** Xây dựng hệ thống quản lý cửa hàng thời trang LUMINA
**Học phần:** Lập trình .NET – GV: ThS. Lê Cẩm Tú – Lớp 261IS25A01

> Khung dựa trên báo cáo Nhóm 1 (6 chương + phần đầu/cuối), điều chỉnh theo bài toán cửa hàng thời trang và code thực tế (WinForms, .NET 10, EF Core, SQL Server, 3 lớp GUI–BLL–DAL).
> Trạng thái: ✅ đã có trong BTL hiện tại · 🟡 có nhưng cần sửa/bổ sung · ⬜ chưa có

---

## PHẦN ĐẦU (đánh số trang La Mã: i, ii, iii…)
| # | Mục | Trạng thái | Ghi chú |
|---|-----|-----------|---------|
| 1 | Trang bìa | ✅ | Đã có |
| 2 | Trang phụ bìa (danh sách SV, MSV, lớp) | ✅ | Đã có |
| 3 | **Bảng phân chia công việc** (Họ tên – MSSV – Công việc – % đóng góp) | 🟡 | Đang để trống, điền 5 thành viên, tổng 100% |
| 4 | **Minh chứng làm việc nhóm** (ảnh họp, commit GitHub…) | 🟡 | Đang để trống |
| 5 | Lời cảm ơn | ✅ | |
| 6 | Lời cam đoan | ✅ | |
| 7 | Mục lục | 🟡 | Cập nhật tự động sau khi hoàn thiện |
| 8 | Danh mục bảng biểu | ⬜ | Nhóm 1 có (Bảng 1…n) |
| 9 | Danh mục hình ảnh | ⬜ | Đánh số Hình x.y theo chương |
| 10 | Danh mục từ viết tắt (tuỳ chọn) | ⬜ | BLL, DAL, GUI, ERD, 3NF, EF Core… |

---

## CHƯƠNG 1: TỔNG QUAN ĐỀ TÀI
- 1.1. Phát biểu bài toán / Giới thiệu đề tài ✅
- 1.2. Lý do chọn đề tài ✅
- 1.3. **Mục tiêu của hệ thống** ⬜ *(Nhóm 1 có; BTL hiện chỉ có "tính cấp thiết")*
- 1.4. Tính cấp thiết của đề tài ✅
- 1.5. Ý tưởng, tên gọi LUMINA và định hướng phát triển ✅ *(hiện là 1.4: gộp "Ý tưởng" + "Thành lập")*
- 1.6. **Phạm vi & đối tượng sử dụng** ⬜ *(4 vai trò: Admin, NV kho, NV bán hàng, Kế toán)*
- 1.7. **Công nghệ & công cụ sử dụng** ⬜ *(C#, .NET 10 WinForms, EF Core 10, SQL Server, Visual Studio, GitHub, Draw.io/Figma…)*

## CHƯƠNG 2: PHÂN TÍCH VÀ THIẾT KẾ HỆ THỐNG
- 2.1. Mô tả bài toán chi tiết
  - 2.1.1. Giới thiệu bài toán ✅
  - 2.1.2. Phân tích chức năng theo 04 vai trò ✅
  - 2.1.3 → 2.1.10. Danh mục / Sản phẩm-biến thể / Tài khoản / Nhập hàng / Bán hàng-đơn hàng / Đổi-trả / Thống kê / Ràng buộc toàn vẹn ✅
- 2.2. Mô tả nghiệp vụ hệ thống
  - 2.2.1. Dữ liệu đầu vào (Input) ✅
  - 2.2.2. Thông tin đầu ra (Output) ✅
  - 2.2.3. Quy tắc nghiệp vụ bắt buộc (Business Rules) ✅
  - 2.2.4. Bảng trạng thái hợp lệ & thời điểm cập nhật dữ liệu ✅
  - 2.2.5. **Quy trình vận hành chi tiết (sơ đồ/bảng quy trình)** ⬜ *(Nhóm 1 làm rất kỹ: mỗi quy trình có sơ đồ + bảng. Đề xuất 6 quy trình:)*
    - a. Xác thực & kiểm soát truy cập
    - b. Quản trị danh mục & sản phẩm – biến thể
    - c. Nhập hàng & cập nhật tồn kho
    - d. Bán hàng & lập hóa đơn
    - e. Đổi / trả hàng
    - f. Tổng hợp báo cáo & trực quan hóa
- 2.3. Chức năng của hệ thống (07 nhóm chức năng) ✅
- 2.4. **Sơ đồ Use case** ⬜ *(tổng quát + use case theo từng vai trò)*
- 2.5. Thiết kế giao diện & kịch bản tương tác
  - 2.5.1. Sơ đồ luồng màn hình (Screen Flow) 🟡
  - 2.5.2. Kịch bản tương tác quy trình trọng tâm 🟡
  - 2.5.3. Mockup/Wireframe 12 màn hình chính 🟡 *(thay bằng ảnh chụp thật ở Chương 4–5 nếu muốn gọn)*

## CHƯƠNG 3: THIẾT KẾ CƠ SỞ DỮ LIỆU
- 3.1. Thiết kế mức khái niệm
  - 3.1.1. Các kiểu thực thể (Bảng) ✅ *(15 thực thể → thực tế DB có thêm **tblLichSuKho**, cần bổ sung thành 16)*
  - 3.1.2. Các mối quan hệ mức khái niệm (Bảng) ⬜
  - 3.1.3. **Sơ đồ ERD** ⬜ *(đang trống)*
- 3.2. Thiết kế mức logic – Lược đồ quan hệ (chuẩn 3NF) ⬜
- 3.3. Thiết kế mức vật lý – Mô tả 16 bảng *(STT – Tên trường – Kiểu – Kích thước – Khóa – Ràng buộc – Giải thích)* ⬜
  - tblVaiTro, tblTaiKhoan, tblThuongHieu, tblSanPham, tblMauSac, tblKichCo, tblBienThe, tblKhachHang, tblNhaCungCap, tblPhieuNhap, tblChiTietPhieuNhap, tblHoaDon, tblChiTietBan, tblPhieuDoiTra, tblChiTietDoiTra, tblLichSuKho
- 3.4. Trigger & Stored Procedure
  - ⚠️ `Database/LuminaDB.sql` hiện **chưa có** trigger/procedure (chỉ có bảng). Nhóm 1 có 4 trigger + 6 proc. Hai lựa chọn: (a) bổ sung vài trigger/proc thật vào DB rồi viết mục này; (b) bỏ mục và nói rõ logic nằm ở lớp BLL (xử lý bằng transaction trong EF Core).

## CHƯƠNG 4: XÂY DỰNG CHƯƠNG TRÌNH
- 4.1. Giới thiệu kiến trúc 3 lớp (+ DTO, Common) ⬜
  - 4.1.1. Lớp DAL (Entities, Repositories, AppDbContext)
  - 4.1.2. Lớp BLL (Services)
  - 4.1.3. Lớp GUI (Views/UserControl, Controls)
  - *Sơ đồ kiến trúc + cấu trúc thư mục solution*
- Mỗi form dùng **cùng một khuôn 5 mục**: *Yêu cầu & kịch bản xử lý → Demo giao diện → Code GUI → Code BLL → Code DAL*

| Mục | Form (file chính) | Gợi ý nhân sự |
|-----|-------------------|---------------|
| 4.2 | Đăng nhập (`FrmLogin`, `AuthService`, `TaiKhoanRepository`) | |
| 4.3 | Form chính & thanh điều hướng (`FrmMain`, `MucMenu`, `PhanQuyen`) | |
| 4.4 | Tổng quan / Dashboard (`UcTongQuan`, `TongQuanService`) | |
| 4.5 | Quản lý người dùng & vai trò (`UcNguoiDung`, `NguoiDungService`) | |
| 4.6 | Quản lý danh mục: thương hiệu, màu sắc, kích cỡ (`UcDanhMuc`) | |
| 4.7 | Quản lý sản phẩm & biến thể (`UcSanPham`, `SanPhamService`) | |
| 4.8 | Quản lý nhà cung cấp (`UcNhaCungCap`/`ucSuppliers`) | |
| 4.9 | Quản lý khách hàng + lịch sử mua (`UcKhachHang`, `FrmLichSuKhach`) | |
| 4.10 | Nhập kho (`UcNhapKho`, `NhapKhoService`) | |
| 4.11 | Tồn kho (`UcTonKho`, `TonKhoService`) | |
| 4.12 | Bán hàng tại quầy (`UcBanHang`, `BanHangService`) | |
| 4.13 | Quản lý đơn hàng (`UcDonHang`, `DonHangService`) | |
| 4.14 | Đổi / trả hàng (`UcDoiTra`, `DoiTraService`) | |
| 4.15 | Báo cáo & thống kê (`UcBaoCao`, `BaoCaoService`, biểu đồ) | |
| 4.16 | In chứng từ (`InChungTuService`) *(tuỳ chọn)* | |

> Gợi ý: chỉ in code **đoạn tiêu biểu** (xử lý nghiệp vụ chính, transaction trừ/cộng tồn); phần còn lại đưa vào Phụ lục để báo cáo không quá dài.

## CHƯƠNG 5: KẾT QUẢ THỬ NGHIỆM
- 5.1. Môi trường & phương pháp kiểm thử ⬜
- 5.2. **Bảng kịch bản kiểm thử (Test Cases):** Mã TC – Chức năng – Dữ liệu vào – Kết quả mong đợi – Kết quả thực tế – Đạt/Không đạt ⬜
- 5.3. Kết quả theo từng chức năng *(ảnh chụp màn hình thật + nhận xét)*: 5.3.1 Đăng nhập & phân quyền · 5.3.2 Danh mục · 5.3.3 Sản phẩm & biến thể · 5.3.4 Nhập kho · 5.3.5 Bán hàng · 5.3.6 Đổi/trả · 5.3.7 Báo cáo
- 5.4. Tổng hợp kết quả kiểm thử (số TC đạt / tổng, lỗi đã sửa) ⬜

## CHƯƠNG 6: ĐÁNH GIÁ, HẠN CHẾ VÀ HƯỚNG PHÁT TRIỂN
- 6.1. Đánh giá mức độ hoàn thành yêu cầu
  - 6.1.1. Chức năng hệ thống (đối chiếu 07 nhóm chức năng)
  - 6.1.2. Kỹ thuật & kiến trúc: kiến trúc 3 lớp · truy cập dữ liệu (EF Core) · bảo mật (mã hóa mật khẩu, phân quyền) · giao diện & UX
- 6.2. Hạn chế của hệ thống
- 6.3. Hướng phát triển (bán online, quét mã vạch, in hóa đơn nhiệt, ứng dụng web/mobile, báo cáo nâng cao…)

## KẾT LUẬN
## TÀI LIỆU THAM KHẢO *(đã có 2 nguồn: ITA – Vietnam eCommerce; Cục Thống kê VN – KTXH quý IV/2025; thêm tài liệu .NET/EF Core/SQL Server theo chuẩn APA/IEEE)*
## PHỤ LỤC *(mã nguồn đầy đủ các lớp, script tạo CSDL + dữ liệu mẫu `LuminaDB.sql`/`LuminaData.sql`, hướng dẫn cài đặt, tài khoản demo)*

---

## SO SÁNH NHANH VỚI BTL HIỆN TẠI (những chỗ cần sửa cấu trúc)
1. **Đánh số chương lệch:** BTL hiện để "Thiết kế giao diện" ở Chương 3 và "Kiểm thử" ở Chương 5. Layout mới chuyển giao diện vào 2.5 → Chương 3 = CSDL, 4 = Xây dựng, 5 = Thử nghiệm, 6 = Đánh giá (đúng thứ tự Nhóm 1).
2. **Thiếu hẳn:** Mục tiêu, Phạm vi & đối tượng, Công nghệ, Quy trình vận hành (sơ đồ), Use case, ERD, Lược đồ quan hệ, mô tả 16 bảng, kiến trúc 3 lớp, Chương 6, Kết luận, Phụ lục.
3. **Lỗi nhỏ cần sửa:** ghi chú nháp còn sót trong bài (ví dụ "(duyên)", "(Vân)", đoạn hướng dẫn "chuẩn 3nf, sau đó tạo các bảng gồm: stt, tên trường…" ở 2.5); số bảng "15" nhưng DB có 16; tên thực thể (VaiTro…) nên đồng bộ với tên bảng thật (tblVaiTro…).
4. **Định dạng (theo Nhóm 1):** có Danh mục bảng/hình, đánh số "Bảng n." / "Hình x.y", mục lục tự động, số trang La Mã cho phần đầu và số thường từ Chương 1.
