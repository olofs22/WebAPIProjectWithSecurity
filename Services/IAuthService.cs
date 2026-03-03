using WebAPIProjectWithSecurity.Models;

namespace WebAPIProjectWithSecurity.Services
{
    public interface IAuthService
    {
        Task<LoginResponse> LoginAsync(LoginRequest request);
        string GenerateToken(string username);
    }
}
