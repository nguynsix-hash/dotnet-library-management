using Domain.Interfaces;
using Domain.Entities;
using Infrastructure.Data;

namespace Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        private IGenericRepository<Book>? _books;
        private IGenericRepository<Category>? _categories;
        private IGenericRepository<Author>? _authors;
        private IGenericRepository<User>? _users;
        private IGenericRepository<BorrowRecord>? _borrowRecords;
        private IGenericRepository<Member>? _members;

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
        }

        public IGenericRepository<Book> Books => _books ??= new GenericRepository<Book>(_context);
        public IGenericRepository<Category> Categories => _categories ??= new GenericRepository<Category>(_context);
        public IGenericRepository<Author> Authors => _authors ??= new GenericRepository<Author>(_context);
        public IGenericRepository<Member> Members => _members ??= new GenericRepository<Member>(_context);
        public IGenericRepository<User> Users => _users ??= new GenericRepository<User>(_context);
        public IGenericRepository<BorrowRecord> BorrowRecords => _borrowRecords ??= new GenericRepository<BorrowRecord>(_context);
        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}