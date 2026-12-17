using System.ComponentModel.DataAnnotations;
using Crm.Api.Enums;

namespace Crm.Api.DTOs;

public class InteractionRequest
{
    [Required, EnumDataType(typeof(InteractionType))]
    public InteractionType? Type { get; set; }

    [Required, MaxLength(2000)]
    public string Description { get; set; } = "";
}

public record InteractionDto(int Id, InteractionType Type, string Description,
    DateTime CreatedAt, int CustomerId, int CreatedByUserId, string CreatedByName);
