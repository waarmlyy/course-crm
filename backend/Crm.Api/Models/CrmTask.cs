using Crm.Api.Enums;
// У .NET уже есть свой TaskStatus. Нам нужен статус задачи из CRM.
using TaskStatus = Crm.Api.Enums.TaskStatus;

namespace Crm.Api.Models;

public class CrmTask
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string? Description { get; set; }
    public DateTime Deadline { get; set; }
    public TaskStatus Status { get; set; } = TaskStatus.New;
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }

    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;
    public int AssignedToUserId { get; set; }
    public User AssignedToUser { get; set; } = null!;
}
