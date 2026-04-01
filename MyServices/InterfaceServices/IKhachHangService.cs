using DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MyServices.InterfaceServices
{
    public interface IKhachHangService
    {
        Task<List<ReadKhachHangDTO>> GetAll();
        Task<ReadKhachHangDTO> Search(string soDienThoai);
        Task<ReadKhachHangDTO> GetById(int id);
        Task<ReadKhachHangDTO> Create(CreateKhachHangDTO request);
        Task<ReadKhachHangDTO> Update(int id, UpdateKhachHangDTO request);
        Task<List<ReadDonHangDTO>> GetLichSu(int id);
    }
}
