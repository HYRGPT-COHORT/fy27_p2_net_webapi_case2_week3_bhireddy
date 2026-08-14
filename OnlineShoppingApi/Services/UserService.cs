using Microsoft.EntityFrameworkCore;
using OnlineShoppingApi.DTOs;
using OnlineShoppingApi.Exceptions;
using OnlineShoppingApi.Models;
using OnlineShoppingApi.Repositories;
using System.Security.Cryptography;
using System.Text;

namespace OnlineShoppingApi.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<UserResponseDto> RegisterAsync(RegisterRequestDto request)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        var exists = await _userRepository.Query()
            .AnyAsync(x => x.Email == email);

        if (exists)
            throw new ConflictException("A user with this email already exists.");

        var user = new User
        {
            Name = request.Name,
            Email = email,
            PasswordHash = HashPassword(request.Password),
            Mobile = request.Mobile ?? string.Empty
        };

        await _userRepository.AddAsync(user);
        await _userRepository.SaveChangesAsync();

        return new UserResponseDto
        {
            UserId = user.UserId,
            Name = user.Name,
            Email = user.Email,
            Mobile = user.Mobile
        };
    }

    public async Task<bool> LoginAsync(LoginRequestDto request)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var passwordHash = HashPassword(request.Password);

        return await _userRepository.Query().AnyAsync(x =>
            x.Email == email &&
            x.PasswordHash == passwordHash);
    }

    private static string HashPassword(string password)
    {
        using var sha256 = SHA256.Create();

        var bytes = Encoding.UTF8.GetBytes(password);
        var hash = sha256.ComputeHash(bytes);

        return Convert.ToHexString(hash);
    }
}