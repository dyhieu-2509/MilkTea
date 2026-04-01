using System;
using System.Collections.Generic;

namespace DTOs
{
    public class RevenueReportDTO
    {
        public decimal TongDoanhThu { get; set; }
        public int TongSoDonHang { get; set; }
        public decimal DoanhThuTrungBinhMoiDon { get; set; }
        public DateTime TuNgay { get; set; }
        public DateTime DenNgay { get; set; }
    }

    public class TopProductDTO
    {
        public int SanPhamId { get; set; }
        public string TenSanPham { get; set; } = null!;
        public int TongSoLuongBan { get; set; }
        public decimal TongDoanhThu { get; set; }
    }

    public class ShiftSummaryDTO
    {
        public int CaId { get; set; }
        public string? TenNhanVien { get; set; }
        public DateTime ThoiGianBatDau { get; set; }
        public DateTime? ThoiGianKetThuc { get; set; }
        public int TongSoDonHang { get; set; }
        public decimal TongDoanhThu { get; set; }
        public decimal SoTienMoCa { get; set; }
        public decimal? SoTienDongCa { get; set; }
        public decimal? ChenhLechTienMat { get; set; }
    }
}
