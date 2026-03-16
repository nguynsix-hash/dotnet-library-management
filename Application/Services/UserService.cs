using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;

        public UserService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<UserDto>> GetAllUsersAsync()
        {
            var users = await _unitOfWork.Users.GetAllAsync();
            return users.Select(u => new UserDto
            {
                Id = u.Id,
                Username = u.Username,
                Password = u.Password,
                FullName = u.FullName,
                Role = u.Role
            }).ToList();
        }

        public async Task<UserDto?> GetUserByIdAsync(int id)
        {
            var u = await _unitOfWork.Users.GetByIdAsync(id);
            if (u == null) return null;
            return new UserDto
            {
                Id = u.Id,
                Username = u.Username,
                Password = u.Password,
                FullName = u.FullName,
                Role = u.Role
            };
        }

        public async Task<UserDto?> LoginAsync(string username, string password)
        {
            var users = await _unitOfWork.Users.FindAsync(u => u.Username == username && u.Password == password);
            var user = users.FirstOrDefault();

            if (user == null) return null;

            return new UserDto
            {
                Id = user.Id,
                Username = user.Username,
                FullName = user.FullName,
                Role = user.Role
            };
        }

        public async Task AddUserAsync(UserDto dto)
        {
            // Kiểm tra trùng Username nếu cần (tạm bỏ qua)
            var user = new User
            {
                Username = dto.Username,
                Password = dto.Password, // Lưu ý: Nên mã hóa Password ở đây
                FullName = dto.FullName,
                Role = dto.Role
            };
            await _unitOfWork.Users.AddAsync(user);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task UpdateUserAsync(UserDto dto)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(dto.Id);
            if (user != null)
            {
                user.Username = dto.Username;
                user.Password = dto.Password;
                user.FullName = dto.FullName;
                user.Role = dto.Role;

                _unitOfWork.Users.Update(user);
                await _unitOfWork.SaveChangesAsync();
            }
        }

        public async Task DeleteUserAsync(int id)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(id);
            if (user != null)
            {
                _unitOfWork.Users.Delete(user);
                await _unitOfWork.SaveChangesAsync();
            }
        }
    }
}