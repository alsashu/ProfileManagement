namespace UMS.Application.DTOs;

public record LoginRequest(string Username, string Password);
public record LoginResponse(string Token, UserInfoDto User);

public record UserInfoDto(int Id, string Username, string Email, string UserType);

public record RegisterRequest(
    string Username,
    string Email,
    string UserIdentifier,
    string Password,
    string UserType = "Admin");

public record ForgotPasswordRequest(string Email);
public record ResetPasswordRequest(string Token, string NewPassword);
