using DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MyServices.InterfaceServices
{
    public interface IToppingService
    {
        Task<List<ReadToppingDTO>> GetAll();
        Task<ReadToppingDTO> GetById(int id);
        Task<ReadToppingDTO> Create(CreateToppingDTO request);
        Task<ReadToppingDTO> Update(int id, UpdateToppingDTO request);
        Task<bool> Delete(int id);
    }
}
