using Application.DTOs;
using Application.Interfaces;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace Application.Services
{
    public class ExcelService : IExcelService
    {
        public async Task ExportBookListAsync(List<BookDto> books, string filePath)
        {
            // Run on background thread to avoid blocking UI
            await Task.Run(() =>
            {
                // EPPlus License Context
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Danh Sách Sách");

                    // 1. Header
                    worksheet.Cells[1, 1].Value = "Mã Sách";
                    worksheet.Cells[1, 2].Value = "Tên Sách";
                    worksheet.Cells[1, 3].Value = "Tác Giả";
                    worksheet.Cells[1, 4].Value = "Thể Loại";
                    worksheet.Cells[1, 5].Value = "Năm XB";
                    worksheet.Cells[1, 6].Value = "Số Lượng";

                    // Định dạng Header (In đậm, màu nền)
                    using (var range = worksheet.Cells[1, 1, 1, 6])
                    {
                        range.Style.Font.Bold = true;
                        range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightBlue);
                        range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    }

                    // 2. Data
                    int row = 2;
                    foreach (var book in books)
                    {
                        worksheet.Cells[row, 1].Value = book.Id;
                        worksheet.Cells[row, 2].Value = book.Title;
                        worksheet.Cells[row, 3].Value = book.AuthorName;
                        worksheet.Cells[row, 4].Value = book.CategoryName;
                        worksheet.Cells[row, 5].Value = book.YearPublished;
                        worksheet.Cells[row, 6].Value = book.Quantity;
                        row++;
                    }

                    // Auto fit cột cho đẹp
                    worksheet.Cells.AutoFitColumns();

                    // 3. Save
                    FileInfo file = new FileInfo(filePath);
                    package.SaveAs(file);
                }
            });
        }
    }
}
