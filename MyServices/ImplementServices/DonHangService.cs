using DTOs;
using Microsoft.EntityFrameworkCore;
using Models;
using Models.UnitOfWork;
using MyServices.Exceptions;
using MyServices.InterfaceServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace MyServices.ImplementServices
{
    public class DonHangService : IDonHangService
    {
        private readonly IUnitOfWork _unitOfWork;

        public DonHangService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<CalculateResultDTO> Calculate(CalculateOrderDTO request)
        {
            try
            {
                var result = new CalculateResultDTO();
                decimal tongGoc = 0;

                foreach (var item in request.ChiTiets)
                {
                    var sp = await _unitOfWork.Repository<SanPham>().GetById(item.SanPhamId);
                    if (sp == null)
                        throw new CrudException(HttpStatusCode.BadRequest, $"Sản phẩm {item.SanPhamId} không tồn tại", "");

                    decimal giaSanPham = 0;
                    string? tenSize = null;

                    if (item.TuyChanId.HasValue)
                    {
                        var tuyChan = await _unitOfWork.Repository<TuyChanSanPham>().GetById(item.TuyChanId.Value);
                        if (tuyChan != null)
                        {
                            giaSanPham = tuyChan.Gia;
                            tenSize = tuyChan.TenSize;
                        }
                    }

                    decimal giaTopping = 0;
                    var tenToppings = new List<string>();

                    foreach (var toppingId in item.ToppingIds)
                    {
                        var tp = await _unitOfWork.Repository<Topping>().GetById(toppingId);
                        if (tp != null)
                        {
                            giaTopping += tp.GiaCongThem;
                            tenToppings.Add(tp.TenTopping);
                        }
                    }

                    decimal thanhTien = (giaSanPham + giaTopping) * item.SoLuong;
                    tongGoc += thanhTien;

                    result.ChiTiets.Add(new ChiTietResultDTO
                    {
                        SanPhamId = item.SanPhamId,
                        TenSanPham = sp.TenSanPham,
                        TenSize = tenSize,
                        SoLuong = item.SoLuong,
                        GiaSanPham = giaSanPham,
                        GiaTopping = giaTopping * item.SoLuong,
                        ThanhTien = thanhTien,
                        Toppings = tenToppings
                    });
                }

                decimal giamGia = 0;
                if (!string.IsNullOrWhiteSpace(request.MaVoucher))
                {
                    var voucher = await _unitOfWork.Repository<Voucher>()
                        .FindAsync(v => v.MaVoucher == request.MaVoucher && v.IsActive);

                    if (voucher != null && (voucher.NgayHetHan == null || voucher.NgayHetHan >= DateTime.Now))
                    {
                        if (!voucher.GiaTriDonToiThieu.HasValue || tongGoc >= voucher.GiaTriDonToiThieu.Value)
                        {
                            giamGia = voucher.LoaiGiamGia == "PhanTram"
                                ? tongGoc * (voucher.GiaTriGiam / 100)
                                : voucher.GiaTriGiam;
                        }
                    }
                }

                result.TongTienGoc = tongGoc;
                result.GiamGia = giamGia;
                result.TongTienSauGiam = tongGoc - giamGia;
                return result;
            }
            catch (CrudException) { throw; }
            catch (Exception ex)
            {
                throw new CrudException(HttpStatusCode.InternalServerError, "Tính tiền thất bại", ex.Message);
            }
        }

        public async Task<ReadDonHangDTO> Create(string nhanVienId, CreateDonHangDTO request)
        {
            try
            {
                var calcRequest = new CalculateOrderDTO
                {
                    MaVoucher = request.MaVoucher,
                    ChiTiets = request.ChiTiets
                };
                var calc = await Calculate(calcRequest);

                int? voucherId = null;
                if (!string.IsNullOrWhiteSpace(request.MaVoucher))
                {
                    var voucher = await _unitOfWork.Repository<Voucher>()
                        .FindAsync(v => v.MaVoucher == request.MaVoucher && v.IsActive);
                    voucherId = voucher?.VoucherId;
                }

                var donHang = new DonHang
                {
                    NhanVienId = nhanVienId,
                    KhachHangId = request.KhachHangId,
                    CaId = request.CaId,
                    VoucherId = voucherId,
                    ThoiGianTao = DateTime.Now,
                    TongTienGoc = calc.TongTienGoc,
                    TongTienSauGiam = calc.TongTienSauGiam,
                    TrangThai = "ChoPhaChe",
                    GhiChu = request.GhiChu
                };

                await _unitOfWork.Repository<DonHang>().CreateAsync(donHang);
                await _unitOfWork.CommitAsync();

                foreach (var item in request.ChiTiets)
                {
                    var sp = await _unitOfWork.Repository<SanPham>().GetById(item.SanPhamId);
                    decimal gia = 0;
                    if (item.TuyChanId.HasValue)
                    {
                        var tc = await _unitOfWork.Repository<TuyChanSanPham>().GetById(item.TuyChanId.Value);
                        gia = tc?.Gia ?? 0;
                    }

                    var chiTiet = new ChiTietDonHang
                    {
                        DonHangId = donHang.DonHangId,
                        SanPhamId = item.SanPhamId,
                        TuyChanId = item.TuyChanId,
                        SoLuong = item.SoLuong,
                        GiaLucMua = gia,
                        GhiChu = item.GhiChu
                    };

                    await _unitOfWork.Repository<ChiTietDonHang>().CreateAsync(chiTiet);
                    await _unitOfWork.CommitAsync();

                    foreach (var toppingId in item.ToppingIds)
                    {
                        var tp = await _unitOfWork.Repository<Topping>().GetById(toppingId);
                        if (tp != null)
                        {
                            var chiTietTopping = new ChiTietTopping
                            {
                                ChiTietId = chiTiet.ChiTietId,
                                ToppingId = toppingId,
                                GiaLucMua = tp.GiaCongThem
                            };
                            await _unitOfWork.Repository<ChiTietTopping>().CreateAsync(chiTietTopping);
                        }
                    }
                }

                await _unitOfWork.CommitAsync();
                return await GetById(donHang.DonHangId);
            }
            catch (CrudException) { throw; }
            catch (Exception ex)
            {
                throw new CrudException(HttpStatusCode.InternalServerError, "Tạo đơn hàng thất bại", ex.Message);
            }
        }

        public async Task<List<ReadDonHangDTO>> GetAll(DateTime? tuNgay, DateTime? denNgay, int? caId, string? trangThai)
        {
            try
            {
                IQueryable<DonHang> query = _unitOfWork.Repository<DonHang>().GetQueryable()
                    .Include(d => d.NhanVien)
                    .Include(d => d.KhachHang)
                    .Include(d => d.ChiTietDonHangs).ThenInclude(ct => ct.SanPham)
                    .Include(d => d.ChiTietDonHangs).ThenInclude(ct => ct.TuyChan)
                    .Include(d => d.ChiTietDonHangs).ThenInclude(ct => ct.ChiTietToppings).ThenInclude(ctt => ctt.Topping);

                if (tuNgay.HasValue) query = query.Where(d => d.ThoiGianTao >= tuNgay.Value);
                if (denNgay.HasValue) query = query.Where(d => d.ThoiGianTao <= denNgay.Value.AddDays(1));
                if (caId.HasValue) query = query.Where(d => d.CaId == caId.Value);
                if (!string.IsNullOrWhiteSpace(trangThai)) query = query.Where(d => d.TrangThai == trangThai);

                var list = await query.ToListAsync();
                return list.Select(MapToDTO).ToList();
            }
            catch (Exception ex)
            {
                throw new CrudException(HttpStatusCode.InternalServerError, "Lấy danh sách đơn hàng thất bại", ex.Message);
            }
        }

        public async Task<ReadDonHangDTO> GetById(int id)
        {
            try
            {
                var donHang = await _unitOfWork.Repository<DonHang>().GetQueryable()
                    .Include(d => d.NhanVien)
                    .Include(d => d.KhachHang)
                    .Include(d => d.ChiTietDonHangs).ThenInclude(ct => ct.SanPham)
                    .Include(d => d.ChiTietDonHangs).ThenInclude(ct => ct.TuyChan)
                    .Include(d => d.ChiTietDonHangs).ThenInclude(ct => ct.ChiTietToppings).ThenInclude(ctt => ctt.Topping)
                    .FirstOrDefaultAsync(d => d.DonHangId == id);

                if (donHang == null)
                    throw new CrudException(HttpStatusCode.NotFound, "Đơn hàng không tồn tại", "");

                return MapToDTO(donHang);
            }
            catch (CrudException) { throw; }
            catch (Exception ex)
            {
                throw new CrudException(HttpStatusCode.InternalServerError, "Lấy đơn hàng thất bại", ex.Message);
            }
        }

        public async Task<ReadDonHangDTO> UpdateTrangThai(int id, UpdateTrangThaiDonHangDTO request)
        {
            try
            {
                var donHang = await _unitOfWork.Repository<DonHang>().GetById(id);
                if (donHang == null)
                    throw new CrudException(HttpStatusCode.NotFound, "Đơn hàng không tồn tại", "");

                donHang.TrangThai = request.TrangThai;
                if (request.TrangThai == "Huy" && !string.IsNullOrWhiteSpace(request.LyDoHuy))
                    donHang.LyDoHuy = request.LyDoHuy;

                await _unitOfWork.Repository<DonHang>().Update(donHang, id);
                await _unitOfWork.CommitAsync();
                return await GetById(id);
            }
            catch (CrudException) { throw; }
            catch (Exception ex)
            {
                throw new CrudException(HttpStatusCode.InternalServerError, "Cập nhật trạng thái đơn hàng thất bại", ex.Message);
            }
        }

        public async Task<bool> Delete(int id, string? lyDoHuy)
        {
            try
            {
                var donHang = await _unitOfWork.Repository<DonHang>().GetById(id);
                if (donHang == null)
                    throw new CrudException(HttpStatusCode.NotFound, "Đơn hàng không tồn tại", "");

                if (donHang.TrangThai == "DaThanhToan")
                    throw new CrudException(HttpStatusCode.BadRequest, "Không thể hủy đơn hàng đã thanh toán", "");

                donHang.TrangThai = "Huy";
                donHang.LyDoHuy = lyDoHuy;

                await _unitOfWork.Repository<DonHang>().Update(donHang, id);
                await _unitOfWork.CommitAsync();
                return true;
            }
            catch (CrudException) { throw; }
            catch (Exception ex)
            {
                throw new CrudException(HttpStatusCode.InternalServerError, "Hủy đơn hàng thất bại", ex.Message);
            }
        }

        private ReadDonHangDTO MapToDTO(DonHang d) => new ReadDonHangDTO
        {
            DonHangId = d.DonHangId,
            NhanVienId = d.NhanVienId,
            TenNhanVien = d.NhanVien?.HoTen,
            KhachHangId = d.KhachHangId,
            TenKhachHang = d.KhachHang?.HoTen,
            CaId = d.CaId,
            ThoiGianTao = d.ThoiGianTao,
            TongTienGoc = d.TongTienGoc,
            TongTienSauGiam = d.TongTienSauGiam,
            TrangThai = d.TrangThai,
            GhiChu = d.GhiChu,
            ChiTiets = d.ChiTietDonHangs?.Select(ct => new ReadChiTietDonHangDTO
            {
                ChiTietId = ct.ChiTietId,
                SanPhamId = ct.SanPhamId,
                TenSanPham = ct.SanPham?.TenSanPham ?? "",
                TenSize = ct.TuyChan?.TenSize,
                SoLuong = ct.SoLuong,
                GiaLucMua = ct.GiaLucMua,
                GhiChu = ct.GhiChu,
                Toppings = ct.ChiTietToppings?.Select(ctt => ctt.Topping?.TenTopping ?? "").ToList() ?? new List<string>()
            }).ToList() ?? new List<ReadChiTietDonHangDTO>()
        };
    }
}
