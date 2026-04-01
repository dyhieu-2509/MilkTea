using DTOs;
using Microsoft.EntityFrameworkCore;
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
    public class ReportService : IReportService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ReportService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<RevenueReportDTO> GetRevenue(DateTime tuNgay, DateTime denNgay)
        {
            try
            {
                var denNgayEnd = denNgay.Date.AddDays(1).AddSeconds(-1);
                var orders = await _unitOfWork.Repository<DonHang>()
                    .GetQueryable()
                    .Where(d => d.TrangThai == "DaThanhToan"
                             && d.ThoiGianTao >= tuNgay.Date
                             && d.ThoiGianTao <= denNgayEnd)
                    .ToListAsync();

                return new RevenueReportDTO
                {
                    TuNgay = tuNgay.Date,
                    DenNgay = denNgay.Date,
                    TongDoanhThu = orders.Sum(d => d.TongTienSauGiam),
                    TongSoDonHang = orders.Count
                };
            }
            catch (Exception ex)
            {
                throw new CrudException(HttpStatusCode.InternalServerError, "Lấy báo cáo doanh thu thất bại", ex.Message);
            }
        }

        public async Task<List<TopProductDTO>> GetTopProducts(DateTime tuNgay, DateTime denNgay, int top)
        {
            try
            {
                var denNgayEnd = denNgay.Date.AddDays(1).AddSeconds(-1);
                var result = await _unitOfWork.Repository<ChiTietDonHang>()
                    .GetQueryable()
                    .Include(c => c.DonHang)
                    .Include(c => c.SanPham)
                    .Where(c => c.DonHang.TrangThai == "DaThanhToan"
                             && c.DonHang.ThoiGianTao >= tuNgay.Date
                             && c.DonHang.ThoiGianTao <= denNgayEnd)
                    .GroupBy(c => new { c.SanPhamId, c.SanPham.TenSanPham })
                    .Select(g => new TopProductDTO
                    {
                        SanPhamId = g.Key.SanPhamId,
                        TenSanPham = g.Key.TenSanPham,
                        TongSoLuongBan = g.Sum(x => x.SoLuong),
                        TongDoanhThu = g.Sum(x => x.GiaLucMua * x.SoLuong)
                    })
                    .OrderByDescending(x => x.TongSoLuongBan)
                    .Take(top)
                    .ToListAsync();

                return result;
            }
            catch (Exception ex)
            {
                throw new CrudException(HttpStatusCode.InternalServerError, "Lấy top sản phẩm thất bại", ex.Message);
            }
        }

        public async Task<List<ShiftSummaryDTO>> GetShiftSummary(DateTime tuNgay, DateTime denNgay)
        {
            try
            {
                var denNgayEnd = denNgay.Date.AddDays(1).AddSeconds(-1);
                var shifts = await _unitOfWork.Repository<Ca>()
                    .GetQueryable()
                    .Include(c => c.NhanVien)
                    .Where(c => c.ThoiGianBatDau >= tuNgay.Date && c.ThoiGianBatDau <= denNgayEnd)
                    .ToListAsync();

                var result = new List<ShiftSummaryDTO>();
                foreach (var ca in shifts)
                {
                    var sodon = _unitOfWork.Repository<DonHang>()
                        .FindAll(d => d.CaId == ca.CaId && d.TrangThai == "DaThanhToan")
                        .Count();
                    result.Add(new ShiftSummaryDTO
                    {
                        CaId = ca.CaId,
                        TenNhanVien = ca.NhanVien?.HoTen,
                        ThoiGianBatDau = ca.ThoiGianBatDau,
                        ThoiGianKetThuc = ca.ThoiGianKetThuc,
                        TongDoanhThu = ca.TongDoanhThuCa ?? 0,
                        TongSoDonHang = sodon,
                        SoTienMoCa = ca.SoTienMoCa,
                        SoTienDongCa = ca.SoTienDongCa
                    });
                }
                return result;
            }
            catch (Exception ex)
            {
                throw new CrudException(HttpStatusCode.InternalServerError, "Lấy tổng kết ca thất bại", ex.Message);
            }
        }
    }
}
