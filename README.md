# LUMINA – HỆ THỐNG QUẢN LÝ CỬA HÀNG THỜI TRANG

Bài tập lớn môn **Lập trình .NET** – Học viện Ngân hàng – Nhóm 5 – Đề 04.
Giảng viên hướng dẫn: ThS. Lê Cẩm Tú.

## Mục lục

1. [Giới thiệu](#1-giới-thiệu)
2. [Chức năng chính](#2-chức-năng-chính)
3. [Vai trò và phân quyền](#3-vai-trò-và-phân-quyền)
4. [Công nghệ sử dụng](#4-công-nghệ-sử-dụng)
5. [Kiến trúc và cấu trúc thư mục](#5-kiến-trúc-và-cấu-trúc-thư-mục)
6. [Cơ sở dữ liệu](#6-cơ-sở-dữ-liệu)
7. [Quy tắc nghiệp vụ quan trọng](#7-quy-tắc-nghiệp-vụ-quan-trọng)
8. [Yêu cầu môi trường](#8-yêu-cầu-môi-trường)
9. [Cài đặt và chạy dự án](#9-cài-đặt-và-chạy-dự-án)
10. [Tài khoản đăng nhập mẫu](#10-tài-khoản-đăng-nhập-mẫu)
11. [Kiểm thử](#11-kiểm-thử)
12. [Đóng gói để nộp hoặc chạy trên máy khác](#12-đóng-gói-để-nộp-hoặc-chạy-trên-máy-khác)
13. [Quy trình làm việc với Git](#13-quy-trình-làm-việc-với-git)
14. [Quy định khi phát triển code](#14-quy-định-khi-phát-triển-code)
15. [Xử lý lỗi thường gặp](#15-xử-lý-lỗi-thường-gặp)

---

## 1. Giới thiệu

LUMINA là phần mềm quản lý cửa hàng thời trang chạy trên Windows, viết bằng **C# Windows Forms** và **SQL Server**.
Phần mềm phục vụ trọn quy trình của một cửa hàng: nhập hàng từ nhà cung cấp, quản lý tồn kho, bán hàng tại quầy, in hóa đơn, đổi hàng và thống kê doanh thu.

Dự án làm theo nhóm 5 thành viên, mỗi người phụ trách một số module và làm việc trên nhánh Git riêng.

## 2. Chức năng chính

| Module | Nội dung |
|---|---|
| **Đăng nhập, người dùng** | Đăng nhập, đổi mật khẩu, quản lý tài khoản nhân viên (thêm, sửa, khóa/mở), gán vai trò. Mật khẩu được băm bằng PBKDF2. |
| **Tổng quan (Dashboard)** | Doanh thu, số đơn, sản phẩm sắp hết hàng, đơn cần xử lý, sản phẩm bán chạy, hoạt động gần đây. |
| **Sản phẩm và biến thể** | Thêm sản phẩm, thêm nhiều biến thể (màu/cỡ) cùng lúc, sửa giá, ngừng bán/mở bán lại, xóa (khi chưa phát sinh giao dịch). Mã sản phẩm tự sinh. |
| **Danh mục** | Màu sắc, kích cỡ, thương hiệu: thêm, sửa, ngừng hoạt động/hoạt động lại, tìm kiếm và lọc theo trạng thái. |
| **Khách hàng** | Thêm, cập nhật, tìm kiếm, xem lịch sử mua hàng của từng khách. |
| **Nhà cung cấp** | Thêm, cập nhật, ngừng hoạt động, mã tự sinh (NCC-001...), gán thương hiệu cho nhà cung cấp. |
| **Nhập kho** | Lập phiếu nhập từ nhà cung cấp (chỉ chọn sản phẩm thuộc thương hiệu của nhà cung cấp đó), lưu ở trạng thái *Chờ xác nhận*, xác nhận để cộng tồn kho, in phiếu nhập. |
| **Tồn kho** | Xem tồn theo biến thể, kiểm kê điều chỉnh, lịch sử biến động kho. |
| **Bán hàng tại quầy (POS)** | Chọn sản phẩm theo màu/cỡ, giỏ hàng có nút +/−, giảm giá, chọn khách, hình thức thanh toán; *Thanh toán* (trừ kho, ghi doanh thu) hoặc *Lưu đơn* (đặt trước, chưa trừ kho). |
| **Đơn hàng** | Danh sách và chi tiết đơn, xác nhận đơn chờ, hủy đơn, in hóa đơn. |
| **Đổi hàng** | Tìm hóa đơn gốc theo mã hoặc tên khách, chọn dòng hàng và sản phẩm thay thế, tính chênh lệch tiền. |
| **Báo cáo** | Doanh thu theo ngày/tháng/năm, biểu đồ, thống kê bán chạy. |
| **In chứng từ** | Hóa đơn bán hàng khổ bill **K80 (80 mm)**, phiếu nhập và phiếu đổi khổ A4; xem trước trước khi in hoặc lưu PDF. |

## 3. Vai trò và phân quyền

Hệ thống có 4 vai trò. Quyền được kiểm tra ở **tầng BLL** (không chỉ ẩn nút trên giao diện).

| Chức năng | Admin | Nhân viên bán hàng | Nhân viên kho | Kế toán |
|---|:-:|:-:|:-:|:-:|
| Tổng quan | Xem | Xem | Xem | Xem |
| Quản lý người dùng | Ghi | – | – | – |
| Sản phẩm, Danh mục | Ghi | Xem | Ghi | Xem |
| Nhà cung cấp | Ghi | – | Ghi | Xem |
| Nhập kho | Xem | – | Ghi | Xem |
| Tồn kho | Xem | Xem | Ghi | Xem |
| Bán hàng | Ghi | Ghi | – | – |
| Đơn hàng | Ghi | Ghi | – | Xem |
| Đổi hàng | Xem | Ghi | – | Xem |
| Khách hàng | Ghi | Ghi | – | Xem |
| Báo cáo | Xem | – | – | Xem |

*Xem* là được vào màn hình và đọc dữ liệu; *Ghi* là được thêm, sửa, xóa và xác nhận. Ma trận cụ thể nằm trong `LuminaApp/Common/PhanQuyen.cs` và có test kiểm tra (`MaTranPhanQuyenTests`).

## 4. Công nghệ sử dụng

| Thành phần | Công nghệ |
|---|---|
| Ngôn ngữ | C# |
| Giao diện | Windows Forms (.NET 10, `net10.0-windows`) |
| Cơ sở dữ liệu | Microsoft SQL Server |
| ORM | Entity Framework Core 10 (truy vấn bằng LINQ) |
| Cấu hình | `appsettings.json`, Microsoft.Extensions.Hosting / Dependency Injection |
| Kiểm thử | xUnit trên SQL Server thật (cơ sở dữ liệu thử `LuminaTest`) |
| IDE | Visual Studio |
| Quản lý mã nguồn | Git và GitHub |

## 5. Kiến trúc và cấu trúc thư mục

### 5.1. Mô hình 3 tầng

```text
GUI (màn hình)  →  BLL (nghiệp vụ)  →  DAL (truy cập dữ liệu)  →  SQL Server
        ↑________________ DTO (đối tượng truyền dữ liệu giữa các tầng) ________________↑
```

- **GUI:** giao diện Windows Forms, chỉ nhận thao tác người dùng và hiển thị kết quả.
- **BLL:** các lớp `*Service`; kiểm tra dữ liệu, quy tắc nghiệp vụ và phân quyền.
- **DAL:** các lớp `*Repository`; làm việc với database qua `AppDbContext` (EF Core) bằng LINQ.
- **DTO:** lớp dữ liệu thuần để chuyển giữa các tầng.

Quy tắc: **không** viết truy vấn database trong GUI. Mọi thao tác dữ liệu đi qua BLL rồi DAL.

### 5.2. Cấu trúc thư mục

```text
NHOM5-LUMINA-HeThongQuanLyCuaHangQuanAo/
│
├── Database/
│   ├── LuminaDB.sql                     Tạo cấu trúc database (chạy trước)
│   ├── LuminaData.sql                   Dữ liệu mẫu (chạy sau)
│   ├── Patch_MauSac_TrangThai.sql       Nâng cấp DB cũ: cột TrangThai của màu sắc
│   ├── Patch_ThuongHieu_NhaCungCap.sql  Nâng cấp DB cũ: thương hiệu thuộc nhà cung cấp
│   └── LuminaDB_Full_Backup.sql         Bản sao lưu cũ (tham khảo)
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
├── LuminaApp.Tests/                     Bộ kiểm thử (90 test)
├── BaoCaoKiemThu.md                     Báo cáo kiểm thử
├── .gitattributes
├── .gitignore
└── README.md
```

## 6. Cơ sở dữ liệu

Database `LuminaDB` gồm **16 bảng**:

| Nhóm | Bảng |
|---|---|
| Người dùng | `tblVaiTro`, `tblTaiKhoan` |
| Danh mục | `tblThuongHieu`, `tblMauSac`, `tblKichCo` |
| Sản phẩm | `tblSanPham`, `tblBienThe` (mỗi biến thể = một cặp màu/cỡ, có giá bán, giá nhập, tồn) |
| Đối tác | `tblKhachHang`, `tblNhaCungCap` |
| Nhập hàng | `tblPhieuNhap`, `tblChiTietPhieuNhap` |
| Bán hàng | `tblHoaDon`, `tblChiTietBan` |
| Đổi hàng | `tblPhieuDoiTra`, `tblChiTietDoiTra` |
| Kho | `tblLichSuKho` |

Đặc điểm:

- Ràng buộc ở mức CSDL: khóa chính, UNIQUE (email, SĐT, tên đăng nhập), khóa ngoại, CHECK (giá và số lượng không âm), giá trị mặc định và chỉ mục tìm kiếm.
- **Không dùng trigger, view, stored procedure hay function.** Toàn bộ nghiệp vụ (trừ kho, ghi doanh thu, đổi hàng, phân quyền...) nằm ở tầng BLL/DAL và chạy trong transaction của EF Core.
- Mã hiển thị (DH-0001, SP-001, NCC-001...) sinh từ cột IDENTITY; SQL Server không dùng lại số đã cấp nên mã có thể có khoảng trống sau khi xóa hoặc lỗi.

## 7. Quy tắc nghiệp vụ quan trọng

- **Bán hàng:** *Thanh toán* trừ tồn kho ngay và ghi doanh thu; *Lưu đơn* tạo đơn *Chờ xác nhận*, chưa trừ kho. Chỉ sản phẩm đang bán và còn tồn mới hiện ở màn Bán hàng; không bán vượt tồn của từng biến thể.
- **Giá:** giá nhập không được lớn hơn giá bán; ô giá chỉ nhận chữ số.
- **Nhập kho:** phiếu *Chờ xác nhận* chưa cộng tồn và chưa in được; chỉ khi *Xác nhận nhập* mới cộng tồn, ghi lịch sử kho và cho in phiếu. Chỉ chọn được sản phẩm thuộc thương hiệu của nhà cung cấp đã chọn.
- **Đổi hàng:** chỉ đổi hóa đơn đã hoàn tất, **mỗi hóa đơn chỉ được đổi hàng 1 lần**; số lượng đổi không vượt số đã mua. Hóa đơn gốc đã đổi hiển thị nhãn *Hoàn tất · Đã đổi hàng*.
- **Xóa và ngừng hoạt động:** dữ liệu đã phát sinh giao dịch không xóa được mà chỉ *Ngừng hoạt động* (danh mục, sản phẩm, nhà cung cấp, khách hàng...).
- **Hóa đơn in:** hóa đơn bán hàng in khổ K80; nếu hóa đơn đã đổi hàng, phần ghi chú in rõ *đã đổi sản phẩm nào, lấy sản phẩm nào*.

## 8. Yêu cầu môi trường

1. Windows 10/11.
2. **Visual Studio 2022 trở lên** với workload *.NET desktop development*, hoặc **.NET 10 SDK**.
3. **Microsoft SQL Server** (Express hoặc Developer đều được).
4. **SQL Server Management Studio (SSMS)**.
5. Git.
6. Kết nối mạng ở lần build đầu tiên (tải các gói NuGet).

## 9. Cài đặt và chạy dự án

### Bước 1: Lấy mã nguồn

```bash
git clone https://github.com/nghuyenlinhdo2006-cmd/NHOM5-LUMINA-HeThongQuanLyCuaHangQuanAo.git
cd NHOM5-LUMINA-HeThongQuanLyCuaHangQuanAo
```

Nếu đã có sẵn mã nguồn, cập nhật bản mới nhất:

```bash
git checkout main
git pull origin main
```

### Bước 2: Tạo cơ sở dữ liệu

Trong SSMS (kết nối bằng Windows Authentication), mở và chạy lần lượt:

1. `Database/LuminaDB.sql` – tạo database `LuminaDB`, 16 bảng, ràng buộc và chỉ mục.
2. `Database/LuminaData.sql` – nạp dữ liệu mẫu (vai trò, tài khoản, thương hiệu, sản phẩm, biến thể, khách hàng, nhà cung cấp, phiếu nhập, hóa đơn, phiếu đổi size).

Hoặc chạy bằng dòng lệnh (thay `localhost` nếu SQL Server có tên khác):

```powershell
sqlcmd -S localhost -E -I -f 65001 -i Database\LuminaDB.sql
sqlcmd -S localhost -E -I -f 65001 -i Database\LuminaData.sql
```

Cả hai script chạy lại nhiều lần vẫn an toàn (không bị trùng dữ liệu).
Nếu bạn đã có database cũ nhưng thiếu cột mới, chạy thêm hai file `Patch_*.sql` thay vì tạo lại.

### Bước 3: Cấu hình chuỗi kết nối

1. Vào thư mục `LuminaApp`.
2. Sao chép `appsettings.example.json` thành `appsettings.json`:

```powershell
Copy-Item LuminaApp\appsettings.example.json LuminaApp\appsettings.json
```

3. Mở `appsettings.json` và sửa `Server=` cho đúng SQL Server trên máy bạn:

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

Không đưa file `appsettings.json` lên GitHub (đã nằm trong `.gitignore`).

### Bước 4: Chạy ứng dụng

**Cách 1 – Visual Studio:** mở `LuminaApp/LuminaApp.csproj`, đặt `LuminaApp` làm Startup Project, đợi NuGet restore xong rồi nhấn **F5**.

**Cách 2 – Dòng lệnh:**

```powershell
dotnet run --project LuminaApp\LuminaApp.csproj
```

## 10. Tài khoản đăng nhập mẫu

| Tên đăng nhập | Họ tên | Vai trò | Mật khẩu |
|---|---|---|---|
| `admin` | Ngân | Admin | `Lumina@123` |
| `kho01` | Vân | Nhân viên kho | `Lumina@123` |
| `banhang01` | Thu | Nhân viên bán hàng | `Lumina@123` |
| `ketoan01` | Kế toán mẫu | Kế toán | `Lumina@123` |

Dữ liệu mẫu lưu mật khẩu dạng giá trị đánh dấu; ứng dụng tự đặt mật khẩu mặc định `Lumina@123` (băm PBKDF2) ở lần đăng nhập đầu tiên. Nên đổi mật khẩu sau khi đăng nhập.

## 11. Kiểm thử

Bộ kiểm thử gồm **90 test** (phân quyền, nghiệp vụ bán hàng, nhập kho, đổi hàng, danh mục, sản phẩm...). Test chạy trên SQL Server thật: mỗi lần chạy sẽ sao chép `LuminaDB` sang database tạm `LuminaTest`, **không làm hỏng dữ liệu thật**.

```powershell
dotnet test LuminaApp.Tests\LuminaApp.Tests.csproj
```

Yêu cầu: database `LuminaDB` đã được tạo (bước 2) và `appsettings.json` đã cấu hình. Chi tiết kết quả xem `BaoCaoKiemThu.md`.

## 12. Đóng gói để nộp hoặc chạy trên máy khác

**Cách 1 – Nộp mã nguồn:** nén `LuminaApp`, `LuminaApp.Tests`, `Database`, `README.md`, `BaoCaoKiemThu.md`. Bỏ các thư mục `bin`, `obj`, `.vs`. Người nhận làm theo mục 9.

**Cách 2 – Bản chạy sẵn (không cần Visual Studio):**

```powershell
dotnet publish LuminaApp\LuminaApp.csproj -c Release -r win-x64 --self-contained true -o Publish\LuminaApp
```

Copy thêm `appsettings.json` vào cùng thư mục với `LuminaApp.exe`. Máy chạy vẫn cần SQL Server và đã chạy hai file SQL ở mục 9.

## 13. Quy trình làm việc với Git

Mỗi thành viên làm việc trên nhánh riêng:

| Thành viên | Nhánh Git |
|---|---|
| Ngo | `Ngo` |
| Duyen | `Duyen` |
| Linh | `Linh` |
| Van | `Van` |
| Thu | `Thu` |

### 13.1. Lần đầu

```bash
git clone https://github.com/nghuyenlinhdo2006-cmd/NHOM5-LUMINA-HeThongQuanLyCuaHangQuanAo.git
cd NHOM5-LUMINA-HeThongQuanLyCuaHangQuanAo
git fetch origin
git switch Ngo        # thay Ngo bằng nhánh của bạn
```

### 13.2. Trước khi code – cập nhật từ main

```bash
git switch Ngo
git pull origin Ngo
git fetch origin
git merge origin/main
```

Nếu có xung đột, xử lý và kiểm tra build lại trước khi tiếp tục.

### 13.3. Sau khi xong việc

```bash
git status
git add .
git commit -m "Mo ta ngan gon cong viec"
git push origin Ngo
```

### 13.4. Đưa code vào main

Nhóm trưởng (Linh) chịu trách nhiệm tích hợp. Các thành viên khác tạo Pull Request từ nhánh của mình vào `main` trên GitHub và chỉ merge khi đã build và chạy thử.

Lưu ý: nếu `main` vừa bị cập nhật lịch sử và `git pull` báo lệch nhánh, đồng bộ lại bằng lệnh sau (lệnh này xóa thay đổi chưa commit trên máy, hãy commit hoặc `git stash` trước):

```bash
git fetch origin
git reset --hard origin/main
```

## 14. Quy định khi phát triển code

- Giữ cấu trúc thư mục và mô hình GUI – BLL – DAL.
- Không sửa `AppDbContext`, Entity, `Program.cs` hoặc cấu trúc database khi chưa thống nhất với nhóm.
- Không đổi tên class, file, phương thức đang được module khác dùng.
- Không đưa `appsettings.json` lên GitHub.
- Chạy *Build Solution* và `dotnet test` trước khi commit.
- Code theo phong cách dễ đọc: khai báo kiểu rõ ràng, `if/else` và `foreach` có ngoặc, chia truy vấn LINQ thành từng bước, có chú thích tiếng Việt trên mỗi hàm.
- Không viết truy vấn database trong tầng GUI.

## 15. Xử lý lỗi thường gặp

| Hiện tượng | Cách xử lý |
|---|---|
| Không kết nối được SQL Server khi đăng nhập | Sửa `Server=` trong `appsettings.json` cho đúng tên SQL Server của máy; kiểm tra dịch vụ SQL Server đang chạy. |
| Lỗi "Cannot open database LuminaDB" | Chưa chạy `Database/LuminaDB.sql`. |
| Đăng nhập không được | Chạy `Database/LuminaData.sql`; dùng mật khẩu `Lumina@123`. |
| Báo thiếu cột (ví dụ `TrangThai` của `tblMauSac`, `MaNhaCungCap` của `tblThuongHieu`) | Database cũ chưa nâng cấp: chạy các file `Database/Patch_*.sql`. |
| Build lỗi thiếu gói NuGet | Kết nối mạng và *Restore NuGet Packages*. |
| Không thấy thư mục `Database` trong Solution Explorer | Thư mục `Database` nằm ngoài dự án, ở gốc repository; mở bằng File Explorer. |
| Khi in PDF bị sai khổ giấy | Khi *Microsoft Print to PDF* đổi khổ giấy thì nội dung vẫn đúng; chọn máy in thật hoặc xem trước trước khi in. |

---

*Dự án phục vụ học tập, không dùng cho mục đích thương mại.*
