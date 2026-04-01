using System;

namespace DTOs
{
    public class CreateNhanVienDTO
    {
        public string HoTen { get; set; } = null!;
        public string TenDangNhap { get; set; } = null!;
        public string MatKhau { get; set; } = null!;
        public string VaiTro { get; set; } = null!; // QuanLy, ThuNgan, PhaChe
        public string? SoDienThoai { get; set; }
        public string? Email { get; set; }
    }

    public class ReadNhanVienDTO
    {
        public string NhanVienId { get; set; } = null!;
        public string HoTen { get; set; } = null!;
        public string TenDangNhap { get; set; } = null!;
        public string VaiTro { get; set; } = null!;
        public string? SoDienThoai { get; set; }
        public string? Email { get; set; }
        public bool IsActive { get; set; }
        public DateTime NgayTao { get; set; }
    }

    public class UpdateNhanVienDTO
    {
        public string? HoTen { get; set; }
        public string? VaiTro { get; set; }
        public string? SoDienThoai { get; set; }
        public string? Email { get; set; }
        public bool? IsActive { get; set; }
    }
}
