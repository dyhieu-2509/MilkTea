using DTOs;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Models;
using Models.UnitOfWork;
using MyServices.Exceptions;
using MyServices.InterfaceServices;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace MyServices.ImplementServices
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _config;

        public AuthService(IUnitOfWork unitOfWork, IConfiguration config)
        {
            _unitOfWork = unitOfWork;
            _config = config;
        }

        public async Task<TokenDTO> Login(LoginDTO request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.TenDangNhap) || string.IsNullOrWhiteSpace(request.MatKhau))
                    throw new CrudException(HttpStatusCode.BadRequest, "Tên đăng nhập và mật khẩu không được để trống", "");

                var nhanVien = await _unitOfWork.Repository<NhanVien>()
                    .FindAsync(nv => nv.TenDangNhap == request.TenDangNhap);

                if (nhanVien == null || !nhanVien.IsActive)
                    throw new CrudException(HttpStatusCode.Unauthorized, "Tên đăng nhập không tồn tại hoặc tài khoản bị khóa", "");

                if (!BCrypt.Net.BCrypt.Verify(request.MatKhau, nhanVien.MatKhauHash))
                    throw new CrudException(HttpStatusCode.Unauthorized, "Mật khẩu không đúng", "");

                var accessToken = GenerateAccessToken(nhanVien);
                var refreshToken = GenerateRefreshToken();

                nhanVien.RefreshToken = refreshToken;
                nhanVien.RefreshTokenHetHan = DateTime.UtcNow.AddDays(7);
                await _unitOfWork.Repository<NhanVien>().UpdateString(nhanVien, nhanVien.NhanVienId);
                await _unitOfWork.CommitAsync();

                return new TokenDTO
                {
                    AccessToken = accessToken,
                    RefreshToken = refreshToken,
                    NhanVienId = nhanVien.NhanVienId,
                    HoTen = nhanVien.HoTen,
                    VaiTro = nhanVien.VaiTro
                };
            }
            catch (CrudException) { throw; }
            catch (Exception ex)
            {
                throw new CrudException(HttpStatusCode.InternalServerError, "Đăng nhập thất bại", ex.Message);
            }
        }

        public async Task<TokenDTO> RefreshToken(RefreshTokenDTO request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.RefreshToken))
                    throw new CrudException(HttpStatusCode.BadRequest, "Refresh token không hợp lệ", "");

                var nhanVien = await _unitOfWork.Repository<NhanVien>()
                    .FindAsync(nv => nv.RefreshToken == request.RefreshToken);

                if (nhanVien == null)
                    throw new CrudException(HttpStatusCode.Unauthorized, "Refresh token không hợp lệ", "");

                if (nhanVien.RefreshTokenHetHan < DateTime.UtcNow)
                    throw new CrudException(HttpStatusCode.Unauthorized, "Refresh token đã hết hạn", "");

                var accessToken = GenerateAccessToken(nhanVien);
                var newRefreshToken = GenerateRefreshToken();

                nhanVien.RefreshToken = newRefreshToken;
                nhanVien.RefreshTokenHetHan = DateTime.UtcNow.AddDays(7);
                await _unitOfWork.Repository<NhanVien>().UpdateString(nhanVien, nhanVien.NhanVienId);
                await _unitOfWork.CommitAsync();

                return new TokenDTO
                {
                    AccessToken = accessToken,
                    RefreshToken = newRefreshToken,
                    NhanVienId = nhanVien.NhanVienId,
                    HoTen = nhanVien.HoTen,
                    VaiTro = nhanVien.VaiTro
                };
            }
            catch (CrudException) { throw; }
            catch (Exception ex)
            {
                throw new CrudException(HttpStatusCode.InternalServerError, "Làm mới token thất bại", ex.Message);
            }
        }

        public async Task<ReadNhanVienDTO> GetProfile(string nhanVienId)
        {
            try
            {
                var nhanVien = await _unitOfWork.Repository<NhanVien>().GetByStringId(nhanVienId);
                if (nhanVien == null)
                    throw new CrudException(HttpStatusCode.NotFound, "Nhân viên không tồn tại", "");

                return MapToDTO(nhanVien);
            }
            catch (CrudException) { throw; }
            catch (Exception ex)
            {
                throw new CrudException(HttpStatusCode.InternalServerError, "Lấy thông tin thất bại", ex.Message);
            }
        }

        public async Task<bool> ChangePassword(string nhanVienId, ChangePasswordDTO request)
        {
            try
            {
                var nhanVien = await _unitOfWork.Repository<NhanVien>().GetByStringId(nhanVienId);
                if (nhanVien == null)
                    throw new CrudException(HttpStatusCode.NotFound, "Nhân viên không tồn tại", "");

                if (!BCrypt.Net.BCrypt.Verify(request.MatKhauCu, nhanVien.MatKhauHash))
                    throw new CrudException(HttpStatusCode.BadRequest, "Mật khẩu cũ không đúng", "");

                if (string.IsNullOrWhiteSpace(request.MatKhauMoi) || request.MatKhauMoi.Length < 8)
                    throw new CrudException(HttpStatusCode.BadRequest, "Mật khẩu mới phải có ít nhất 8 ký tự", "");

                nhanVien.MatKhauHash = BCrypt.Net.BCrypt.HashPassword(request.MatKhauMoi);
                await _unitOfWork.Repository<NhanVien>().UpdateString(nhanVien, nhanVienId);
                await _unitOfWork.CommitAsync();

                return true;
            }
            catch (CrudException) { throw; }
            catch (Exception ex)
            {
                throw new CrudException(HttpStatusCode.InternalServerError, "Đổi mật khẩu thất bại", ex.Message);
            }
        }

        private string GenerateAccessToken(NhanVien nhanVien)
        {
            var secret = _config["ApiSetting:Secret"];
            var key = Encoding.UTF8.GetBytes(secret!);
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, nhanVien.NhanVienId),
                new Claim(ClaimTypes.Name, nhanVien.HoTen),
                new Claim(ClaimTypes.Role, nhanVien.VaiTro)
            };
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddHours(8),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };
            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        private string GenerateRefreshToken()
        {
            return Guid.NewGuid().ToString("N") + Guid.NewGuid().ToString("N");
        }

        private ReadNhanVienDTO MapToDTO(NhanVien nv) => new ReadNhanVienDTO
        {
            NhanVienId = nv.NhanVienId,
            HoTen = nv.HoTen,
            TenDangNhap = nv.TenDangNhap,
            VaiTro = nv.VaiTro,
            SoDienThoai = nv.SoDienThoai,
            Email = nv.Email,
            IsActive = nv.IsActive,
            NgayTao = nv.NgayTao
        };

        public async Task<ReadNhanVienDTO> Register(CreateNhanVienDTO request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.TenDangNhap) || string.IsNullOrWhiteSpace(request.MatKhau))
                    throw new CrudException(HttpStatusCode.BadRequest, "Tên đăng nhập và mật khẩu không được để trống", "");

                if (request.MatKhau.Length < 8)
                    throw new CrudException(HttpStatusCode.BadRequest, "Mật khẩu phải có ít nhất 8 ký tự", "");

                var exist = _unitOfWork.Repository<NhanVien>().Find(nv => nv.TenDangNhap == request.TenDangNhap);
                if (exist != null)
                    throw new CrudException(HttpStatusCode.BadRequest, "Tên đăng nhập đã tồn tại", "");

                var nv = new NhanVien
                {
                    NhanVienId = "NV" + DateTime.Now.ToString("yyyyMMddHHmmssfff"),
                    HoTen = request.HoTen,
                    TenDangNhap = request.TenDangNhap,
                    MatKhauHash = BCrypt.Net.BCrypt.HashPassword(request.MatKhau),
                    VaiTro = request.VaiTro,
                    SoDienThoai = request.SoDienThoai,
                    Email = request.Email,
                    IsActive = true,
                    NgayTao = DateTime.Now
                };

                await _unitOfWork.Repository<NhanVien>().CreateAsync(nv);
                await _unitOfWork.CommitAsync();
                return MapToDTO(nv);
            }
            catch (CrudException) { throw; }
            catch (Exception ex)
            {
                throw new CrudException(HttpStatusCode.InternalServerError, "Đăng ký thất bại", ex.Message);
            }
        }
    }
}
