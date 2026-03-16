using Application.DTOs;
using Application.Interfaces;
using Domain.Interfaces;
using System.Linq;
using System.Threading.Tasks;

namespace Application.Services
{
    public class ReportService : IReportService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ReportService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<DashboardStatisticsDto> GetDashboardStatisticsAsync()
        {
            // Lấy dữ liệu thô từ DB
            var books = await _unitOfWork.Books.GetAllAsync();
            var members = await _unitOfWork.Members.GetAllAsync();
            var authors = await _unitOfWork.Authors.GetAllAsync();
            var borrowRecords = await _unitOfWork.BorrowRecords.GetAllAsync();

            // Tính toán
            return new DashboardStatisticsDto
            {
                TotalBooks = books.Count(),
                TotalMembers = members.Count(),
                TotalAuthors = authors.Count(),
                BooksBorrowed = borrowRecords.Count(r => r.ReturnDate == null) // Đang mượn = Chưa có ngày trả
            };
        }
    }
}
