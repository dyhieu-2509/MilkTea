using System;
using System.Collections.Generic;

namespace Models
{
    public partial class Ca
    {
        public Ca()
        {
            DonHangs = new HashSet<DonHang>();
        }

        public int CaId { get; set; }
        public string NhanVienId { get; set; } = null!;
        public DateTime ThoiGianBatDau { get; set; }
        public DateTime? ThoiGianKetThuc { get; set; }
        public decimal SoTienMoCa { get; set; }
        public decimal? SoTienDongCa { get; set; }
        public decimal? TongDoanhThuCa { get; set; }
        public string TrangThai { get; set; } = "DangMo"; // DangMo, DaDong

        public virtual NhanVien NhanVien { get; set; } = null!;
        public virtual ICollection<DonHang> DonHangs { get; set; }
    }
}
