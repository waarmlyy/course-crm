using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Crm.Api.Data;
using Crm.Api.DTOs;
using Crm.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace Crm.Api.Services;

public class AuthService(CrmDbContext db, CurrentUser current,
    IPasswordHasher<User> hasher, SymmetricSecurityKey key)
{
    public const string Issuer = "Crm.Api";
    public const string Audience = "Crm.Web";

    public async Task<LoginResponse> LoginAsync(LoginRequest input)
    {
        var email = input.Email.Trim().ToLowerInvariant();
        var user = await db.Users.SingleOrDefaultAsync(u => u.Email == email);
        if (user == null || !user.IsActive ||
            hasher.VerifyHashedPassword(user, user.PasswordHash, input.Password) == PasswordVerificationResult.Failed)
        {
            throw new ApiException(401, "Неверная почта или пароль либо аккаунт отключён.");
        }

        // JWT подписан, но не зашифрован. Пароль и его хеш сюда не входят.
        Claim[] claims =
        [
            new Claim("UserId", user.Id.ToString()),
            new Claim("Email", user.Email),
            new Claim("Role", user.Role.ToString())
        ];
        var token = new JwtSecurityToken(
            issuer: Issuer,
            audience: Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddHours(2),
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));
        var tokenText = new JwtSecurityTokenHandler().WriteToken(token);

        var dto = new UserDto(user.Id, user.Name, user.Email, user.Role, user.CreatedAt, user.IsActive);
        return new LoginResponse(tokenText, dto);
    }

    public Task<UserDto> GetMeAsync()
    {
        return db.Users.Where(u => u.Id == current.Id)
            .Select(u => new UserDto(u.Id, u.Name, u.Email, u.Role, u.CreatedAt, u.IsActive))
            .SingleAsync();
    }
}
