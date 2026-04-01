using System;
using System.Collections.Generic;

namespace Models
{
    public partial class Topping
    {
        public Topping()
        {
            ChiTietToppings = new HashSet<ChiTietTopping>();
        }

        public int ToppingId { get; set; }
        public string TenTopping { get; set; } = null!;
        public decimal GiaCongThem { get; set; }
        public bool IsActive { get; set; } = true;

        public virtual ICollection<ChiTietTopping> ChiTietToppings { get; set; }
    }
}
