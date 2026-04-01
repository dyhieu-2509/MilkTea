using DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MyServices.InterfaceServices
{
    public interface ISanPhamService
    {
        Task<List<ReadSanPhamDTO>> GetAll(int? danhMucId = null, string? tenTimKiem = null, int page = 1, int pageSize = 10);
        Task<ReadSanPhamDTO> GetById(int id);
        Task<ReadSanPhamDTO> Create(CreateSanPhamDTO request);
        Task<ReadSanPhamDTO> Update(int id, UpdateSanPhamDTO request);
        Task<bool> Delete(int id);
        Task<List<TuyChanSanPhamDTO>> GetOptions(int sanPhamId);
        Task<TuyChanSanPhamDTO> CreateOption(int sanPhamId, CreateTuyChanDTO request);
        Task<bool> DeleteOption(int tuyChanId);
    }
}
