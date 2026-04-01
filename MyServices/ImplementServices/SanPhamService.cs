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
    public class SanPhamService : ISanPhamService
    {
        private readonly IUnitOfWork _unitOfWork;

        public SanPhamService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<ReadSanPhamDTO>> GetAll(int? danhMucId = null, string? tenTimKiem = null, int page = 1, int pageSize = 10)
        {
            try
            {
                IQueryable<SanPham> query = _unitOfWork.Repository<SanPham>().GetQueryable()
                    .Include(sp => sp.DanhMuc);

                if (danhMucId.HasValue)
                    query = query.Where(sp => sp.DanhMucId == danhMucId.Value);

                if (!string.IsNullOrWhiteSpace(tenTimKiem))
                    query = query.Where(sp => sp.TenSanPham.Contains(tenTimKiem));

                var list = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
                return list.Select(MapToDTO).ToList();
            }
            catch (Exception ex)
            {
                throw new CrudException(HttpStatusCode.InternalServerError, "Lấy danh sách sản phẩm thất bại", ex.Message);
            }
        }

        public async Task<ReadSanPhamDTO> GetById(int id)
        {
            try
            {
                var sp = await _unitOfWork.Repository<SanPham>().GetQueryable()
                    .Include(s => s.DanhMuc)
                    .FirstOrDefaultAsync(s => s.SanPhamId == id);

                if (sp == null)
                    throw new CrudException(HttpStatusCode.NotFound, "Sản phẩm không tồn tại", "");

                return MapToDTO(sp);
            }
            catch (CrudException) { throw; }
            catch (Exception ex)
            {
                throw new CrudException(HttpStatusCode.InternalServerError, "Lấy sản phẩm thất bại", ex.Message);
            }
        }

        public async Task<ReadSanPhamDTO> Create(CreateSanPhamDTO request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.TenSanPham))
                    throw new CrudException(HttpStatusCode.BadRequest, "Tên sản phẩm không được để trống", "");

                var dm = await _unitOfWork.Repository<DanhMuc>().GetById(request.DanhMucId);
                if (dm == null)
                    throw new CrudException(HttpStatusCode.BadRequest, "Danh mục không tồn tại", "");

                var sp = new SanPham
                {
                    TenSanPham = request.TenSanPham,
                    MoTa = request.MoTa,
                    HinhAnh = request.HinhAnh,
                    DanhMucId = request.DanhMucId,
                    IsActive = true
                };

                await _unitOfWork.Repository<SanPham>().CreateAsync(sp);
                await _unitOfWork.CommitAsync();

                sp.DanhMuc = dm;
                return MapToDTO(sp);
            }
            catch (CrudException) { throw; }
            catch (Exception ex)
            {
                throw new CrudException(HttpStatusCode.InternalServerError, "Tạo sản phẩm thất bại", ex.Message);
            }
        }

        public async Task<ReadSanPhamDTO> Update(int id, UpdateSanPhamDTO request)
        {
            try
            {
                var sp = await _unitOfWork.Repository<SanPham>().GetQueryable()
                    .Include(s => s.DanhMuc)
                    .FirstOrDefaultAsync(s => s.SanPhamId == id);

                if (sp == null)
                    throw new CrudException(HttpStatusCode.NotFound, "Sản phẩm không tồn tại", "");

                if (request.TenSanPham != null) sp.TenSanPham = request.TenSanPham;
                if (request.MoTa != null) sp.MoTa = request.MoTa;
                if (request.HinhAnh != null) sp.HinhAnh = request.HinhAnh;
                if (request.IsActive.HasValue) sp.IsActive = request.IsActive.Value;
                if (request.DanhMucId.HasValue)
                {
                    var dm = await _unitOfWork.Repository<DanhMuc>().GetById(request.DanhMucId.Value);
                    if (dm == null)
                        throw new CrudException(HttpStatusCode.BadRequest, "Danh mục không tồn tại", "");
                    sp.DanhMucId = request.DanhMucId.Value;
                    sp.DanhMuc = dm;
                }

                await _unitOfWork.Repository<SanPham>().Update(sp, id);
                await _unitOfWork.CommitAsync();
                return MapToDTO(sp);
            }
            catch (CrudException) { throw; }
            catch (Exception ex)
            {
                throw new CrudException(HttpStatusCode.InternalServerError, "Cập nhật sản phẩm thất bại", ex.Message);
            }
        }

        public async Task<bool> Delete(int id)
        {
            try
            {
                var sp = await _unitOfWork.Repository<SanPham>().GetById(id);
                if (sp == null)
                    throw new CrudException(HttpStatusCode.NotFound, "Sản phẩm không tồn tại", "");

                sp.IsActive = false;
                await _unitOfWork.Repository<SanPham>().Update(sp, id);
                await _unitOfWork.CommitAsync();
                return true;
            }
            catch (CrudException) { throw; }
            catch (Exception ex)
            {
                throw new CrudException(HttpStatusCode.InternalServerError, "Xóa sản phẩm thất bại", ex.Message);
            }
        }

        public async Task<List<TuyChanSanPhamDTO>> GetOptions(int sanPhamId)
        {
            try
            {
                var list = _unitOfWork.Repository<TuyChanSanPham>()
                    .FindAll(tc => tc.SanPhamId == sanPhamId).ToList();
                return list.Select(tc => new TuyChanSanPhamDTO
                {
                    TuyChanId = tc.TuyChanId,
                    TenSize = tc.TenSize,
                    Gia = tc.Gia
                }).ToList();
            }
            catch (Exception ex)
            {
                throw new CrudException(HttpStatusCode.InternalServerError, "Lấy tùy chọn sản phẩm thất bại", ex.Message);
            }
        }

        public async Task<TuyChanSanPhamDTO> CreateOption(int sanPhamId, CreateTuyChanDTO request)
        {
            try
            {
                var sp = await _unitOfWork.Repository<SanPham>().GetById(sanPhamId);
                if (sp == null)
                    throw new CrudException(HttpStatusCode.NotFound, "Sản phẩm không tồn tại", "");

                var tc = new TuyChanSanPham
                {
                    SanPhamId = sanPhamId,
                    TenSize = request.TenSize,
                    Gia = request.Gia
                };

                await _unitOfWork.Repository<TuyChanSanPham>().CreateAsync(tc);
                await _unitOfWork.CommitAsync();

                return new TuyChanSanPhamDTO
                {
                    TuyChanId = tc.TuyChanId,
                    TenSize = tc.TenSize,
                    Gia = tc.Gia
                };
            }
            catch (CrudException) { throw; }
            catch (Exception ex)
            {
                throw new CrudException(HttpStatusCode.InternalServerError, "Tạo tùy chọn sản phẩm thất bại", ex.Message);
            }
        }

        public async Task<bool> DeleteOption(int tuyChanId)
        {
            try
            {
                var tc = await _unitOfWork.Repository<TuyChanSanPham>().GetById(tuyChanId);
                if (tc == null)
                    throw new CrudException(HttpStatusCode.NotFound, "Tùy chọn không tồn tại", "");

                await _unitOfWork.Repository<TuyChanSanPham>().RemoveAsync(tc);
                await _unitOfWork.CommitAsync();
                return true;
            }
            catch (CrudException) { throw; }
            catch (Exception ex)
            {
                throw new CrudException(HttpStatusCode.InternalServerError, "Xóa tùy chọn thất bại", ex.Message);
            }
        }

        private ReadSanPhamDTO MapToDTO(SanPham sp) => new ReadSanPhamDTO
        {
            SanPhamId = sp.SanPhamId,
            TenSanPham = sp.TenSanPham,
            MoTa = sp.MoTa,
            HinhAnh = sp.HinhAnh,
            DanhMucId = sp.DanhMucId,
            TenDanhMuc = sp.DanhMuc?.TenDanhMuc,
            IsActive = sp.IsActive
        };
    }
}
