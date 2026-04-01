using System;
using System.Collections.Generic;

namespace Models
{
    public partial class Voucher
    {
        public int VoucherId { get; set; }
        public string MaVoucher { get; set; } = null!;
        public string LoaiGiamGia { get; set; } = null!; // PhanTram, SoTien
        public decimal GiaTriGiam { get; set; }
        public decimal? GiaTriDonToiThieu { get; set; }
        public DateTime? NgayHetHan { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
