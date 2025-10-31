using MiniProjectManager.API.DTOs;
using MiniProjectManager.API.Models;

namespace MiniProjectManager.API.Services
{
    public interface IUserService
    {
        Task<User?> AuthenticateAsync(string email, string password);
        Task<User> CreateUserAsync(RegisterDto dto);
        Task<User?> GetByEmailAsync(string email);
        Task<User?> GetByIdAsync(int id);
    }
}
