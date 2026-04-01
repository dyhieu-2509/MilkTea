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
    public class DanhMucService : IDanhMucService
    {
        private readonly IUnitOfWork _unitOfWork;

        public DanhMucService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<ReadDanhMucDTO>> GetAll()
        {
            try
            {
                var list = _unitOfWork.Repository<DanhMuc>().GetQueryable().ToList();
                return list.Select(MapToDTO).ToList();
            }
            catch (Exception ex)
            {
                throw new CrudException(HttpStatusCode.InternalServerError, "Lấy danh sách danh mục thất bại", ex.Message);
            }
        }

        public async Task<ReadDanhMucDTO> GetById(int id)
        {
            try
            {
                var dm = await _unitOfWork.Repository<DanhMuc>().GetById(id);
                if (dm == null)
                    throw new CrudException(HttpStatusCode.NotFound, "Danh mục không tồn tại", "");
                return MapToDTO(dm);
            }
            catch (CrudException) { throw; }
            catch (Exception ex)
            {
                throw new CrudException(HttpStatusCode.InternalServerError, "Lấy danh mục thất bại", ex.Message);
            }
        }

        public async Task<ReadDanhMucDTO> Create(CreateDanhMucDTO request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.TenDanhMuc))
                    throw new CrudException(HttpStatusCode.BadRequest, "Tên danh mục không được để trống", "");

                var dm = new DanhMuc
                {
                    TenDanhMuc = request.TenDanhMuc,
                    MoTa = request.MoTa,
                    IsActive = true
                };

                await _unitOfWork.Repository<DanhMuc>().CreateAsync(dm);
                await _unitOfWork.CommitAsync();
                return MapToDTO(dm);
            }
            catch (CrudException) { throw; }
            catch (Exception ex)
            {
                throw new CrudException(HttpStatusCode.InternalServerError, "Tạo danh mục thất bại", ex.Message);
            }
        }

        public async Task<ReadDanhMucDTO> Update(int id, UpdateDanhMucDTO request)
        {
            try
            {
                var dm = await _unitOfWork.Repository<DanhMuc>().GetById(id);
                if (dm == null)
                    throw new CrudException(HttpStatusCode.NotFound, "Danh mục không tồn tại", "");

                if (request.TenDanhMuc != null) dm.TenDanhMuc = request.TenDanhMuc;
                if (request.MoTa != null) dm.MoTa = request.MoTa;
                if (request.IsActive.HasValue) dm.IsActive = request.IsActive.Value;

                await _unitOfWork.Repository<DanhMuc>().Update(dm, id);
                await _unitOfWork.CommitAsync();
                return MapToDTO(dm);
            }
            catch (CrudException) { throw; }
            catch (Exception ex)
            {
                throw new CrudException(HttpStatusCode.InternalServerError, "Cập nhật danh mục thất bại", ex.Message);
            }
        }

        public async Task<bool> Delete(int id)
        {
            try
            {
                var dm = await _unitOfWork.Repository<DanhMuc>().GetById(id);
                if (dm == null)
                    throw new CrudException(HttpStatusCode.NotFound, "Danh mục không tồn tại", "");

                dm.IsActive = false;
                await _unitOfWork.Repository<DanhMuc>().Update(dm, id);
                await _unitOfWork.CommitAsync();
                return true;
            }
            catch (CrudException) { throw; }
            catch (Exception ex)
            {
                throw new CrudException(HttpStatusCode.InternalServerError, "Xóa danh mục thất bại", ex.Message);
            }
        }

        private ReadDanhMucDTO MapToDTO(DanhMuc dm) => new ReadDanhMucDTO
        {
            DanhMucId = dm.DanhMucId,
            TenDanhMuc = dm.TenDanhMuc,
            MoTa = dm.MoTa,
            IsActive = dm.IsActive
        };
    }
}
