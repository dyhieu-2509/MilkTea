using DTOs;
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
    public class NhanVienService : INhanVienService
    {
        private readonly IUnitOfWork _unitOfWork;

        public NhanVienService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<ReadNhanVienDTO>> GetAll()
        {
            try
            {
                var list = _unitOfWork.Repository<NhanVien>().GetQueryable().ToList();
                return list.Select(MapToDTO).ToList();
            }
            catch (Exception ex)
            {
                throw new CrudException(HttpStatusCode.InternalServerError, "Lấy danh sách nhân viên thất bại", ex.Message);
            }
        }

        public async Task<ReadNhanVienDTO> GetById(string id)
        {
            try
            {
                var nv = await _unitOfWork.Repository<NhanVien>().GetByStringId(id);
                if (nv == null)
                    throw new CrudException(HttpStatusCode.NotFound, "Nhân viên không tồn tại", "");
                return MapToDTO(nv);
            }
            catch (CrudException) { throw; }
            catch (Exception ex)
            {
                throw new CrudException(HttpStatusCode.InternalServerError, "Lấy nhân viên thất bại", ex.Message);
            }
        }

        public async Task<ReadNhanVienDTO> Create(CreateNhanVienDTO request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.TenDangNhap) || string.IsNullOrWhiteSpace(request.MatKhau))
                    throw new CrudException(HttpStatusCode.BadRequest, "Thông tin bắt buộc không được để trống", "");

                var exist = _unitOfWork.Repository<NhanVien>().Find(nv => nv.TenDangNhap == request.TenDangNhap);
                if (exist != null)
                    throw new CrudException(HttpStatusCode.BadRequest, "Tên đăng nhập đã tồn tại", "");

                if (request.MatKhau.Length < 8)
                    throw new CrudException(HttpStatusCode.BadRequest, "Mật khẩu phải có ít nhất 8 ký tự", "");

                var nv = new NhanVien
                {
                    NhanVienId = "NV" + DateTime.Now.ToString("yyyyMMddHHmmssfff"),
                    HoTen = request.HoTen,
                    TenDangNhap = request.TenDangNhap,
                    MatKhauHash = BCrypt.Net.BCrypt.HashPassword(request.MatKhau),
                    VaiTro = request.VaiTro,
                    SoDienThoai = request.SoDienThoai,
                    Email = request.Email,
                    IsActive = true,
                    NgayTao = DateTime.Now
                };

                await _unitOfWork.Repository<NhanVien>().CreateAsync(nv);
                await _unitOfWork.CommitAsync();
                return MapToDTO(nv);
            }
            catch (CrudException) { throw; }
            catch (Exception ex)
            {
                throw new CrudException(HttpStatusCode.InternalServerError, "Tạo nhân viên thất bại", ex.Message);
            }
        }

        public async Task<ReadNhanVienDTO> Update(string id, UpdateNhanVienDTO request)
        {
            try
            {
                var nv = await _unitOfWork.Repository<NhanVien>().GetByStringId(id);
                if (nv == null)
                    throw new CrudException(HttpStatusCode.NotFound, "Nhân viên không tồn tại", "");

                if (request.HoTen != null) nv.HoTen = request.HoTen;
                if (request.VaiTro != null) nv.VaiTro = request.VaiTro;
                if (request.SoDienThoai != null) nv.SoDienThoai = request.SoDienThoai;
                if (request.Email != null) nv.Email = request.Email;
                if (request.IsActive.HasValue) nv.IsActive = request.IsActive.Value;

                await _unitOfWork.Repository<NhanVien>().UpdateString(nv, id);
                await _unitOfWork.CommitAsync();
                return MapToDTO(nv);
            }
            catch (CrudException) { throw; }
            catch (Exception ex)
            {
                throw new CrudException(HttpStatusCode.InternalServerError, "Cập nhật nhân viên thất bại", ex.Message);
            }
        }

        public async Task<bool> Delete(string id)
        {
            try
            {
                var nv = await _unitOfWork.Repository<NhanVien>().GetByStringId(id);
                if (nv == null)
                    throw new CrudException(HttpStatusCode.NotFound, "Nhân viên không tồn tại", "");

                nv.IsActive = false;
                await _unitOfWork.Repository<NhanVien>().UpdateString(nv, id);
                await _unitOfWork.CommitAsync();
                return true;
            }
            catch (CrudException) { throw; }
            catch (Exception ex)
            {
                throw new CrudException(HttpStatusCode.InternalServerError, "Xóa nhân viên thất bại", ex.Message);
            }
        }

        private ReadNhanVienDTO MapToDTO(NhanVien nv) => new ReadNhanVienDTO
        {
            NhanVienId = nv.NhanVienId,
            HoTen = nv.HoTen,
            TenDangNhap = nv.TenDangNhap,
            VaiTro = nv.VaiTro,
            SoDienThoai = nv.SoDienThoai,
            Email = nv.Email,
            IsActive = nv.IsActive,
            NgayTao = nv.NgayTao
        };
    }
}
