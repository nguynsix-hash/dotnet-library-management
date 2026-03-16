using Application.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IExcelService
    {
        Task ExportBookListAsync(List<BookDto> books, string filePath);
    }
}
