using System;

namespace DTOs
{
    public class TokenDTO
    {
        public string AccessToken { get; set; } = null!;
        public string RefreshToken { get; set; } = null!;
        public string NhanVienId { get; set; } = null!;
        public string HoTen { get; set; } = null!;
        public string VaiTro { get; set; } = null!;
    }
}
