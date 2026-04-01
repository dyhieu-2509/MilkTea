using System;

namespace DTOs
{
    public class CreateDanhMucDTO
    {
        public string TenDanhMuc { get; set; } = null!;
        public string? MoTa { get; set; }
    }

    public class ReadDanhMucDTO
    {
        public int DanhMucId { get; set; }
        public string TenDanhMuc { get; set; } = null!;
        public string? MoTa { get; set; }
        public bool IsActive { get; set; }
    }

    public class UpdateDanhMucDTO
    {
        public string? TenDanhMuc { get; set; }
        public string? MoTa { get; set; }
        public bool? IsActive { get; set; }
    }
}
