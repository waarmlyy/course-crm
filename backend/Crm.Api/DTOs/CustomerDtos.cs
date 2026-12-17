using System.ComponentModel.DataAnnotations;
using Crm.Api.Enums;

namespace Crm.Api.DTOs;

public class CustomerRequest
{
    [Required, MaxLength(150)]
    public string Name { get; set; } = "";

    [EmailAddress, MaxLength(254)]
    public string? Email { get; set; }

    [MaxLength(40)]
    public string? Phone { get; set; }

    [MaxLength(150)]
    public string? Company { get; set; }

    [MaxLength(2000)]
    public string? Description { get; set; }

    [EnumDataType(typeof(CustomerStatus))]
    public CustomerStatus Status { get; set; } = CustomerStatus.New;

    [Range(1, int.MaxValue)]
    public int? ManagerId { get; set; }
}

public record CustomerDto(int Id, string Name, string? Email, string? Phone,
    string? Company, string? Description, CustomerStatus Status, DateTime CreatedAt,
    int ManagerId, string ManagerName);
