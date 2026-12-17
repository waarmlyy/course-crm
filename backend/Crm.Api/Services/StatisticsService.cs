using Crm.Api.Data;
using Crm.Api.DTOs;
using Crm.Api.Enums;
using Microsoft.EntityFrameworkCore;
using TaskStatus = Crm.Api.Enums.TaskStatus;

namespace Crm.Api.Services;

public class StatisticsService(CrmDbContext db, CurrentUser current, CustomerService customers, TaskService tasks)
{
    public async Task<StatisticsDto> GetAsync()
    {
        var clients = customers.Visible();
        var work = tasks.Visible();
        var active = work.Where(t => t.Status != TaskStatus.Completed);
        var now = DateTime.UtcNow;
        var contacts = db.Interactions.AsQueryable();
        if (!current.IsAdmin)
            contacts = contacts.Where(i => i.CreatedByUserId == current.Id && i.Customer.ManagerId == current.Id);

        var stats = new StatisticsDto
        {
            TotalCustomers = await clients.CountAsync(),
            NewCustomers = await clients.CountAsync(c => c.Status == CustomerStatus.New),
            ActiveTasks = await active.CountAsync(),
            CompletedTasks = await work.CountAsync(t => t.Status == TaskStatus.Completed),
            OverdueTasks = await active.CountAsync(t => t.Deadline < now),
            TotalInteractions = await contacts.CountAsync()
        };

        if (current.IsAdmin)
        {
            var managers = db.Users.Where(u => u.Role == UserRole.Manager);
            stats.ActiveManagers = await managers.CountAsync(u => u.IsActive);
            stats.Managers = await managers.OrderBy(u => u.Name)
                .Select(u => new ManagerStats(u.Id, u.Name,
                    db.Customers.Count(c => c.ManagerId == u.Id),
                    db.Tasks.Count(t => t.AssignedToUserId == u.Id)))
                .ToListAsync();
        }

        return stats;
    }
}
