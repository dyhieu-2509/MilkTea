using DTOs;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MyServices.InterfaceServices
{
    public interface IDonHangService
    {
        Task<CalculateResultDTO> Calculate(CalculateOrderDTO request);
        Task<ReadDonHangDTO> Create(string nhanVienId, CreateDonHangDTO request);
        Task<List<ReadDonHangDTO>> GetAll(DateTime? tuNgay, DateTime? denNgay, int? caId, string? trangThai);
        Task<ReadDonHangDTO> GetById(int id);
        Task<ReadDonHangDTO> UpdateTrangThai(int id, UpdateTrangThaiDonHangDTO request);
        Task<bool> Delete(int id, string? lyDoHuy);
    }
}
