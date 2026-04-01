using System;

namespace Models
{
    public partial class ChiTietTopping
    {
        public int Id { get; set; }
        public int ChiTietId { get; set; }
        public int ToppingId { get; set; }
        public decimal GiaLucMua { get; set; }

        public virtual ChiTietDonHang ChiTiet { get; set; } = null!;
        public virtual Topping Topping { get; set; } = null!;
    }
}
