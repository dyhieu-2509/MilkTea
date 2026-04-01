using System;
using System.Collections.Generic;

namespace Models
{
    public partial class NhanVien
    {
        public NhanVien()
        {
            DonHangs = new HashSet<DonHang>();
            Cas = new HashSet<Ca>();
        }

        public string NhanVienId { get; set; } = null!;
        public string HoTen { get; set; } = null!;
        public string TenDangNhap { get; set; } = null!;
        public string MatKhauHash { get; set; } = null!;
        public string VaiTro { get; set; } = null!; // QuanLy, ThuNgan, PhaChe
        public string? SoDienThoai { get; set; }
        public string? Email { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime NgayTao { get; set; } = DateTime.Now;
        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenHetHan { get; set; }

        public virtual ICollection<DonHang> DonHangs { get; set; }
        public virtual ICollection<Ca> Cas { get; set; }
    }
}
