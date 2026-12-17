using System.Text;
using System.Text.Json.Serialization;
using Crm.Api.Data;
using Crm.Api.Enums;
using Crm.Api.Models;
using Crm.Api.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Npgsql;

var builder = WebApplication.CreateBuilder(args);
var config = builder.Configuration;
var connection = config.GetConnectionString("DefaultConnection");
var secret = config["Jwt:Key"];
if (string.IsNullOrWhiteSpace(connection))
    throw new InvalidOperationException("Не задана ConnectionStrings__DefaultConnection.");
if (string.IsNullOrWhiteSpace(secret) || secret.StartsWith("CHANGE_ME") || Encoding.UTF8.GetByteCount(secret) < 32)
    throw new InvalidOperationException("Укажите случайный Jwt__Key не короче 32 байт.");

var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
var services = builder.Services;
services.AddSingleton(key);
services.AddDbContext<CrmDbContext>(options => options.UseNpgsql(connection));
services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
services.AddScoped<CurrentUser>();
services.AddScoped<AuthService>();
services.AddScoped<UserService>();
services.AddScoped<CustomerService>();
services.AddScoped<TaskService>();
services.AddScoped<InteractionService>();
services.AddScoped<StatisticsService>();

services.AddControllers().AddJsonOptions(options =>
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false)));
services.AddCors(options => options.AddDefaultPolicy(policy => policy
    .WithOrigins("http://localhost:5173", "http://127.0.0.1:5173")
    .AllowAnyHeader().AllowAnyMethod()));

services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
{
    options.MapInboundClaims = false;
    options.IncludeErrorDetails = false;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer = AuthService.Issuer,
        ValidateAudience = true,
        ValidAudience = AuthService.Audience,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = key,
        ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
        RoleClaimType = "Role"
    };

    // Проверяем аккаунт и после входа: заблокированный менеджер теряет доступ сразу.
    options.Events = new JwtBearerEvents
    {
        OnTokenValidated = async context =>
        {
            var claims = context.Principal!;
            var scope = context.HttpContext.RequestServices;
            var db = scope.GetRequiredService<CrmDbContext>();
            int.TryParse(claims.FindFirst("UserId")?.Value, out var id);
            var user = await db.Users.Where(u => u.Id == id && u.IsActive)
                .Select(u => new { u.Email, u.Role }).SingleOrDefaultAsync();
            if (user == null || user.Email != claims.FindFirst("Email")?.Value ||
                user.Role.ToString() != claims.FindFirst("Role")?.Value)
            {
                context.Fail("Аккаунт недоступен.");
                return;
            }

            var current = scope.GetRequiredService<CurrentUser>();
            current.Id = id;
            current.IsAdmin = user.Role == UserRole.Admin;
        }
    };
});
services.AddAuthorization();

services.AddEndpointsApiExplorer();
services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Вставьте token из ответа POST /api/auth/login без префикса Bearer."
    });
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        [new OpenApiSecurityScheme
        {
            Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
        }] = Array.Empty<string>()
    });
});

var app = builder.Build();
await DatabaseSetup.InitializeAsync(app.Services, config);
app.UseSwagger();
app.UseSwaggerUI();
app.UseCors();
app.Use(async (context, next) =>
{
    try
    {
        await next(context);
    }
    catch (ApiException ex)
    {
        context.Response.StatusCode = ex.StatusCode;
        await context.Response.WriteAsJsonAsync(new { message = ex.Message });
    }
    catch (DbUpdateConcurrencyException)
    {
        context.Response.StatusCode = 409;
        await context.Response.WriteAsJsonAsync(new { message = "Запись изменилась. Обновите страницу." });
    }
    catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
    {
        context.Response.StatusCode = 409;
        await context.Response.WriteAsJsonAsync(new { message = "Эта почта уже занята." });
    }
    catch (Exception ex) when (!context.Response.HasStarted)
    {
        app.Logger.LogError(ex, "Ошибка при обработке HTTP-запроса");
        context.Response.StatusCode = 500;
        await context.Response.WriteAsJsonAsync(new { message = "Внутренняя ошибка сервера." });
    }
});

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
