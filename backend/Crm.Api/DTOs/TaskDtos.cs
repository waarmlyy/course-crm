using System.ComponentModel.DataAnnotations;
using Crm.Api.Enums;
using TaskStatus = Crm.Api.Enums.TaskStatus;

namespace Crm.Api.DTOs;

public class TaskRequest
{
    [Required, MaxLength(200)]
    public string Title { get; set; } = "";

    [MaxLength(2000)]
    public string? Description { get; set; }

    [Required]
    public DateTimeOffset? Deadline { get; set; }

    [EnumDataType(typeof(TaskStatus))]
    public TaskStatus Status { get; set; } = TaskStatus.New;

    [EnumDataType(typeof(TaskPriority))]
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;

    [Range(1, int.MaxValue)]
    public int CustomerId { get; set; }

    [Range(1, int.MaxValue)]
    public int? AssignedToUserId { get; set; }
}

public record TaskDto(int Id, string Title, string? Description, DateTime Deadline,
    TaskStatus Status, TaskPriority Priority, int CustomerId, string? CustomerName,
    int AssignedToUserId, string AssignedToUserName, DateTime CreatedAt, DateTime? CompletedAt);
