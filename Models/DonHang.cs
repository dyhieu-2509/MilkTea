using System;
using System.Collections.Generic;

namespace Models
{
    public partial class DonHang
    {
        public DonHang()
        {
            ChiTietDonHangs = new HashSet<ChiTietDonHang>();
        }

        public int DonHangId { get; set; }
        public string NhanVienId { get; set; } = null!;
        public int? KhachHangId { get; set; }
        public int? CaId { get; set; }
        public int? VoucherId { get; set; }
        public DateTime ThoiGianTao { get; set; } = DateTime.Now;
        public decimal TongTienGoc { get; set; }
        public decimal TongTienSauGiam { get; set; }
        public string TrangThai { get; set; } = "ChoPhaChe"; // ChoPhaChe, DangPha, HoanThanh, Huy, DaThanhToan
        public string? GhiChu { get; set; }
        public string? LyDoHuy { get; set; }

        public virtual NhanVien NhanVien { get; set; } = null!;
        public virtual KhachHang? KhachHang { get; set; }
        public virtual Ca? Ca { get; set; }
        public virtual Voucher? Voucher { get; set; }
        public virtual ICollection<ChiTietDonHang> ChiTietDonHangs { get; set; }
        public virtual ThanhToan? ThanhToan { get; set; }
    }
}
