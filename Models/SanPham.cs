using System;
using System.Collections.Generic;

namespace Models
{
    public partial class SanPham
    {
        public SanPham()
        {
            TuyChanSanPhams = new HashSet<TuyChanSanPham>();
            ChiTietDonHangs = new HashSet<ChiTietDonHang>();
        }

        public int SanPhamId { get; set; }
        public string TenSanPham { get; set; } = null!;
        public string? MoTa { get; set; }
        public string? HinhAnh { get; set; }
        public int DanhMucId { get; set; }
        public bool IsActive { get; set; } = true;

        public virtual DanhMuc DanhMuc { get; set; } = null!;
        public virtual ICollection<TuyChanSanPham> TuyChanSanPhams { get; set; }
        public virtual ICollection<ChiTietDonHang> ChiTietDonHangs { get; set; }
    }
}
