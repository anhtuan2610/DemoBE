using ProjectDemo1.DTOs;

namespace ProjectDemo1.Services.Interfaces
{
    public interface IAuthService
    {
        ApiResponse<LoginResponse> Login(LoginRequest request);
    }
}
