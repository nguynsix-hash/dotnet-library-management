using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string ISBN { get; set; } = string.Empty;
        public int YearPublished { get; set; }
        public int Quantity { get; set; } // Số lượng trong kho

        // Khóa ngoại đến Category
        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;
        // Khóa ngoại đến Author
        public int AuthorId { get; set; }
        public Author Author { get; set; } = null!;
        public ICollection<BorrowRecord> BorrowRecords { get; set; } = new List<BorrowRecord>();
    }
}
