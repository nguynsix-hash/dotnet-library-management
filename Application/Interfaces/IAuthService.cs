using Domain.Entities;
using Application.DTOs;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IAuthService
    {
        Task<User?> LoginAsync(LoginRequestDto request);
    }
}
