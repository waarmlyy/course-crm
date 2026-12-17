namespace Crm.Api.Services;

// Экземпляр создаётся заново для каждого HTTP-запроса и заполняется после проверки JWT.
public class CurrentUser
{
    public int Id { get; set; }
    public bool IsAdmin { get; set; }
}
