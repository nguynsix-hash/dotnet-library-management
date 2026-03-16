using Application.Interfaces;
using Domain.Entities;
using Domain.Interfaces;
using System.Linq;
using System.Threading.Tasks;
using Application.DTOs;

namespace Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _unitOfWork;

        public AuthService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<User?> LoginAsync(LoginRequestDto request)
        {
            // Lấy danh sách user từ DB
           
            var users = await _unitOfWork.Users.GetAllAsync();

            var user = users.FirstOrDefault(u => u.Username == request.Username && u.Password == request.Password);
            return user;
        }
    }
}
