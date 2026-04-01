using System;
using System.Collections.Generic;

namespace Models
{
    public partial class ChiTietDonHang
    {
        public ChiTietDonHang()
        {
            ChiTietToppings = new HashSet<ChiTietTopping>();
        }

        public int ChiTietId { get; set; }
        public int DonHangId { get; set; }
        public int SanPhamId { get; set; }
        public int? TuyChanId { get; set; }
        public int SoLuong { get; set; }
        public decimal GiaLucMua { get; set; }
        public string? GhiChu { get; set; }

        public virtual DonHang DonHang { get; set; } = null!;
        public virtual SanPham SanPham { get; set; } = null!;
        public virtual TuyChanSanPham? TuyChan { get; set; }
        public virtual ICollection<ChiTietTopping> ChiTietToppings { get; set; }
    }
}
