using System.ComponentModel.DataAnnotations;
using Crm.Api.Enums;

namespace Crm.Api.DTOs;

public class LoginRequest
{
    [Required, EmailAddress, MaxLength(254)]
    public string Email { get; set; } = "";

    [Required, MaxLength(128)]
    public string Password { get; set; } = "";
}

public class ManagerRequest
{
    [Required, MaxLength(100)]
    public string Name { get; set; } = "";

    [Required, EmailAddress, MaxLength(254)]
    public string Email { get; set; } = "";

    // При изменении менеджера можно не передавать пароль.
    [StringLength(128, MinimumLength = 8)]
    public string? Password { get; set; }

    public bool IsActive { get; set; } = true;
}

public record UserDto(int Id, string Name, string Email, UserRole Role, DateTime CreatedAt, bool IsActive);
public record LoginResponse(string Token, UserDto User);
