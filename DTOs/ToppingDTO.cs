using System;

namespace DTOs
{
    public class CreateToppingDTO
    {
        public string TenTopping { get; set; } = null!;
        public decimal GiaCongThem { get; set; }
    }

    public class ReadToppingDTO
    {
        public int ToppingId { get; set; }
        public string TenTopping { get; set; } = null!;
        public decimal GiaCongThem { get; set; }
        public bool IsActive { get; set; }
    }

    public class UpdateToppingDTO
    {
        public string? TenTopping { get; set; }
        public decimal? GiaCongThem { get; set; }
        public bool? IsActive { get; set; }
    }
}
