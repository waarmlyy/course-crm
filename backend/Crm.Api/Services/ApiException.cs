namespace Crm.Api.Services;

// Сервисы сообщают о понятной клиенту ошибке, Program.cs переводит её в HTTP-ответ.
public class ApiException(int statusCode, string message) : Exception(message)
{
    public int StatusCode { get; } = statusCode;
}
