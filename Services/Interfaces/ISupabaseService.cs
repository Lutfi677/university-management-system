using UniversitySystem.Models.Auth;

namespace UniversitySystem.Services.Interfaces
{
    public interface ISupabaseService
    {
        Task<AuthResponse> LoginAsync(LoginRequest request);
        Task<AuthResponse> RegisterAsync(RegisterRequest request);
        Task<bool> LogoutAsync();
        Task<bool> VerifyTokenAsync(string token);
        Task<string?> GetUserIdFromTokenAsync(string token);
        Task<AuthResponse?> GetUserFromTokenAsync(string token);
    }
}