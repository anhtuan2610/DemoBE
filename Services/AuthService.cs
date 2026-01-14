using ProjectDemo1.DTOs;
using ProjectDemo1.Services.Interfaces;

namespace ProjectDemo1.Services
{
    public class AuthService : IAuthService
    {
        private readonly ITokenService _tokenService;

        public AuthService(ITokenService tokenService)
        {
            _tokenService = tokenService;
        }

        public ApiResponse<LoginResponse> Login(LoginRequest request)
        {
            // Simple hardcoded check for demo
            if (request.Username == "admin" && request.Password == "password123")
            {
                var response = new LoginResponse
                {
                    Username = request.Username,
                    Token = _tokenService.CreateToken(request.Username)
                };
                return ApiResponse<LoginResponse>.Ok(response, "Login successful");
            }

            return ApiResponse<LoginResponse>.Fail("Invalid username or password");
        }
    }
}
