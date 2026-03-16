using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IGenericRepository<Domain.Entities.Book> Books { get; }
        IGenericRepository<Category> Categories { get; }
        IGenericRepository<Author> Authors { get; }
        IGenericRepository<Member> Members { get; }
        IGenericRepository<User> Users { get; }
        IGenericRepository<BorrowRecord> BorrowRecords { get; }
        
        Task<int> SaveChangesAsync();
    }
}
