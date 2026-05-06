namespace Tezdor.API.DTOs;

public sealed record SignUpRequest(string Name, string Email, string Password);
public sealed record SignInRequest(string Email, string Password, bool RememberMe = false);
public sealed record ChangePasswordRequest(string Email, string CurrentPassword, string NewPassword);

public sealed record AuthResponse(
    bool Success,
    string Message,
    UserInfo? User = null,
    string? Token = null,
    bool RememberMe = false
);

public sealed record UserInfo(int Id, string Name, string Email);
