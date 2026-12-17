using Crm.Api.Enums;

namespace Crm.Api.Models;

public class Interaction
{
    public int Id { get; set; }
    public InteractionType Type { get; set; }
    public string Description { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;
    public int CreatedByUserId { get; set; }
    public User CreatedByUser { get; set; } = null!;
}
