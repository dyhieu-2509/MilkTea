using DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MyServices.InterfaceServices
{
    public interface INhanVienService
    {
        Task<List<ReadNhanVienDTO>> GetAll();
        Task<ReadNhanVienDTO> GetById(string id);
        Task<ReadNhanVienDTO> Create(CreateNhanVienDTO request);
        Task<ReadNhanVienDTO> Update(string id, UpdateNhanVienDTO request);
        Task<bool> Delete(string id);
    }
}
