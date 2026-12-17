using Crm.Api.Data;
using Crm.Api.DTOs;
using Crm.Api.Enums;
using Crm.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Crm.Api.Services;

public class UserService(CrmDbContext db, CurrentUser current, IPasswordHasher<User> hasher)
{
    public Task<List<UserDto>> ListAsync()
    {
        return db.Users.Where(u => u.Role == UserRole.Manager).OrderBy(u => u.Name)
            .Select(u => new UserDto(u.Id, u.Name, u.Email, u.Role, u.CreatedAt, u.IsActive))
            .ToListAsync();
    }

    public async Task<UserDto> CreateAsync(ManagerRequest input)
    {
        if (string.IsNullOrWhiteSpace(input.Password))
            throw new ApiException(400, "При создании менеджера нужен пароль.");

        var manager = new User { Role = UserRole.Manager };
        db.Users.Add(manager);
        return await SaveAsync(manager, input);
    }

    public async Task<UserDto> UpdateAsync(int id, ManagerRequest input)
    {
        var manager = await db.Users.SingleOrDefaultAsync(u => u.Id == id && u.Role == UserRole.Manager);
        if (manager == null)
            throw new ApiException(404, "Менеджер не найден.");

        return await SaveAsync(manager, input);
    }

    private async Task<UserDto> SaveAsync(User manager, ManagerRequest input)
    {
        manager.Name = input.Name.Trim();
        manager.Email = input.Email.Trim().ToLowerInvariant();
        manager.IsActive = input.IsActive;
        if (input.Password != null)
        {
            if (string.IsNullOrWhiteSpace(input.Password))
                throw new ApiException(400, "Пароль не может состоять только из пробелов.");

            manager.PasswordHash = hasher.HashPassword(manager, input.Password);
        }

        // Уникальность почты гарантирует индекс БД. Обработку конфликта см. в Program.cs.
        await db.SaveChangesAsync();
        return new UserDto(manager.Id, manager.Name, manager.Email, manager.Role,
            manager.CreatedAt, manager.IsActive);
    }

    // Единое правило назначения для клиентов и задач.
    public async Task<int> ResolveManagerIdAsync(int? requestedId, int? previousId = null)
    {
        if (!current.IsAdmin)
        {
            if (requestedId != null && requestedId != current.Id)
                throw new ApiException(403, "Назначать других менеджеров может только администратор.");
            return current.Id;
        }

        // Не мешаем править старую запись, если её менеджер уже деактивирован.
        if (previousId != null && (requestedId == null || requestedId == previousId))
            return previousId.Value;

        if (requestedId == null || !await db.Users.AnyAsync(u =>
            u.Id == requestedId && u.Role == UserRole.Manager && u.IsActive))
            throw new ApiException(400, "Выберите активного менеджера.");

        return requestedId.Value;
    }
}
