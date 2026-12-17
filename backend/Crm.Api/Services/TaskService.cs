using Crm.Api.Data;
using Crm.Api.DTOs;
using Crm.Api.Enums;
using Crm.Api.Models;
using Microsoft.EntityFrameworkCore;
using TaskStatus = Crm.Api.Enums.TaskStatus;

namespace Crm.Api.Services;

public class TaskService(CrmDbContext db, CurrentUser current, UserService users, CustomerService customers)
{
    public IQueryable<CrmTask> Visible()
    {
        if (current.IsAdmin)
            return db.Tasks;
        return db.Tasks.Where(t => t.AssignedToUserId == current.Id);
    }

    private IQueryable<TaskDto> ToDtos(IQueryable<CrmTask> query)
    {
        // Исполнитель может отличаться от владельца клиента. Имя чужого клиента скрыто.
        return query.Select(t => new TaskDto(t.Id, t.Title, t.Description, t.Deadline,
            t.Status, t.Priority, t.CustomerId,
            current.IsAdmin || t.Customer.ManagerId == current.Id ? t.Customer.Name : null,
            t.AssignedToUserId, t.AssignedToUser.Name, t.CreatedAt, t.CompletedAt));
    }

    public Task<List<TaskDto>> ListAsync(TaskStatus? status, TaskPriority? priority, int? customerId)
    {
        var query = Visible();
        if (status != null)
            query = query.Where(t => t.Status == status);
        if (priority != null)
            query = query.Where(t => t.Priority == priority);
        if (customerId != null)
            query = query.Where(t => t.CustomerId == customerId);

        return ToDtos(query.OrderBy(t => t.Deadline).ThenBy(t => t.Id)).ToListAsync();
    }

    public async Task<TaskDto> CreateAsync(TaskRequest input)
    {
        await customers.RequireOpenAsync(input.CustomerId);
        var task = new CrmTask();
        task.AssignedToUserId = await users.ResolveManagerIdAsync(input.AssignedToUserId);
        db.Tasks.Add(task);
        return await SaveAsync(task, input);
    }

    public async Task<TaskDto> UpdateAsync(int id, TaskRequest input)
    {
        var task = await Visible().SingleOrDefaultAsync(t => t.Id == id);
        if (task == null)
            throw new ApiException(404, "Задача не найдена.");

        // Можно закончить порученную задачу. Перенести её можно лишь к доступному клиенту.
        if (task.CustomerId != input.CustomerId)
            await customers.RequireOpenAsync(input.CustomerId);
        task.AssignedToUserId = await users.ResolveManagerIdAsync(input.AssignedToUserId, task.AssignedToUserId);
        return await SaveAsync(task, input);
    }

    private async Task<TaskDto> SaveAsync(CrmTask task, TaskRequest input)
    {
        task.Title = input.Title.Trim();
        task.Description = input.Description?.Trim();
        task.CustomerId = input.CustomerId;
        task.Deadline = input.Deadline!.Value.UtcDateTime;
        task.Status = input.Status;
        task.Priority = input.Priority;

        // Повторное сохранение завершённой задачи не сдвигает дату её выполнения.
        if (task.Status == TaskStatus.Completed)
            task.CompletedAt ??= DateTime.UtcNow;
        else
            task.CompletedAt = null;

        await db.SaveChangesAsync();
        return await ToDtos(Visible().Where(t => t.Id == task.Id)).SingleAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var task = await Visible().SingleOrDefaultAsync(t => t.Id == id);
        if (task == null)
            throw new ApiException(404, "Задача не найдена.");

        db.Tasks.Remove(task);
        await db.SaveChangesAsync();
    }
}
