using Crm.Api.Enums;

namespace Crm.Api.Models;

public class Customer
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Company { get; set; }
    public string? Description { get; set; }
    public CustomerStatus Status { get; set; } = CustomerStatus.New;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // ManagerId хранится в таблице; Manager позволяет перейти к самой записи.
    public int ManagerId { get; set; }
    public User Manager { get; set; } = null!;
}
