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
    public class ToppingService : IToppingService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ToppingService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<ReadToppingDTO>> GetAll()
        {
            try
            {
                var list = _unitOfWork.Repository<Topping>().GetQueryable().ToList();
                return list.Select(MapToDTO).ToList();
            }
            catch (Exception ex)
            {
                throw new CrudException(HttpStatusCode.InternalServerError, "Lấy danh sách topping thất bại", ex.Message);
            }
        }

        public async Task<ReadToppingDTO> GetById(int id)
        {
            try
            {
                var tp = await _unitOfWork.Repository<Topping>().GetById(id);
                if (tp == null)
                    throw new CrudException(HttpStatusCode.NotFound, "Topping không tồn tại", "");
                return MapToDTO(tp);
            }
            catch (CrudException) { throw; }
            catch (Exception ex)
            {
                throw new CrudException(HttpStatusCode.InternalServerError, "Lấy topping thất bại", ex.Message);
            }
        }

        public async Task<ReadToppingDTO> Create(CreateToppingDTO request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.TenTopping))
                    throw new CrudException(HttpStatusCode.BadRequest, "Tên topping không được để trống", "");

                var tp = new Topping
                {
                    TenTopping = request.TenTopping,
                    GiaCongThem = request.GiaCongThem,
                    IsActive = true
                };

                await _unitOfWork.Repository<Topping>().CreateAsync(tp);
                await _unitOfWork.CommitAsync();
                return MapToDTO(tp);
            }
            catch (CrudException) { throw; }
            catch (Exception ex)
            {
                throw new CrudException(HttpStatusCode.InternalServerError, "Tạo topping thất bại", ex.Message);
            }
        }

        public async Task<ReadToppingDTO> Update(int id, UpdateToppingDTO request)
        {
            try
            {
                var tp = await _unitOfWork.Repository<Topping>().GetById(id);
                if (tp == null)
                    throw new CrudException(HttpStatusCode.NotFound, "Topping không tồn tại", "");

                if (request.TenTopping != null) tp.TenTopping = request.TenTopping;
                if (request.GiaCongThem.HasValue) tp.GiaCongThem = request.GiaCongThem.Value;
                if (request.IsActive.HasValue) tp.IsActive = request.IsActive.Value;

                await _unitOfWork.Repository<Topping>().Update(tp, id);
                await _unitOfWork.CommitAsync();
                return MapToDTO(tp);
            }
            catch (CrudException) { throw; }
            catch (Exception ex)
            {
                throw new CrudException(HttpStatusCode.InternalServerError, "Cập nhật topping thất bại", ex.Message);
            }
        }

        public async Task<bool> Delete(int id)
        {
            try
            {
                var tp = await _unitOfWork.Repository<Topping>().GetById(id);
                if (tp == null)
                    throw new CrudException(HttpStatusCode.NotFound, "Topping không tồn tại", "");

                tp.IsActive = false;
                await _unitOfWork.Repository<Topping>().Update(tp, id);
                await _unitOfWork.CommitAsync();
                return true;
            }
            catch (CrudException) { throw; }
            catch (Exception ex)
            {
                throw new CrudException(HttpStatusCode.InternalServerError, "Xóa topping thất bại", ex.Message);
            }
        }

        private ReadToppingDTO MapToDTO(Topping tp) => new ReadToppingDTO
        {
            ToppingId = tp.ToppingId,
            TenTopping = tp.TenTopping,
            GiaCongThem = tp.GiaCongThem,
            IsActive = tp.IsActive
        };
    }
}
