using System;

namespace DTOs
{
    public class CreateKhachHangDTO
    {
        public string HoTen { get; set; } = null!;
        public string SoDienThoai { get; set; } = null!;
        public string? Email { get; set; }
    }

    public class ReadKhachHangDTO
    {
        public int KhachHangId { get; set; }
        public string HoTen { get; set; } = null!;
        public string SoDienThoai { get; set; } = null!;
        public string? Email { get; set; }
        public int DiemTichLuy { get; set; }
        public DateTime NgayTao { get; set; }
    }

    public class UpdateKhachHangDTO
    {
        public string? HoTen { get; set; }
        public string? SoDienThoai { get; set; }
        public string? Email { get; set; }
    }
}
