using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services
{
    public class BookService : IBookService
    {
        private readonly IUnitOfWork _unitOfWork;

        public BookService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<BookDto>> GetAllBooksAsync()
        {
            var books = await _unitOfWork.Books.GetAllAsync();

            // Mapping từ Entity sang DTO
            return books.Select(b => new BookDto
            {
                Id = b.Id,
                Title = b.Title,
                ISBN = b.ISBN,
                YearPublished = b.YearPublished,
                Quantity = b.Quantity,
                CategoryId = b.CategoryId,
                CategoryName = b.Category?.Name ?? "N/A", // Cần Include ở UnitOfWork nếu muốn lấy tên
                AuthorId = b.AuthorId,
                AuthorName = b.Author?.FullName ?? "N/A"
            }).ToList();
        }

        public async Task<BookDto?> GetBookByIdAsync(int id)
        {
            var b = await _unitOfWork.Books.GetByIdAsync(id);
            if (b == null) return null;

            return new BookDto
            {
                Id = b.Id,
                Title = b.Title,
                ISBN = b.ISBN,
                CategoryId = b.CategoryId,
                AuthorId = b.AuthorId,
                YearPublished = b.YearPublished,
                Quantity = b.Quantity
            };
        }

        public async Task AddBookAsync(BookDto dto)
        {
            // Mapping từ DTO sang Entity
            var book = new Book
            {
                Title = dto.Title,
                ISBN = dto.ISBN,
                YearPublished = dto.YearPublished,
                Quantity = dto.Quantity,
                CategoryId = dto.CategoryId,
                AuthorId = dto.AuthorId
            };

            await _unitOfWork.Books.AddAsync(book);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task UpdateBookAsync(BookDto dto)
        {
            var book = await _unitOfWork.Books.GetByIdAsync(dto.Id);
            if (book != null)
            {
                // Cập nhật từng trường
                book.Title = dto.Title;
                book.ISBN = dto.ISBN;
                book.YearPublished = dto.YearPublished;
                book.Quantity = dto.Quantity;
                book.CategoryId = dto.CategoryId;
                book.AuthorId = dto.AuthorId;

                _unitOfWork.Books.Update(book);
                await _unitOfWork.SaveChangesAsync();
            }
        }

        public async Task DeleteBookAsync(int id)
        {
            var book = await _unitOfWork.Books.GetByIdAsync(id);
            if (book != null)
            {
                _unitOfWork.Books.Delete(book);
                await _unitOfWork.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<BookDto>> SearchBooksAsync(string keyword)
        {
            var books = await _unitOfWork.Books.FindAsync(b => b.Title.Contains(keyword) || b.ISBN.Contains(keyword));
            return books.Select(b => new BookDto
            {
                Id = b.Id,
                Title = b.Title,
                ISBN = b.ISBN,
                YearPublished = b.YearPublished,
                Quantity = b.Quantity,
                CategoryId = b.CategoryId,
                AuthorId = b.AuthorId
            });
        }

        public async Task<(IEnumerable<BookDto> Books, int TotalCount)> GetBooksPagedAsync(int page, int pageSize)
        {
            var (books, totalCount) = await _unitOfWork.Books.GetPagedAsync(page, pageSize);
            var bookDtos = books.Select(b => new BookDto
            {
                Id = b.Id,
                Title = b.Title,
                ISBN = b.ISBN,
                YearPublished = b.YearPublished,
                Quantity = b.Quantity,
                CategoryId = b.CategoryId,
                CategoryName = b.Category?.Name ?? "N/A",
                AuthorId = b.AuthorId,
                AuthorName = b.Author?.FullName ?? "N/A"
            }).ToList();
            return (bookDtos, totalCount);
        }
    }
}