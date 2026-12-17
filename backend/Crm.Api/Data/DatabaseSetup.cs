using System.ComponentModel.DataAnnotations;
using Crm.Api.Enums;
using Crm.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Crm.Api.Data;

public static class DatabaseSetup
{
    // Вызывается один раз при старте приложения. Публичной регистрации нет.
    public static async Task InitializeAsync(IServiceProvider services, IConfiguration config)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<CrmDbContext>();
        await db.Database.MigrateAsync();
        if (await db.Users.AnyAsync(u => u.Role == UserRole.Admin))
            return;

        string? email = config["SeedAdmin:Email"]?.Trim().ToLowerInvariant();
        string? password = config["SeedAdmin:Password"];
        string? name = config["SeedAdmin:Name"]?.Trim();
        if (string.IsNullOrWhiteSpace(name))
            name = "Администратор";

        if (name.Length > 100 || string.IsNullOrWhiteSpace(email) || email.Length > 254 ||
            !new EmailAddressAttribute().IsValid(email) || string.IsNullOrWhiteSpace(password) ||
            password.StartsWith("CHANGE_ME") || password.Length < 12 || password.Length > 128)
        {
            throw new InvalidOperationException(
                "Укажите SeedAdmin__Email и SeedAdmin__Password (12–128 символов) для первого запуска.");
        }

        var admin = new User { Name = name, Email = email, Role = UserRole.Admin };
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();
        admin.PasswordHash = hasher.HashPassword(admin, password);
        db.Users.Add(admin);
        await db.SaveChangesAsync();
    }
}
