# LUMINA – HỆ THỐNG QUẢN LÝ CỬA HÀNG THỜI TRANG

Bài tập lớn môn **Lập trình .NET** – Học viện Ngân hàng – Nhóm 5 – Đề 04.
Giảng viên hướng dẫn: ThS. Lê Cẩm Tú.

## Mục lục

1. [Giới thiệu](#1-giới-thiệu)
2. [Kiến trúc và cấu trúc dự án](#2-kiến-trúc-và-cấu-trúc-dự-án)
3. [Yêu cầu môi trường](#3-yêu-cầu-môi-trường)
4. [Cài đặt và chạy dự án](#4-cài-đặt-và-chạy-dự-án)
5. [Tài khoản đăng nhập mẫu](#5-tài-khoản-đăng-nhập-mẫu)
6. [Xử lý lỗi thường gặp](#6-xử-lý-lỗi-thường-gặp)

---

## 1. Giới thiệu

LUMINA là phần mềm quản lý cửa hàng thời trang chạy trên Windows, viết bằng **C# Windows Forms** (.NET 10), dùng **Entity Framework Core** và **Microsoft SQL Server**.

Phần mềm phục vụ trọn quy trình của một cửa hàng: quản lý sản phẩm theo biến thể (màu, cỡ), nhập hàng từ nhà cung cấp, theo dõi tồn kho, bán hàng tại quầy, in hóa đơn, đổi hàng và thống kê doanh thu. Hệ thống có 4 vai trò (Admin, Nhân viên bán hàng, Nhân viên kho, Kế toán); quyền xem và ghi được kiểm tra ở tầng nghiệp vụ.

## 2. Kiến trúc và cấu trúc dự án

### 2.1. Mô hình 3 tầng

```text
GUI (màn hình)  →  BLL (nghiệp vụ)  →  DAL (truy cập dữ liệu)  →  SQL Server
        ↑________________ DTO (đối tượng truyền dữ liệu giữa các tầng) ________________↑
```

- **GUI:** giao diện Windows Forms, nhận thao tác người dùng và hiển thị kết quả.
- **BLL:** các lớp `*Service`; kiểm tra dữ liệu, quy tắc nghiệp vụ và phân quyền.
- **DAL:** các lớp `*Repository`; làm việc với cơ sở dữ liệu qua `AppDbContext` (EF Core, LINQ).
- **DTO:** lớp dữ liệu thuần để chuyển giữa các tầng.

Quy tắc: không viết truy vấn cơ sở dữ liệu trong GUI; mọi thao tác dữ liệu đi qua BLL rồi DAL.

### 2.2. Cấu trúc thư mục

```text
NHOM5-LUMINA-HeThongQuanLyCuaHangQuanAo/
│
├── Database/
│   ├── LuminaDB.sql                     Tạo cấu trúc database (chạy trước)
│   ├── LuminaData.sql                   Dữ liệu mẫu (chạy sau)
│   ├── Patch_MauSac_TrangThai.sql       Nâng cấp DB cũ: cột TrangThai của màu sắc
│   └── Patch_ThuongHieu_NhaCungCap.sql  Nâng cấp DB cũ: thương hiệu thuộc nhà cung cấp
│
├── LuminaApp/                           Ứng dụng chính
│   ├── BLL/                             Các lớp Service (nghiệp vụ, phân quyền)
│   ├── DAL/
│   │   ├── Entities/                    Lớp ánh xạ 16 bảng
│   │   ├── Repositories/                Các lớp Repository (LINQ + EF Core)
│   │   ├── AppDbContext.cs
│   │   └── DatabaseChecker.cs
│   ├── DTO/                             Đối tượng truyền dữ liệu
│   ├── Common/                          PhanQuyen, PhienDangNhap, GiaoDien, VanBan...
│   ├── GUI/
│   │   ├── LOGIN/                       Đăng nhập và Program.cs (điểm khởi động)
│   │   ├── Main/                        Form chính, đổi mật khẩu
│   │   ├── Controls/                    Điều khiển dùng chung, in chứng từ
│   │   └── Views/                       Các màn hình: BanHang, BaoCao, DanhMuc,
│   │                                    DoiTra, DonHang, KhachHang, NguoiDung,
│   │                                    NhaCungCap, NhapKho, SanPham, TonKho, TongQuan
│   ├── appsettings.example.json         Mẫu cấu hình kết nối
│   └── LuminaApp.csproj
│
├── LuminaApp.Tests/                     Bộ kiểm thử tự động (xUnit)
├── .gitattributes
├── .gitignore
└── README.md
```

Cơ sở dữ liệu `LuminaDB` gồm 16 bảng, chia theo nhóm: người dùng (`tblVaiTro`, `tblTaiKhoan`), danh mục (`tblThuongHieu`, `tblMauSac`, `tblKichCo`), sản phẩm (`tblSanPham`, `tblBienThe`), đối tác (`tblKhachHang`, `tblNhaCungCap`), nhập hàng (`tblPhieuNhap`, `tblChiTietPhieuNhap`), bán hàng (`tblHoaDon`, `tblChiTietBan`), đổi hàng (`tblPhieuDoiTra`, `tblChiTietDoiTra`) và lịch sử kho (`tblLichSuKho`).

## 3. Yêu cầu môi trường

1. Windows 10/11.
2. **Visual Studio 2022 trở lên** với workload *.NET desktop development*, hoặc **.NET 10 SDK**.
3. **Microsoft SQL Server** (bản Express hoặc Developer đều được).
4. **SQL Server Management Studio (SSMS)**.
5. Git.
6. Kết nối mạng ở lần build đầu tiên (tải các gói NuGet).

## 4. Cài đặt và chạy dự án

### Bước 1: Lấy mã nguồn

```bash
git clone https://github.com/nghuyenlinhdo2006-cmd/LUMINA-QuanLyCuaHangQuanAo.git
cd LUMINA-QuanLyCuaHangQuanAo
```

### Bước 2: Tạo cơ sở dữ liệu

Trong SSMS (kết nối bằng Windows Authentication), mở và chạy lần lượt:

1. `Database/LuminaDB.sql` – tạo database `LuminaDB`, 16 bảng, ràng buộc và chỉ mục.
2. `Database/LuminaData.sql` – nạp dữ liệu mẫu (vai trò, tài khoản, danh mục, sản phẩm, biến thể, khách hàng, nhà cung cấp, phiếu nhập, hóa đơn, phiếu đổi hàng).

Hoặc chạy bằng dòng lệnh (thay `localhost` nếu SQL Server có tên khác):

```powershell
sqlcmd -S localhost -E -I -f 65001 -i Database\LuminaDB.sql
sqlcmd -S localhost -E -I -f 65001 -i Database\LuminaData.sql
```

Cả hai script chạy lại nhiều lần vẫn an toàn. Nếu đã có database cũ nhưng thiếu cột mới, chạy thêm hai file `Database/Patch_*.sql` thay vì tạo lại.

### Bước 3: Cấu hình chuỗi kết nối

Sao chép `appsettings.example.json` thành `appsettings.json` trong thư mục `LuminaApp`:

```powershell
Copy-Item LuminaApp\appsettings.example.json LuminaApp\appsettings.json
```

Mở `appsettings.json` và sửa `Server=` cho đúng SQL Server trên máy:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=LuminaDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

| Trường hợp | Giá trị `Server=` |
|---|---|
| SQL Server mặc định | `localhost` |
| SQL Server Express | `.\SQLEXPRESS` hoặc `localhost\SQLEXPRESS` |
| LocalDB | `(localdb)\MSSQLLocalDB` |
| Đăng nhập bằng tài khoản SQL | thay `Trusted_Connection=True` bằng `User Id=...;Password=...` |

### Bước 4: Chạy ứng dụng

**Cách 1 – Visual Studio:** mở `LuminaApp/LuminaApp.csproj`, đặt `LuminaApp` làm Startup Project, đợi NuGet restore xong rồi nhấn **F5**.

**Cách 2 – Dòng lệnh:**

```powershell
dotnet run --project LuminaApp\LuminaApp.csproj
```

## 5. Tài khoản đăng nhập mẫu

| Tên đăng nhập | Vai trò | Mật khẩu |
|---|---|---|
| `admin` | Admin | `Lumina@123` |
| `kho01` | Nhân viên kho | `Lumina@123` |
| `banhang01` | Nhân viên bán hàng | `Lumina@123` |
| `ketoan01` | Kế toán | `Lumina@123` |

Dữ liệu mẫu lưu mật khẩu dạng giá trị đánh dấu; ứng dụng tự đặt mật khẩu mặc định `Lumina@123` (băm PBKDF2) ở lần đăng nhập đầu tiên. Nên đổi mật khẩu sau khi đăng nhập.

## 6. Xử lý lỗi thường gặp

| Hiện tượng | Cách xử lý |
|---|---|
| Không kết nối được SQL Server khi đăng nhập | Sửa `Server=` trong `appsettings.json` cho đúng tên SQL Server của máy; kiểm tra dịch vụ SQL Server đang chạy. |
| Lỗi "Cannot open database LuminaDB" | Chưa chạy `Database/LuminaDB.sql`. |
| Đăng nhập không được | Chạy `Database/LuminaData.sql`; dùng mật khẩu `Lumina@123`. |
| Báo thiếu cột (ví dụ `TrangThai` của `tblMauSac`, `MaNhaCungCap` của `tblThuongHieu`) | Database cũ chưa nâng cấp: chạy các file `Database/Patch_*.sql`. |
| Báo thiếu file `appsettings.json` | Sao chép `appsettings.example.json` thành `appsettings.json` (Bước 3). |
| Build lỗi thiếu gói NuGet | Kết nối mạng và chọn *Restore NuGet Packages*. |
| Không thấy thư mục `Database` trong Solution Explorer | Thư mục `Database` nằm ngoài dự án, ở gốc repository; mở bằng File Explorer. |
| Khi in PDF bị sai khổ giấy | Chọn máy in thật hoặc xem trước trước khi in; nội dung vẫn đúng khi *Microsoft Print to PDF* đổi khổ giấy. |
