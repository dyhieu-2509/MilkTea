using System;

namespace DTOs
{
    public class MoCaDTO
    {
        public decimal SoTienMoCa { get; set; }
    }

    public class DongCaDTO
    {
        public int CaId { get; set; }
        public decimal SoTienDongCa { get; set; }
    }

    public class ReadCaDTO
    {
        public int CaId { get; set; }
        public string NhanVienId { get; set; } = null!;
        public string? TenNhanVien { get; set; }
        public DateTime ThoiGianBatDau { get; set; }
        public DateTime? ThoiGianKetThuc { get; set; }
        public decimal SoTienMoCa { get; set; }
        public decimal? SoTienDongCa { get; set; }
        public decimal? TongDoanhThuCa { get; set; }
        public string TrangThai { get; set; } = null!;
    }
}
