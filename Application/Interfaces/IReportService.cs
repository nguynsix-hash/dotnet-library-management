using Application.DTOs;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IReportService
    {
        Task<DashboardStatisticsDto> GetDashboardStatisticsAsync();
    }
}
