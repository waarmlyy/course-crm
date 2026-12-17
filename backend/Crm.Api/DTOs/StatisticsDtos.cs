namespace Crm.Api.DTOs;

public record ManagerStats(int Id, string Name, int CustomerCount, int TaskCount);

public class StatisticsDto
{
    public int TotalCustomers { get; set; }
    public int NewCustomers { get; set; }
    public int ActiveTasks { get; set; }
    public int CompletedTasks { get; set; }
    public int OverdueTasks { get; set; }
    public int TotalInteractions { get; set; }
    public int? ActiveManagers { get; set; }
    public List<ManagerStats> Managers { get; set; } = [];
}
