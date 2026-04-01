using System;
using System.Collections.Generic;

namespace DTOs
{
    public class CreateSanPhamDTO
    {
        public string TenSanPham { get; set; } = null!;
        public string? MoTa { get; set; }
        public string? HinhAnh { get; set; }
        public int DanhMucId { get; set; }
    }

    public class ReadSanPhamDTO
    {
        public int SanPhamId { get; set; }
        public string TenSanPham { get; set; } = null!;
        public string? MoTa { get; set; }
        public string? HinhAnh { get; set; }
        public int DanhMucId { get; set; }
        public string? TenDanhMuc { get; set; }
        public bool IsActive { get; set; }
    }

    public class UpdateSanPhamDTO
    {
        public string? TenSanPham { get; set; }
        public string? MoTa { get; set; }
        public string? HinhAnh { get; set; }
        public int? DanhMucId { get; set; }
        public bool? IsActive { get; set; }
    }

    public class TuyChanSanPhamDTO
    {
        public int TuyChanId { get; set; }
        public string TenSize { get; set; } = null!;
        public decimal Gia { get; set; }
    }

    public class CreateTuyChanDTO
    {
        public string TenSize { get; set; } = null!;
        public decimal Gia { get; set; }
    }
}
