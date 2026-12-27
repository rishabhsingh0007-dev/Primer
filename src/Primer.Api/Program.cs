using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using Primer.Api.Errors;
using Primer.Api.Startup;
using Primer.Application.Activity;
using Primer.Application.Auth;
using Primer.Application.Cohorts;
using Primer.Application.Common;
using Primer.Application.Notes;
using Primer.Application.Questions;
using Primer.Application.Reports;
using Primer.Infrastructure.Auth;
using Primer.Infrastructure.Drafts;
using Primer.Infrastructure.Persistence;
using Primer.Application.Drafts;

var builder = WebApplication.CreateBuilder(args);
builder.Configuration.AddJsonFile("appsettings.Development.local.json", optional: true, reloadOnChange: true);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddExceptionHandler<ApiExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddDbContext<PrimerDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Primer")));

builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection("Jwt"));
var jwt = builder.Configuration.GetSection("Jwt").Get<JwtOptions>() ?? new JwtOptions();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidateLifetime = true,
            ValidIssuer = jwt.Issuer,
            ValidAudience = jwt.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key))
        };
        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = async context =>
            {
                var users = context.HttpContext.RequestServices.GetRequiredService<IUserRepository>();
                var idValue = context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier);
                if (!Guid.TryParse(idValue, out var userId))
                {
                    context.Fail("This account is not valid.");
                    return;
                }

                var user = await users.FindByIdAsync(userId, context.HttpContext.RequestAborted);
                if (user is null || user.IsDisabled)
                    context.Fail("This account is disabled.");
            }
        };
    });
builder.Services.AddAuthorization();

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ICohortService, CohortService>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ICohortRepository, CohortRepository>();
builder.Services.AddScoped<INoteService, NoteService>();
builder.Services.AddScoped<INoteRepository, NoteRepository>();
builder.Services.AddScoped<IQuestionService, QuestionService>();
builder.Services.AddScoped<ICohortReportService, CohortReportService>();
builder.Services.AddScoped<IQuestionRepository, QuestionRepository>();
builder.Services.AddScoped<IActivityLog, ActivityLog>();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy => policy.AllowAnyHeader().AllowAnyMethod().WithOrigins("http://localhost:5173"));
});
builder.Services.AddHttpClient("ai", client => client.Timeout = TimeSpan.FromMinutes(2));
builder.Services.AddSingleton<IAiDraftSource>(services =>
{
    var config = services.GetRequiredService<IConfiguration>();
    var http = services.GetRequiredService<IHttpClientFactory>().CreateClient("ai");
    var provider = config["Ai:Provider"] ?? "Notes";
    return provider.Trim().ToLowerInvariant() switch
    {
        "groq" when !string.IsNullOrWhiteSpace(config["Ai:GroqApiKey"]) =>
            new GroqDraftSource(http, config["Ai:GroqApiKey"]!, config["Ai:GroqModel"] ?? "llama-3.1-8b-instant"),
        "gemini" when !string.IsNullOrWhiteSpace(config["Ai:GeminiApiKey"]) =>
            new GeminiDraftSource(http, config["Ai:GeminiApiKey"]!, config["Ai:GeminiModel"] ?? "gemini-2.0-flash"),
        "ollama" =>
            new OllamaDraftSource(http, config["Ai:OllamaBaseUrl"] ?? "http://localhost:11434", config["Ai:OllamaModel"] ?? "llama3.2"),
        "null" => new NullDraftSource(),
        _ => new NotesDraftSource()
    };
});
builder.Services.AddSingleton<IPasswordHasher, IdentityPasswordHasher>();
builder.Services.AddSingleton<ITokenIssuer, JwtTokenIssuer>();
builder.Services.AddSingleton<IClock, SystemClock>();

var app = builder.Build();

app.UseExceptionHandler();
app.UseCors();
app.MapOpenApi();
app.MapScalarApiReference();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

await DatabaseStartup.PrepareAsync(app);
app.Run();

public partial class Program;
