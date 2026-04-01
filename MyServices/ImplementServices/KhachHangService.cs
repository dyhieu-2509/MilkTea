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
    public class KhachHangService : IKhachHangService
    {
        private readonly IUnitOfWork _unitOfWork;

        public KhachHangService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<ReadKhachHangDTO>> GetAll()
        {
            try
            {
                var list = _unitOfWork.Repository<KhachHang>().GetQueryable().ToList();
                return list.Select(MapToDTO).ToList();
            }
            catch (Exception ex)
            {
                throw new CrudException(HttpStatusCode.InternalServerError, "Lấy danh sách khách hàng thất bại", ex.Message);
            }
        }

        public async Task<ReadKhachHangDTO> Search(string soDienThoai)
        {
            try
            {
                var kh = await _unitOfWork.Repository<KhachHang>()
                    .FindAsync(k => k.SoDienThoai == soDienThoai);

                if (kh == null)
                    throw new CrudException(HttpStatusCode.NotFound, "Khách hàng không tồn tại", "");

                return MapToDTO(kh);
            }
            catch (CrudException) { throw; }
            catch (Exception ex)
            {
                throw new CrudException(HttpStatusCode.InternalServerError, "Tìm khách hàng thất bại", ex.Message);
            }
        }

        public async Task<ReadKhachHangDTO> GetById(int id)
        {
            try
            {
                var kh = await _unitOfWork.Repository<KhachHang>().GetById(id);
                if (kh == null)
                    throw new CrudException(HttpStatusCode.NotFound, "Khách hàng không tồn tại", "");
                return MapToDTO(kh);
            }
            catch (CrudException) { throw; }
            catch (Exception ex)
            {
                throw new CrudException(HttpStatusCode.InternalServerError, "Lấy khách hàng thất bại", ex.Message);
            }
        }

        public async Task<ReadKhachHangDTO> Create(CreateKhachHangDTO request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.SoDienThoai))
                    throw new CrudException(HttpStatusCode.BadRequest, "Số điện thoại không được để trống", "");

                var exist = _unitOfWork.Repository<KhachHang>().Find(k => k.SoDienThoai == request.SoDienThoai);
                if (exist != null)
                    throw new CrudException(HttpStatusCode.BadRequest, "Số điện thoại đã được đăng ký", "");

                var kh = new KhachHang
                {
                    HoTen = request.HoTen,
                    SoDienThoai = request.SoDienThoai,
                    Email = request.Email,
                    DiemTichLuy = 0,
                    NgayTao = DateTime.Now
                };

                await _unitOfWork.Repository<KhachHang>().CreateAsync(kh);
                await _unitOfWork.CommitAsync();
                return MapToDTO(kh);
            }
            catch (CrudException) { throw; }
            catch (Exception ex)
            {
                throw new CrudException(HttpStatusCode.InternalServerError, "Tạo khách hàng thất bại", ex.Message);
            }
        }

        public async Task<ReadKhachHangDTO> Update(int id, UpdateKhachHangDTO request)
        {
            try
            {
                var kh = await _unitOfWork.Repository<KhachHang>().GetById(id);
                if (kh == null)
                    throw new CrudException(HttpStatusCode.NotFound, "Khách hàng không tồn tại", "");

                if (request.HoTen != null) kh.HoTen = request.HoTen;
                if (request.SoDienThoai != null) kh.SoDienThoai = request.SoDienThoai;
                if (request.Email != null) kh.Email = request.Email;

                await _unitOfWork.Repository<KhachHang>().Update(kh, id);
                await _unitOfWork.CommitAsync();
                return MapToDTO(kh);
            }
            catch (CrudException) { throw; }
            catch (Exception ex)
            {
                throw new CrudException(HttpStatusCode.InternalServerError, "Cập nhật khách hàng thất bại", ex.Message);
            }
        }

        public async Task<List<ReadDonHangDTO>> GetLichSu(int id)
        {
            try
            {
                var kh = await _unitOfWork.Repository<KhachHang>().GetById(id);
                if (kh == null)
                    throw new CrudException(HttpStatusCode.NotFound, "Khách hàng không tồn tại", "");

                var donHangs = await _unitOfWork.Repository<DonHang>().GetQueryable()
                    .Include(d => d.NhanVien)
                    .Include(d => d.ChiTietDonHangs).ThenInclude(ct => ct.SanPham)
                    .Include(d => d.ChiTietDonHangs).ThenInclude(ct => ct.TuyChan)
                    .Include(d => d.ChiTietDonHangs).ThenInclude(ct => ct.ChiTietToppings).ThenInclude(ctt => ctt.Topping)
                    .Where(d => d.KhachHangId == id)
                    .ToListAsync();

                return donHangs.Select(d => new ReadDonHangDTO
                {
                    DonHangId = d.DonHangId,
                    NhanVienId = d.NhanVienId,
                    TenNhanVien = d.NhanVien?.HoTen,
                    KhachHangId = d.KhachHangId,
                    TenKhachHang = kh.HoTen,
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
                }).ToList();
            }
            catch (CrudException) { throw; }
            catch (Exception ex)
            {
                throw new CrudException(HttpStatusCode.InternalServerError, "Lấy lịch sử mua hàng thất bại", ex.Message);
            }
        }

        private ReadKhachHangDTO MapToDTO(KhachHang kh) => new ReadKhachHangDTO
        {
            KhachHangId = kh.KhachHangId,
            HoTen = kh.HoTen,
            SoDienThoai = kh.SoDienThoai,
            Email = kh.Email,
            DiemTichLuy = kh.DiemTichLuy,
            NgayTao = kh.NgayTao
        };
    }
}
