using Application.DTOs;
using Application.Response;

namespace Application.Interfaces.Services;

public interface IAuthService
{
    Task<GenericResponse<bool>> RegisterAsync(RegisterDto dto);
    Task<GenericResponse<string>> LoginAsync(LoginDto dto);
}
