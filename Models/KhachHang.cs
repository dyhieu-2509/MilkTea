using System;
using System.Collections.Generic;

namespace Models
{
    public partial class KhachHang
    {
        public KhachHang()
        {
            DonHangs = new HashSet<DonHang>();
        }

        public int KhachHangId { get; set; }
        public string HoTen { get; set; } = null!;
        public string SoDienThoai { get; set; } = null!;
        public string? Email { get; set; }
        public int DiemTichLuy { get; set; } = 0;
        public DateTime NgayTao { get; set; } = DateTime.Now;

        public virtual ICollection<DonHang> DonHangs { get; set; }
    }
}
