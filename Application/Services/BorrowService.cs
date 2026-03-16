using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services
{
    public class BorrowService : IBorrowService
    {
        private readonly IUnitOfWork _unitOfWork;

        public BorrowService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<BorrowRecordDto>> GetAllRecordsAsync()
        {
            // Cần Include cả Book và Member để lấy tên hiển thị
            // Tuy nhiên GenericRepository hiện tại chưa hỗ trợ Include sâu custom
            // Tạm thời lấy hết lên rồi map (Hoặc sau này nâng cấp Repository sau)
            var records = await _unitOfWork.BorrowRecords.GetAllAsync();
            var books = await _unitOfWork.Books.GetAllAsync();
            var members = await _unitOfWork.Members.GetAllAsync();

            // Join dữ liệu trong bộ nhớ (đơn giản, dễ hiểu)
            var query = from r in records
                        join b in books on r.BookId equals b.Id
                        join m in members on r.MemberId equals m.Id
                        select new BorrowRecordDto
                        {
                            Id = r.Id,
                            BookId = r.BookId,
                            BookTitle = b.Title,
                            MemberId = r.MemberId,
                            MemberName = m.FullName,
                            BorrowDate = r.BorrowDate,
                            DueDate = r.DueDate,
                            ReturnDate = r.ReturnDate,
                            Status = r.Status
                        };

            return query.OrderByDescending(x => x.BorrowDate).ToList();
        }

        // PHÂN TRANG
        public async Task<(IEnumerable<BorrowRecordDto> Records, int TotalCount)> GetRecordsPagedAsync(int page, int pageSize)
        {
            var records = await _unitOfWork.BorrowRecords.GetAllAsync();
            var books = await _unitOfWork.Books.GetAllAsync();
            var members = await _unitOfWork.Members.GetAllAsync();

            var query = from r in records
                        join b in books on r.BookId equals b.Id
                        join m in members on r.MemberId equals m.Id
                        orderby r.BorrowDate descending
                        select new BorrowRecordDto
                        {
                            Id = r.Id,
                            BookId = r.BookId,
                            BookTitle = b.Title,
                            MemberId = r.MemberId,
                            MemberName = m.FullName,
                            BorrowDate = r.BorrowDate,
                            DueDate = r.DueDate,
                            ReturnDate = r.ReturnDate,
                            Status = r.Status
                        };

            int totalCount = query.Count();
            var pagedData = query.Skip((page - 1) * pageSize).Take(pageSize).ToList();

            return (pagedData, totalCount);
        }

        // TÌM KIẾM
        public async Task<IEnumerable<BorrowRecordDto>> SearchRecordsAsync(string keyword)
        {
            var records = await _unitOfWork.BorrowRecords.GetAllAsync();
            var books = await _unitOfWork.Books.GetAllAsync();
            var members = await _unitOfWork.Members.GetAllAsync();

            keyword = keyword.ToLower();

            var query = from r in records
                        join b in books on r.BookId equals b.Id
                        join m in members on r.MemberId equals m.Id
                        where b.Title.ToLower().Contains(keyword) || m.FullName.ToLower().Contains(keyword)
                        orderby r.BorrowDate descending
                        select new BorrowRecordDto
                        {
                            Id = r.Id,
                            BookId = r.BookId,
                            BookTitle = b.Title,
                            MemberId = r.MemberId,
                            MemberName = m.FullName,
                            BorrowDate = r.BorrowDate,
                            DueDate = r.DueDate,
                            ReturnDate = r.ReturnDate,
                            Status = r.Status
                        };

            return query.ToList();
        }

        public async Task<string> BorrowBookAsync(BorrowRecordDto dto)
        {
            // 1. Kiểm tra sách có tồn tại và còn hàng không
            var book = await _unitOfWork.Books.GetByIdAsync(dto.BookId);
            if (book == null) return "Sách không tồn tại!";
            if (book.Quantity < 1) return "Sách đã hết!";

            // 2. Tạo phiếu mượn
            var record = new BorrowRecord
            {
                BookId = dto.BookId,
                MemberId = dto.MemberId,
                BorrowDate = DateTime.Now,
                DueDate = dto.DueDate,
                Status = "Borrowing"
            };

            // 3. Trừ kho
            book.Quantity -= 1;

            // 4. Lưu
            await _unitOfWork.BorrowRecords.AddAsync(record);
            _unitOfWork.Books.Update(book);
            await _unitOfWork.SaveChangesAsync();

            return "Thành công"; // Trả về chuỗi rỗng hoặc thông báo
        }

        public async Task<string> ReturnBookAsync(int borrowId)
        {
            var record = await _unitOfWork.BorrowRecords.GetByIdAsync(borrowId);
            if (record == null) return "Phiếu mượn không tồn tại!";
            if (record.ReturnDate != null) return "Sách này đã trả rồi!";

            // 1. Cập nhật ngày trả
            record.ReturnDate = DateTime.Now;
            record.Status = "Returned";

            // 2. Cộng lại kho sách
            var book = await _unitOfWork.Books.GetByIdAsync(record.BookId);
            if (book != null)
            {
                book.Quantity += 1;
                _unitOfWork.Books.Update(book);
            }

            // 3. Lưu
            _unitOfWork.BorrowRecords.Update(record);
            await _unitOfWork.SaveChangesAsync();

            return "Thành công";
        }
    }
}