using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Author
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string? Bio { get; set; } // Dấu ? nghĩa là có thể null

        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}
