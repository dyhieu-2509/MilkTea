using System;
using System.Collections.Generic;

namespace DTOs
{
    public class ChiTietOrderItemDTO
    {
        public int SanPhamId { get; set; }
        public int? TuyChanId { get; set; }
        public List<int> ToppingIds { get; set; } = new();
        public int SoLuong { get; set; }
        public string? GhiChu { get; set; }
    }

    public class CreateDonHangDTO
    {
        public int? KhachHangId { get; set; }
        public int? CaId { get; set; }
        public string? MaVoucher { get; set; }
        public string? GhiChu { get; set; }
        public List<ChiTietOrderItemDTO> ChiTiets { get; set; } = new();
    }

    public class CalculateOrderDTO
    {
        public string? MaVoucher { get; set; }
        public List<ChiTietOrderItemDTO> ChiTiets { get; set; } = new();
    }

    public class CalculateResultDTO
    {
        public decimal TongTienGoc { get; set; }
        public decimal GiamGia { get; set; }
        public decimal TongTienSauGiam { get; set; }
        public List<ChiTietResultDTO> ChiTiets { get; set; } = new();
    }

    public class ChiTietResultDTO
    {
        public int SanPhamId { get; set; }
        public string TenSanPham { get; set; } = null!;
        public string? TenSize { get; set; }
        public int SoLuong { get; set; }
        public decimal GiaSanPham { get; set; }
        public decimal GiaTopping { get; set; }
        public decimal ThanhTien { get; set; }
        public List<string> Toppings { get; set; } = new();
    }

    public class ReadDonHangDTO
    {
        public int DonHangId { get; set; }
        public string NhanVienId { get; set; } = null!;
        public string? TenNhanVien { get; set; }
        public int? KhachHangId { get; set; }
        public string? TenKhachHang { get; set; }
        public int? CaId { get; set; }
        public DateTime ThoiGianTao { get; set; }
        public decimal TongTienGoc { get; set; }
        public decimal TongTienSauGiam { get; set; }
        public string TrangThai { get; set; } = null!;
        public string? GhiChu { get; set; }
        public List<ReadChiTietDonHangDTO> ChiTiets { get; set; } = new();
    }

    public class ReadChiTietDonHangDTO
    {
        public int ChiTietId { get; set; }
        public int SanPhamId { get; set; }
        public string TenSanPham { get; set; } = null!;
        public string? TenSize { get; set; }
        public int SoLuong { get; set; }
        public decimal GiaLucMua { get; set; }
        public string? GhiChu { get; set; }
        public List<string> Toppings { get; set; } = new();
    }

    public class UpdateTrangThaiDonHangDTO
    {
        public string TrangThai { get; set; } = null!;
        public string? LyDoHuy { get; set; }
    }
}
