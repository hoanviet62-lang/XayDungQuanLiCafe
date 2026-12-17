# HỆ THỐNG QUẢN LÝ QUÁN CAFE & TRÀ SỮA

Đồ án môn học xây dựng ứng dụng desktop quản lý vận hành quán Cafe – Trà sữa theo mô hình kiến trúc **3 lớp (3-Tier Architecture)** trên nền tảng **C# WinForms (.NET)** kết hợp **Microsoft SQL Server**.

---

## 1. Phân Công Thành Viên Nhóm

| STT | Họ và Tên | Phân Mảng Phụ Trách | Các Form Chức Năng Chính |
| :-: | :--- | :--- | :--- |
| **01** | **Bùi Lê Hoàn** | **Phần 1: Bán hàng & Khách hàng** | • Lập hóa đơn & Order tại quầy POS (`FrmLapHoaDonPOS.cs`)<br>• Quản lý danh sách hóa đơn & thanh toán (`FrmQuanLyHoaDon.cs`)<br>• Quản lý khách hàng & tích điểm (`FrmKhachHangTichDiem.cs`) |
| **02** | **Nguyễn Tiến Nhật Minh** | **Phần 2: Thực đơn & Kho nguyên liệu** | • Quản lý danh mục đồ uống & bánh ngọt (`FrmDanhMucMon.cs`)<br>• Quản lý thực đơn, giá bán & trạng thái (`FrmQuanLyMonAn.cs`)<br>• Quản lý kho & nhập nguyên liệu (`FrmKhoNguyenLieu.cs`) |
| **03** | **Nguyễn Văn Lộc** | **Phần 3: Bàn, Nhân sự & Thống kê** | • Quản lý sơ đồ bàn & trạng thái phục vụ (`FrmQuanLyBan.cs`)<br>• Quản lý hồ sơ nhân viên & tài khoản (`FrmQuanLyNhanVien.cs`)<br>• Báo cáo thống kê doanh thu (`FrmThongKe.cs`) |

## 2. Công Nghệ & Kiến Trúc Hệ Thống

- **Ngôn ngữ & Giao diện:** C# (.NET WinForms)
- **Cơ sở dữ liệu:** Microsoft SQL Server (Tên CSDL: `QuanLyQuanAnDB`)
- **Thư viện kết nối:** `Microsoft.Data.SqlClient` (ADO.NET)
- **Kiến trúc 3 lớp (3-Tier):**
  - `DTO` (*Data Transfer Object*): Định nghĩa các lớp đối tượng ánh xạ dữ liệu giữa các tầng (`BanHangDTO.cs`, `MenuInventoryDTO.cs`).
  - `DAL` (*Data Access Layer*): Kết nối SQL Server qua `DatabaseHelper.cs`, thực thi truy vấn tham số hóa (`SqlParameter`) chống SQL Injection và xử lý giao dịch (`SqlTransaction`) (`BanHangDAL.cs`, `MenuInventoryDAL.cs`).
  - `BUS` (*Business Logic Layer*): Kiểm tra tính hợp lệ dữ liệu và xử lý nghiệp vụ trước khi gọi xuống tầng `DAL` (`BanHangBUS.cs`, `MenuInventoryBUS.cs`).
  - `Forms` (*Presentation Layer*): Giao diện tương tác người dùng WinForms gồm `FrmDangNhap.cs`, `FrmMain.cs` và 9 Form chức năng.

---

## 3. Cấu Trúc Thư Mục Dự Án

```text
XayDungQuanLiCafe-main/
├── src/
│   ├── BUS/
│   │   ├── BanHangBUS.cs
│   │   └── MenuInventoryBUS.cs
│   ├── DAL/
│   │   ├── BanHangDAL.cs
│   │   ├── DatabaseHelper.cs
│   │   └── MenuInventoryDAL.cs
│   ├── DTO/
│   │   ├── BanHangDTO.cs
│   │   └── MenuInventoryDTO.cs
│   └── Forms/
│       ├── FrmDangNhap.cs
│       ├── FrmDanhMucMon.cs
│       ├── FrmKhachHangTichDiem.cs
│       ├── FrmKhoNguyenLieu.cs
│       ├── FrmLapHoaDonPOS.cs
│       ├── FrmMain.cs
│       ├── FrmMain.resx
│       ├── FrmQuanLyBan.cs
│       ├── FrmQuanLyBan.resx
│       ├── FrmQuanLyHoaDon.cs
│       ├── FrmQuanLyMonAn.cs
│       ├── FrmQuanLyNhanVien.cs
│       ├── FrmQuanLyNhanVien.resx
│       └── FrmThongKe.cs
└── README.md
```