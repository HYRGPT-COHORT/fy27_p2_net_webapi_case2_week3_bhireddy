using OnlineShoppingApi.DTOs;

namespace OnlineShoppingApi.Services;

public interface IUserService
{
    Task<UserResponseDto> RegisterAsync(RegisterRequestDto request);

    Task<bool> LoginAsync(LoginRequestDto request);
}