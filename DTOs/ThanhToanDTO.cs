using System;

namespace DTOs
{
    public class CheckoutDTO
    {
        public int DonHangId { get; set; }
        public string PhuongThuc { get; set; } = null!; // TienMat, ChuyenKhoan, QRCode
        public decimal SoTienKhachDua { get; set; }
    }

    public class CheckoutResultDTO
    {
        public int ThanhToanId { get; set; }
        public int DonHangId { get; set; }
        public string PhuongThuc { get; set; } = null!;
        public decimal SoTien { get; set; }
        public decimal TienThua { get; set; }
        public DateTime ThoiGianThanhToan { get; set; }
        public string TrangThai { get; set; } = null!;
    }

    public class GenerateQrDTO
    {
        public int DonHangId { get; set; }
        public string NhaCungCap { get; set; } = "VietQR"; // VietQR, VNPay, Momo
    }

    public class GenerateQrResultDTO
    {
        public string QrImageUrl { get; set; } = null!;
        public string PaymentUrl { get; set; } = null!;
        public decimal SoTien { get; set; }
        public string TransactionRef { get; set; } = null!;
    }

    public class WebhookDTO
    {
        public string TransactionRef { get; set; } = null!;
        public string TrangThai { get; set; } = null!;
        public decimal SoTien { get; set; }
    }
}
