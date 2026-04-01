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
    public class CaService : ICaService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CaService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ReadCaDTO> MoCa(string nhanVienId, MoCaDTO request)
        {
            try
            {
                var caHienTai = _unitOfWork.Repository<Ca>()
                    .Find(c => c.NhanVienId == nhanVienId && c.TrangThai == "DangMo");
                if (caHienTai != null)
                    throw new CrudException(HttpStatusCode.BadRequest, "Nhân viên đang có ca làm việc chưa đóng", "");

                var ca = new Ca
                {
                    NhanVienId = nhanVienId,
                    ThoiGianBatDau = DateTime.Now,
                    SoTienMoCa = request.SoTienMoCa,
                    TrangThai = "DangMo"
                };

                await _unitOfWork.Repository<Ca>().CreateAsync(ca);
                await _unitOfWork.CommitAsync();

                var nv = await _unitOfWork.Repository<NhanVien>().GetByStringId(nhanVienId);
                return MapToDTO(ca, nv?.HoTen);
            }
            catch (CrudException) { throw; }
            catch (Exception ex)
            {
                throw new CrudException(HttpStatusCode.InternalServerError, "Mở ca thất bại", ex.Message);
            }
        }

        public async Task<ReadCaDTO> DongCa(int caId, DongCaDTO request)
        {
            try
            {
                var ca = await _unitOfWork.Repository<Ca>().GetById(caId);
                if (ca == null)
                    throw new CrudException(HttpStatusCode.NotFound, "Ca làm việc không tồn tại", "");

                if (ca.TrangThai == "DaDong")
                    throw new CrudException(HttpStatusCode.BadRequest, "Ca làm việc đã được đóng", "");

                var tongDoanhThu = _unitOfWork.Repository<DonHang>()
                    .FindAll(d => d.CaId == caId && d.TrangThai == "DaThanhToan")
                    .Sum(d => d.TongTienSauGiam);

                ca.ThoiGianKetThuc = DateTime.Now;
                ca.SoTienDongCa = request.SoTienDongCa;
                ca.TongDoanhThuCa = tongDoanhThu;
                ca.TrangThai = "DaDong";

                await _unitOfWork.Repository<Ca>().Update(ca, caId);
                await _unitOfWork.CommitAsync();

                var nv = await _unitOfWork.Repository<NhanVien>().GetByStringId(ca.NhanVienId);
                return MapToDTO(ca, nv?.HoTen);
            }
            catch (CrudException) { throw; }
            catch (Exception ex)
            {
                throw new CrudException(HttpStatusCode.InternalServerError, "Đóng ca thất bại", ex.Message);
            }
        }

        public async Task<List<ReadCaDTO>> GetAll()
        {
            try
            {
                var list = await _unitOfWork.Repository<Ca>().GetQueryable()
                    .Include(c => c.NhanVien)
                    .ToListAsync();
                return list.Select(c => MapToDTO(c, c.NhanVien?.HoTen)).ToList();
            }
            catch (Exception ex)
            {
                throw new CrudException(HttpStatusCode.InternalServerError, "Lấy danh sách ca thất bại", ex.Message);
            }
        }

        public async Task<ReadCaDTO> GetById(int id)
        {
            try
            {
                var ca = await _unitOfWork.Repository<Ca>().GetQueryable()
                    .Include(c => c.NhanVien)
                    .FirstOrDefaultAsync(c => c.CaId == id);

                if (ca == null)
                    throw new CrudException(HttpStatusCode.NotFound, "Ca làm việc không tồn tại", "");

                return MapToDTO(ca, ca.NhanVien?.HoTen);
            }
            catch (CrudException) { throw; }
            catch (Exception ex)
            {
                throw new CrudException(HttpStatusCode.InternalServerError, "Lấy ca làm việc thất bại", ex.Message);
            }
        }

        private ReadCaDTO MapToDTO(Ca ca, string? tenNhanVien) => new ReadCaDTO
        {
            CaId = ca.CaId,
            NhanVienId = ca.NhanVienId,
            TenNhanVien = tenNhanVien,
            ThoiGianBatDau = ca.ThoiGianBatDau,
            ThoiGianKetThuc = ca.ThoiGianKetThuc,
            SoTienMoCa = ca.SoTienMoCa,
            SoTienDongCa = ca.SoTienDongCa,
            TongDoanhThuCa = ca.TongDoanhThuCa,
            TrangThai = ca.TrangThai
        };
    }
}
