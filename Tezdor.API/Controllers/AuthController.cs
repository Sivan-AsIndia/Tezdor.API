using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tezdor.API.Data;
using Tezdor.API.DTOs;
using Tezdor.API.Models;
using Tezdor.API.Services;

namespace Tezdor.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class AuthController(AppDbContext db, IEmailService emailService) : ControllerBase
{
    [HttpPost("signup")]
    public async Task<ActionResult<AuthResponse>> SignUp([FromBody] SignUpRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return BadRequest(new AuthResponse(false, "Name is required."));

        if (string.IsNullOrWhiteSpace(request.Email))
            return BadRequest(new AuthResponse(false, "Email is required."));

        if (string.IsNullOrWhiteSpace(request.Password))
            return BadRequest(new AuthResponse(false, "Password is required."));

        if (request.Password.Length < 6)
            return BadRequest(new AuthResponse(false, "Password must be at least 6 characters."));

        var emailExists = await db.Users.AnyAsync(u => u.Email == request.Email);
        if (emailExists)
            return Conflict(new AuthResponse(false, "An account with this email already exists."));

        var user = new User
        {
            Name = request.Name,
            Email = request.Email,
            Password = request.Password
        };

        db.Users.Add(user);
        await db.SaveChangesAsync();

        // Send welcome email (fire-and-forget, do not block the response)
        _ = emailService.SendWelcomeEmailAsync(user.Email, user.Name);

        return Ok(new AuthResponse(
            true,
            "Registration successful! A welcome email has been sent.",
            new UserInfo(user.Id, user.Name, user.Email)
        ));
    }

    [HttpPost("signin")]
    public async Task<ActionResult<AuthResponse>> SignIn([FromBody] SignInRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
            return BadRequest(new AuthResponse(false, "Email and Password are required."));

        var user = await db.Users.FirstOrDefaultAsync(u => u.Email == request.Email);

        if (user is null || user.Password != request.Password)
            return Unauthorized(new AuthResponse(false, "Invalid email or password."));

        // Generate a simple token for session management
        var token = Guid.NewGuid().ToString("N");
        user.Token = token;
        user.RememberMe = request.RememberMe;
        await db.SaveChangesAsync();

        return Ok(new AuthResponse(
            true,
            "Login successful!",
            new UserInfo(user.Id, user.Name, user.Email),
            token,
            request.RememberMe
        ));
    }

    [HttpPost("change-password")]
    public async Task<ActionResult<AuthResponse>> ChangePassword([FromBody] ChangePasswordRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Email))
            return BadRequest(new AuthResponse(false, "Email is required."));

        if (string.IsNullOrWhiteSpace(request.CurrentPassword))
            return BadRequest(new AuthResponse(false, "Current password is required."));

        if (string.IsNullOrWhiteSpace(request.NewPassword))
            return BadRequest(new AuthResponse(false, "New password is required."));

        if (request.NewPassword.Length < 6)
            return BadRequest(new AuthResponse(false, "New password must be at least 6 characters."));

        if (request.CurrentPassword == request.NewPassword)
            return BadRequest(new AuthResponse(false, "New password must be different from the current password."));

        var user = await db.Users.FirstOrDefaultAsync(u => u.Email == request.Email);

        if (user is null)
            return NotFound(new AuthResponse(false, "User not found."));

        if (user.Password != request.CurrentPassword)
            return Unauthorized(new AuthResponse(false, "Current password is incorrect."));

        user.Password = request.NewPassword;
        await db.SaveChangesAsync();

        return Ok(new AuthResponse(true, "Password changed successfully!"));
    }

    [HttpGet("validate-token")]
    public async Task<ActionResult<AuthResponse>> ValidateToken([FromQuery] string token)
    {
        if (string.IsNullOrWhiteSpace(token))
            return BadRequest(new AuthResponse(false, "Token is required."));

        var user = await db.Users.FirstOrDefaultAsync(u => u.Token == token);

        if (user is null)
            return Unauthorized(new AuthResponse(false, "Invalid or expired token."));

        return Ok(new AuthResponse(
            true,
            "Token is valid.",
            new UserInfo(user.Id, user.Name, user.Email),
            token,
            user.RememberMe
        ));
    }

    [HttpPost("logout")]
    public async Task<ActionResult<AuthResponse>> Logout([FromQuery] string token)
    {
        if (string.IsNullOrWhiteSpace(token))
            return BadRequest(new AuthResponse(false, "Token is required."));

        var user = await db.Users.FirstOrDefaultAsync(u => u.Token == token);

        if (user is not null)
        {
            user.Token = null;
            user.RememberMe = false;
            await db.SaveChangesAsync();
        }

        return Ok(new AuthResponse(true, "Logged out successfully."));
    }
}
