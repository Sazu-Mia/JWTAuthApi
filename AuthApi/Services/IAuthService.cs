using AuthApi.DTOs;

namespace AuthApi.Services
{
    public interface IAuthService
    {
        Task<AuthResponse?> RegisterAsync(RegisterRequest request);
        Task<AuthResponse?> LoginAsync(LoginRequest request);
        Task<bool> UserExitsAsync(string username, string email);
    }
}
