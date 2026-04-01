using System;

namespace Models
{
    public partial class ThanhToan
    {
        public int ThanhToanId { get; set; }
        public int DonHangId { get; set; }
        public string PhuongThuc { get; set; } = null!; // TienMat, ChuyenKhoan, QRCode
        public decimal SoTien { get; set; }
        public DateTime ThoiGianThanhToan { get; set; } = DateTime.Now;
        public string TrangThai { get; set; } = "ChoXacNhan"; // ChoXacNhan, DaThanhToan, Huy
        public string? TransactionRef { get; set; }

        public virtual DonHang DonHang { get; set; } = null!;
    }
}
