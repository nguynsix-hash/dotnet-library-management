using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class BorrowRecord
    {
        public int Id { get; set; }

        public int BookId { get; set; }
        public Book Book { get; set; } = null!;

        public int MemberId { get; set; }
        public Member Member { get; set; } = null!;

        public DateTime BorrowDate { get; set; } = DateTime.Now;
        public DateTime DueDate { get; set; } // Ngày hẹn trả
        public DateTime? ReturnDate { get; set; } // Có thể null nếu chưa trả

        public string Status { get; set; } = "Borrowing"; // "Borrowing", "Returned", "Overdue"
    }
}
