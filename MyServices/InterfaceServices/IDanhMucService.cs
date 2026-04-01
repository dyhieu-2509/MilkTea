using DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MyServices.InterfaceServices
{
    public interface IDanhMucService
    {
        Task<List<ReadDanhMucDTO>> GetAll();
        Task<ReadDanhMucDTO> GetById(int id);
        Task<ReadDanhMucDTO> Create(CreateDanhMucDTO request);
        Task<ReadDanhMucDTO> Update(int id, UpdateDanhMucDTO request);
        Task<bool> Delete(int id);
    }
}
