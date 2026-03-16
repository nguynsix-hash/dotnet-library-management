using Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Application.Interfaces
{
    public interface IBorrowService
    {
        Task<IEnumerable<BorrowRecordDto>> GetAllRecordsAsync();

        // Phân trang
        Task<(IEnumerable<BorrowRecordDto> Records, int TotalCount)> GetRecordsPagedAsync(int page, int pageSize);

        // Tìm kiếm theo tên sách hoặc tên độc giả
        Task<IEnumerable<BorrowRecordDto>> SearchRecordsAsync(string keyword);

        // Hàm Mượn Sách (Cần kiểm tra Kho)
        Task<string> BorrowBookAsync(BorrowRecordDto dto);
        // Hàm Trả Sách (Cộng lại kho)
        Task<string> ReturnBookAsync(int borrowId);
    }
}
