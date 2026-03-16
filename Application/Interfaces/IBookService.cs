using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.DTOs;
using Domain.Entities;

namespace Application.Interfaces
{
    public interface IBookService
    {
        Task<IEnumerable<BookDto>> GetAllBooksAsync(); // Trả về DTO
        Task<BookDto?> GetBookByIdAsync(int id);       // Trả về DTO
        Task AddBookAsync(BookDto bookDto);            // Nhận vào DTO
        Task UpdateBookAsync(BookDto bookDto);         // Nhận vào DTO
        Task DeleteBookAsync(int id);
        Task<IEnumerable<BookDto>> SearchBooksAsync(string keyword);
        Task<(IEnumerable<BookDto> Books, int TotalCount)> GetBooksPagedAsync(int page, int pageSize);
    }
}
