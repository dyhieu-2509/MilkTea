using DTOs;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MyServices.InterfaceServices
{
    public interface IReportService
    {
        Task<RevenueReportDTO> GetRevenue(DateTime tuNgay, DateTime denNgay);
        Task<List<TopProductDTO>> GetTopProducts(DateTime tuNgay, DateTime denNgay, int top = 10);
        Task<List<ShiftSummaryDTO>> GetShiftSummary(DateTime tuNgay, DateTime denNgay);
    }
}
