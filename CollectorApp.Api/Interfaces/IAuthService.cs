using CollectorApp.Api.Dtos;
using CollectorApp.Api.Models;

namespace CollectorApp.Api.Interfaces;

public interface IAuthService
{
    Task RegisterAsync(LoginModel model);
    Task<AuthResponseDto> LoginAsync(LoginModel model);
}
