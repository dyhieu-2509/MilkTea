using DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MyServices.InterfaceServices
{
    public interface ICaService
    {
        Task<ReadCaDTO> MoCa(string nhanVienId, MoCaDTO request);
        Task<ReadCaDTO> DongCa(int caId, DongCaDTO request);
        Task<List<ReadCaDTO>> GetAll();
        Task<ReadCaDTO> GetById(int id);
    }
}
