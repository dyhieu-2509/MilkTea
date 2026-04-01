using DTOs;
using Models;
using Models.UnitOfWork;
using MyServices.Exceptions;
using MyServices.InterfaceServices;
using System;
using System.Net;
using System.Threading.Tasks;

namespace MyServices.ImplementServices
{
    public class ThanhToanService : IThanhToanService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ThanhToanService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<CheckoutResultDTO> Checkout(CheckoutDTO request)
        {
            try
            {
                var donHang = await _unitOfWork.Repository<DonHang>().GetById(request.DonHangId);
                if (donHang == null)
                    throw new CrudException(HttpStatusCode.NotFound, "Đơn hàng không tồn tại", "");

                if (donHang.TrangThai == "DaThanhToan")
                    throw new CrudException(HttpStatusCode.BadRequest, "Đơn hàng đã được thanh toán", "");

                if (donHang.TrangThai == "Huy")
                    throw new CrudException(HttpStatusCode.BadRequest, "Không thể thanh toán đơn hàng đã hủy", "");

                var thanhToan = new ThanhToan
                {
                    DonHangId = request.DonHangId,
                    PhuongThuc = request.PhuongThuc,
                    SoTien = donHang.TongTienSauGiam,
                    ThoiGianThanhToan = DateTime.Now,
                    TrangThai = "DaThanhToan"
                };

                await _unitOfWork.Repository<ThanhToan>().CreateAsync(thanhToan);
                donHang.TrangThai = "DaThanhToan";
                await _unitOfWork.Repository<DonHang>().Update(donHang, request.DonHangId);
                await _unitOfWork.CommitAsync();

                return new CheckoutResultDTO
                {
                    ThanhToanId = thanhToan.ThanhToanId,
                    DonHangId = request.DonHangId,
                    PhuongThuc = request.PhuongThuc,
                    SoTien = donHang.TongTienSauGiam,
                    TienThua = request.SoTienKhachDua - donHang.TongTienSauGiam,
                    ThoiGianThanhToan = thanhToan.ThoiGianThanhToan,
                    TrangThai = "DaThanhToan"
                };
            }
            catch (CrudException) { throw; }
            catch (Exception ex)
            {
                throw new CrudException(HttpStatusCode.InternalServerError, "Thanh toán thất bại", ex.Message);
            }
        }

        public async Task<GenerateQrResultDTO> GenerateQr(GenerateQrDTO request)
        {
            try
            {
                var donHang = await _unitOfWork.Repository<DonHang>().GetById(request.DonHangId);
                if (donHang == null)
                    throw new CrudException(HttpStatusCode.NotFound, "Đơn hàng không tồn tại", "");

                var transRef = $"MILKTEA{request.DonHangId}{DateTime.Now:yyyyMMddHHmmss}";
                var qrUrl = $"https://img.vietqr.io/image/970422-1234567890-compact2.jpg?amount={donHang.TongTienSauGiam}&addInfo={transRef}&accountName=MILK+TEA+SHOP";

                var thanhToan = new ThanhToan
                {
                    DonHangId = request.DonHangId,
                    PhuongThuc = "QRCode",
                    SoTien = donHang.TongTienSauGiam,
                    ThoiGianThanhToan = DateTime.Now,
                    TrangThai = "ChoXacNhan",
                    TransactionRef = transRef
                };

                await _unitOfWork.Repository<ThanhToan>().CreateAsync(thanhToan);
                await _unitOfWork.CommitAsync();

                return new GenerateQrResultDTO
                {
                    QrImageUrl = qrUrl,
                    PaymentUrl = qrUrl,
                    SoTien = donHang.TongTienSauGiam,
                    TransactionRef = transRef
                };
            }
            catch (CrudException) { throw; }
            catch (Exception ex)
            {
                throw new CrudException(HttpStatusCode.InternalServerError, "Tạo QR thất bại", ex.Message);
            }
        }

        public async Task<bool> ProcessWebhook(WebhookDTO request)
        {
            try
            {
                var thanhToan = await _unitOfWork.Repository<ThanhToan>()
                    .FindAsync(tt => tt.TransactionRef == request.TransactionRef);

                if (thanhToan == null) return false;

                thanhToan.TrangThai = request.TrangThai == "success" ? "DaThanhToan" : "Huy";
                await _unitOfWork.Repository<ThanhToan>().Update(thanhToan, thanhToan.ThanhToanId);

                if (thanhToan.TrangThai == "DaThanhToan")
                {
                    var donHang = await _unitOfWork.Repository<DonHang>().GetById(thanhToan.DonHangId);
                    if (donHang != null)
                    {
                        donHang.TrangThai = "DaThanhToan";
                        await _unitOfWork.Repository<DonHang>().Update(donHang, donHang.DonHangId);
                    }
                }

                await _unitOfWork.CommitAsync();
                return true;
            }
            catch (Exception ex)
            {
                throw new CrudException(HttpStatusCode.InternalServerError, "Xử lý webhook thất bại", ex.Message);
            }
        }
    }
}
