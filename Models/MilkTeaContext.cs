using Microsoft.EntityFrameworkCore;

namespace Models
{
    public partial class MilkTeaContext : DbContext
    {
        public MilkTeaContext()
        {
        }

        public MilkTeaContext(DbContextOptions<MilkTeaContext> options)
            : base(options)
        {
        }

        public virtual DbSet<NhanVien> NhanViens { get; set; } = null!;
        public virtual DbSet<DanhMuc> DanhMucs { get; set; } = null!;
        public virtual DbSet<SanPham> SanPhams { get; set; } = null!;
        public virtual DbSet<TuyChanSanPham> TuyChanSanPhams { get; set; } = null!;
        public virtual DbSet<Topping> Toppings { get; set; } = null!;
        public virtual DbSet<KhachHang> KhachHangs { get; set; } = null!;
        public virtual DbSet<Voucher> Vouchers { get; set; } = null!;
        public virtual DbSet<Ca> Cas { get; set; } = null!;
        public virtual DbSet<DonHang> DonHangs { get; set; } = null!;
        public virtual DbSet<ChiTietDonHang> ChiTietDonHangs { get; set; } = null!;
        public virtual DbSet<ChiTietTopping> ChiTietToppings { get; set; } = null!;
        public virtual DbSet<ThanhToan> ThanhToans { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseNpgsql("Host=localhost;Database=MilkTeaDB;Username=postgres;Password=12345");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<NhanVien>(entity =>
            {
                entity.HasKey(e => e.NhanVienId);
                entity.Property(e => e.NhanVienId).HasMaxLength(20);
                entity.Property(e => e.HoTen).HasMaxLength(100);
                entity.Property(e => e.TenDangNhap).HasMaxLength(50);
                entity.Property(e => e.MatKhauHash).HasMaxLength(255);
                entity.Property(e => e.VaiTro).HasMaxLength(20);
                entity.Property(e => e.SoDienThoai).HasMaxLength(15);
                entity.Property(e => e.Email).HasMaxLength(100);
                entity.Property(e => e.NgayTao).HasColumnType("timestamp").HasDefaultValueSql("now()");
                entity.Property(e => e.RefreshToken).HasMaxLength(500);
            });

            modelBuilder.Entity<DanhMuc>(entity =>
            {
                entity.HasKey(e => e.DanhMucId);
                entity.Property(e => e.TenDanhMuc).HasMaxLength(100);
                entity.Property(e => e.MoTa).HasMaxLength(500);
            });

            modelBuilder.Entity<SanPham>(entity =>
            {
                entity.HasKey(e => e.SanPhamId);
                entity.Property(e => e.TenSanPham).HasMaxLength(200);
                entity.Property(e => e.MoTa).HasMaxLength(1000);
                entity.Property(e => e.HinhAnh).HasMaxLength(500);

                entity.HasOne(d => d.DanhMuc)
                    .WithMany(p => p.SanPhams)
                    .HasForeignKey(d => d.DanhMucId)
                    .HasConstraintName("FK_SanPham_DanhMuc");
            });

            modelBuilder.Entity<TuyChanSanPham>(entity =>
            {
                entity.HasKey(e => e.TuyChanId);
                entity.Property(e => e.TenSize).HasMaxLength(5);
                entity.Property(e => e.Gia).HasColumnType("decimal(18,0)");

                entity.HasOne(d => d.SanPham)
                    .WithMany(p => p.TuyChanSanPhams)
                    .HasForeignKey(d => d.SanPhamId)
                    .HasConstraintName("FK_TuyChan_SanPham");
            });

            modelBuilder.Entity<Topping>(entity =>
            {
                entity.HasKey(e => e.ToppingId);
                entity.Property(e => e.TenTopping).HasMaxLength(100);
                entity.Property(e => e.GiaCongThem).HasColumnType("decimal(18,0)");
            });

            modelBuilder.Entity<KhachHang>(entity =>
            {
                entity.HasKey(e => e.KhachHangId);
                entity.Property(e => e.HoTen).HasMaxLength(100);
                entity.Property(e => e.SoDienThoai).HasMaxLength(15);
                entity.Property(e => e.Email).HasMaxLength(100);
                entity.Property(e => e.NgayTao).HasColumnType("timestamp").HasDefaultValueSql("now()");
            });

            modelBuilder.Entity<Voucher>(entity =>
            {
                entity.HasKey(e => e.VoucherId);
                entity.Property(e => e.MaVoucher).HasMaxLength(50);
                entity.Property(e => e.LoaiGiamGia).HasMaxLength(20);
                entity.Property(e => e.GiaTriGiam).HasColumnType("decimal(18,0)");
                entity.Property(e => e.GiaTriDonToiThieu).HasColumnType("decimal(18,0)");
            });

            modelBuilder.Entity<Ca>(entity =>
            {
                entity.HasKey(e => e.CaId);
                entity.Property(e => e.ThoiGianBatDau).HasColumnType("timestamp");
                entity.Property(e => e.ThoiGianKetThuc).HasColumnType("timestamp");
                entity.Property(e => e.SoTienMoCa).HasColumnType("decimal(18,0)");
                entity.Property(e => e.SoTienDongCa).HasColumnType("decimal(18,0)");
                entity.Property(e => e.TongDoanhThuCa).HasColumnType("decimal(18,0)");
                entity.Property(e => e.TrangThai).HasMaxLength(20);
                entity.Property(e => e.NhanVienId).HasMaxLength(20);

                entity.HasOne(d => d.NhanVien)
                    .WithMany(p => p.Cas)
                    .HasForeignKey(d => d.NhanVienId)
                    .HasConstraintName("FK_Ca_NhanVien");
            });

            modelBuilder.Entity<DonHang>(entity =>
            {
                entity.HasKey(e => e.DonHangId);
                entity.Property(e => e.NhanVienId).HasMaxLength(20);
                entity.Property(e => e.ThoiGianTao).HasColumnType("timestamp").HasDefaultValueSql("now()");
                entity.Property(e => e.TongTienGoc).HasColumnType("decimal(18,0)");
                entity.Property(e => e.TongTienSauGiam).HasColumnType("decimal(18,0)");
                entity.Property(e => e.TrangThai).HasMaxLength(20);
                entity.Property(e => e.GhiChu).HasMaxLength(500);
                entity.Property(e => e.LyDoHuy).HasMaxLength(500);

                entity.HasOne(d => d.NhanVien)
                    .WithMany(p => p.DonHangs)
                    .HasForeignKey(d => d.NhanVienId)
                    .HasConstraintName("FK_DonHang_NhanVien");

                entity.HasOne(d => d.KhachHang)
                    .WithMany(p => p.DonHangs)
                    .HasForeignKey(d => d.KhachHangId)
                    .HasConstraintName("FK_DonHang_KhachHang");

                entity.HasOne(d => d.Ca)
                    .WithMany(p => p.DonHangs)
                    .HasForeignKey(d => d.CaId)
                    .HasConstraintName("FK_DonHang_Ca");

                entity.HasOne(d => d.Voucher)
                    .WithMany()
                    .HasForeignKey(d => d.VoucherId)
                    .HasConstraintName("FK_DonHang_Voucher");
            });

            modelBuilder.Entity<ChiTietDonHang>(entity =>
            {
                entity.HasKey(e => e.ChiTietId);
                entity.Property(e => e.GiaLucMua).HasColumnType("decimal(18,0)");
                entity.Property(e => e.GhiChu).HasMaxLength(500);

                entity.HasOne(d => d.DonHang)
                    .WithMany(p => p.ChiTietDonHangs)
                    .HasForeignKey(d => d.DonHangId)
                    .HasConstraintName("FK_ChiTiet_DonHang");

                entity.HasOne(d => d.SanPham)
                    .WithMany(p => p.ChiTietDonHangs)
                    .HasForeignKey(d => d.SanPhamId)
                    .HasConstraintName("FK_ChiTiet_SanPham");

                entity.HasOne(d => d.TuyChan)
                    .WithMany(p => p.ChiTietDonHangs)
                    .HasForeignKey(d => d.TuyChanId)
                    .HasConstraintName("FK_ChiTiet_TuyChan");
            });

            modelBuilder.Entity<ChiTietTopping>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.GiaLucMua).HasColumnType("decimal(18,0)");

                entity.HasOne(d => d.ChiTiet)
                    .WithMany(p => p.ChiTietToppings)
                    .HasForeignKey(d => d.ChiTietId)
                    .HasConstraintName("FK_ChiTietTopping_ChiTiet");

                entity.HasOne(d => d.Topping)
                    .WithMany(p => p.ChiTietToppings)
                    .HasForeignKey(d => d.ToppingId)
                    .HasConstraintName("FK_ChiTietTopping_Topping");
            });

            modelBuilder.Entity<ThanhToan>(entity =>
            {
                entity.HasKey(e => e.ThanhToanId);
                entity.Property(e => e.PhuongThuc).HasMaxLength(30);
                entity.Property(e => e.SoTien).HasColumnType("decimal(18,0)");
                entity.Property(e => e.ThoiGianThanhToan).HasColumnType("timestamp").HasDefaultValueSql("now()");
                entity.Property(e => e.TrangThai).HasMaxLength(20);
                entity.Property(e => e.TransactionRef).HasMaxLength(100);

                entity.HasOne(d => d.DonHang)
                    .WithOne(p => p.ThanhToan)
                    .HasForeignKey<ThanhToan>(d => d.DonHangId)
                    .HasConstraintName("FK_ThanhToan_DonHang");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
