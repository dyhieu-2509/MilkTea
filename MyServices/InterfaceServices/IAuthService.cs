using DTOs;
using System.Threading.Tasks;

namespace MyServices.InterfaceServices
{
    public interface IAuthService
    {
        Task<TokenDTO> Login(LoginDTO request);
        Task<TokenDTO> RefreshToken(RefreshTokenDTO request);
        Task<ReadNhanVienDTO> GetProfile(string nhanVienId);
        Task<bool> ChangePassword(string nhanVienId, ChangePasswordDTO request);
        Task<ReadNhanVienDTO> Register(CreateNhanVienDTO request);
    }
}
