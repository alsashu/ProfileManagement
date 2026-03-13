using System.Security.Cryptography;
using UMS.Application.DTOs;
using UMS.Application.Interfaces;
using UMS.Domain.Entities;

namespace UMS.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly ITokenService _tokenService;

    public AuthService(IUserRepository userRepository, ITokenService tokenService)
    {
        _userRepository = userRepository;
        _tokenService = tokenService;
    }

    public async Task<LoginResponse?> LoginAsync(LoginRequest request)
    {
        var username = request.Username?.Trim() ?? "";
        var password = request.Password ?? "";
        if (string.IsNullOrEmpty(username)) return null;

        var user = await _userRepository.GetByUsernameAsync(username);
        if (user == null) return null;

        if (!BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
            return null;

        if (user.Status != "Active")
            return null;

        var token = _tokenService.GenerateToken(user);
        return new LoginResponse(token, new UserInfoDto(user.Id, user.Username, user.Email, user.UserType));
    }

    public async Task<User?> RegisterAsync(RegisterRequest request)
    {
        if (await _userRepository.GetByUsernameAsync(request.Username) != null)
            throw new InvalidOperationException("Username already exists");

        if (await _userRepository.GetByEmailAsync(request.Email) != null)
            throw new InvalidOperationException("Email already exists");

        var user = new User
        {
            Username = request.Username,
            Email = request.Email,
            UserIdentifier = request.UserIdentifier,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password, 12),
            Status = "Active",
            UserType = request.UserType
        };

        return await _userRepository.AddAsync(user);
    }

    public async Task<bool> ForgotPasswordAsync(string email)
    {
        var user = await _userRepository.GetByEmailAsync(email);
        if (user == null) return false;

        var token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
        user.ResetToken = token;
        user.ResetTokenExpires = DateTime.UtcNow.AddHours(1);
        await _userRepository.UpdateAsync(user);
        return true;
    }

    public async Task<bool> ResetPasswordAsync(string token, string newPassword)
    {
        var user = await _userRepository.GetByResetTokenAsync(token);
        if (user == null || user.ResetTokenExpires < DateTime.UtcNow)
            return false;

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword, 12);
        user.ResetToken = null;
        user.ResetTokenExpires = null;
        await _userRepository.UpdateAsync(user);
        return true;
    }
}
