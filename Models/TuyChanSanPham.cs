using System;
using System.Collections.Generic;

namespace Models
{
    public partial class TuyChanSanPham
    {
        public TuyChanSanPham()
        {
            ChiTietDonHangs = new HashSet<ChiTietDonHang>();
        }

        public int TuyChanId { get; set; }
        public int SanPhamId { get; set; }
        public string TenSize { get; set; } = null!; // S, M, L
        public decimal Gia { get; set; }

        public virtual SanPham SanPham { get; set; } = null!;
        public virtual ICollection<ChiTietDonHang> ChiTietDonHangs { get; set; }
    }
}
