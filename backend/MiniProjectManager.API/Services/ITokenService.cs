using MiniProjectManager.API.Models;
using MiniProjectManager.API.DTOs;

namespace MiniProjectManager.API.Services
{
    public interface ITokenService
    {
        AuthResponseDto CreateToken(User user);
    }
}
