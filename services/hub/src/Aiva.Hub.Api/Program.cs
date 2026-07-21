using Aiva.Hub.Api;
using Aiva.Hub.Application;
using Aiva.Hub.Domain;
using Aiva.Hub.Infrastructure;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls(Environment.GetEnvironmentVariable("AIVA_HUB_URL") ?? "http://127.0.0.1:5070");
var configuredPath = Environment.GetEnvironmentVariable("AIVA_DATABASE_PATH") ?? builder.Configuration["Aiva:DatabasePath"] ?? "../../../../data/aiva.db";
var databasePath = Path.GetFullPath(configuredPath, builder.Environment.ContentRootPath);
Directory.CreateDirectory(Path.GetDirectoryName(databasePath)!);
builder.Services.AddDbContext<AivaDbContext>(o => o.UseSqlite($"Data Source={databasePath}"));
builder.Services.AddScoped<LocalStateService>();
builder.Services.AddScoped<IMemoryService>(sp => sp.GetRequiredService<LocalStateService>());
builder.Services.AddScoped<IEmotionService>(sp => sp.GetRequiredService<LocalStateService>());
builder.Services.AddScoped<IRelationshipStateService>(sp => sp.GetRequiredService<LocalStateService>());
builder.Services.AddScoped<IDeviceService>(sp => sp.GetRequiredService<LocalStateService>());
builder.Services.AddScoped<IContextModeService>(sp => sp.GetRequiredService<LocalStateService>());
builder.Services.AddHttpClient<IAgentService, AgentHttpService>(client => client.BaseAddress = new(Environment.GetEnvironmentVariable("AIVA_AGENT_URL") ?? builder.Configuration["Aiva:AgentUrl"] ?? "http://127.0.0.1:5080"));
builder.Services.AddSignalR();
builder.Services.AddOpenApi();
builder.Services.AddCors(o => o.AddDefaultPolicy(p => p.WithOrigins("http://localhost:1420", "http://127.0.0.1:1420").AllowAnyHeader().AllowAnyMethod().AllowCredentials()));

var app = builder.Build();
app.UseCors();
app.MapOpenApi();
app.MapGet("/health", () => Results.Ok(new { status = "healthy", service = "hub" }));
app.MapGet("/api/status", () => Results.Ok(new { status = "ready", agent = "configured", voice = "mock", realtimeEvents = RealtimeEvents.Names }));

app.MapPost("/api/chat", async (ChatInput input, IAgentService agent, AivaDbContext db, CancellationToken ct) =>
{
    if (string.IsNullOrWhiteSpace(input.Message)) return Results.ValidationProblem(new Dictionary<string, string[]> { ["message"] = ["Message is required."] });
    var conversation = input.ConversationId is { } id ? await db.Conversations.FindAsync([id], ct) : null;
    conversation ??= new Conversation();
    if (conversation.CreatedAt == conversation.UpdatedAt) db.Conversations.Add(conversation);
    db.ConversationMessages.Add(new ConversationMessage { ConversationId = conversation.Id, Role = "user", Content = input.Message });
    try
    {
        var result = await agent.ChatAsync(new(input.Message, conversation.Id, input.ContextMode ?? "home"), ct);
        db.ConversationMessages.Add(new ConversationMessage { ConversationId = conversation.Id, Role = "assistant", Content = result.Content });
        await db.SaveChangesAsync(ct);
        return Results.Ok(result with { ConversationId = conversation.Id });
    }
    catch (HttpRequestException ex)
    {
        return Results.Problem(title: "Agent unavailable", detail: ex.Message, statusCode: StatusCodes.Status503ServiceUnavailable);
    }
});

app.MapGet("/api/conversations", async (AivaDbContext db, CancellationToken ct) => await db.Conversations.AsNoTracking().OrderByDescending(x => x.UpdatedAt).ToListAsync(ct));
app.MapGet("/api/conversations/{id:guid}", async (Guid id, AivaDbContext db, CancellationToken ct) => await db.Conversations.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct) is { } item ? Results.Ok(item) : Results.NotFound());
app.MapGet("/api/conversations/{id:guid}/messages", async (Guid id, AivaDbContext db, CancellationToken ct) => await db.ConversationMessages.AsNoTracking().Where(x => x.ConversationId == id).OrderBy(x => x.CreatedAt).ToListAsync(ct));

var memories = app.MapGroup("/api/memories");
memories.MapGet("/", async (AivaDbContext db, CancellationToken ct) => await db.Memories.AsNoTracking().Where(x => x.SupersededById == null).ToListAsync(ct));
memories.MapGet("/{id:guid}", async (Guid id, AivaDbContext db, CancellationToken ct) => await db.Memories.FindAsync([id], ct) is { } item ? Results.Ok(item) : Results.NotFound());
memories.MapPost("/", async (MemoryRecord item, AivaDbContext db, CancellationToken ct) => { item.Id = Guid.NewGuid(); item.CreatedAt = item.UpdatedAt = DateTimeOffset.UtcNow; db.Memories.Add(item); await db.SaveChangesAsync(ct); return Results.Created($"/api/memories/{item.Id}", item); });
memories.MapPut("/{id:guid}", async (Guid id, MemoryRecord input, AivaDbContext db, CancellationToken ct) => { var item = await db.Memories.FindAsync([id], ct); if (item is null) return Results.NotFound(); item.Type = input.Type; item.Subject = input.Subject; item.Key = input.Key; item.Value = input.Value; item.Summary = input.Summary; item.Confidence = Math.Clamp(input.Confidence, 0, 1); item.Importance = Math.Clamp(input.Importance, 0, 1); item.UpdatedAt = DateTimeOffset.UtcNow; await db.SaveChangesAsync(ct); return Results.Ok(item); });
memories.MapDelete("/{id:guid}", async (Guid id, AivaDbContext db, CancellationToken ct) => { var item = await db.Memories.FindAsync([id], ct); if (item is null) return Results.NotFound(); db.Remove(item); await db.SaveChangesAsync(ct); return Results.NoContent(); });

app.MapGet("/api/emotion", async (IEmotionService service, CancellationToken ct) => await service.GetAsync(ct));
app.MapGet("/api/emotion/events", async (AivaDbContext db, CancellationToken ct) => await db.EmotionEvents.AsNoTracking().OrderByDescending(x => x.CreatedAt).ToListAsync(ct));
app.MapGet("/api/relationship", async (IRelationshipStateService service, CancellationToken ct) => await service.GetAsync(ct));

app.MapGet("/api/devices", async (AivaDbContext db, CancellationToken ct) => await db.Devices.AsNoTracking().ToListAsync(ct));
app.MapPost("/api/devices/register", async (Device input, AivaDbContext db, CancellationToken ct) => { input.Id = Guid.NewGuid(); input.Trusted = false; input.LastSeenAt = DateTimeOffset.UtcNow; db.Devices.Add(input); await db.SaveChangesAsync(ct); return Results.Created($"/api/devices/{input.Id}", input); });
app.MapGet("/api/devices/{id:guid}", async (Guid id, AivaDbContext db, CancellationToken ct) => await db.Devices.FindAsync([id], ct) is { } item ? Results.Ok(item) : Results.NotFound());

var reminders = app.MapGroup("/api/reminders");
reminders.MapGet("/", async (AivaDbContext db, CancellationToken ct) => await db.Reminders.AsNoTracking().OrderBy(x => x.DueAt).ToListAsync(ct));
reminders.MapPost("/", async (Reminder item, AivaDbContext db, CancellationToken ct) => { item.Id = Guid.NewGuid(); db.Reminders.Add(item); await db.SaveChangesAsync(ct); return Results.Created($"/api/reminders/{item.Id}", item); });
reminders.MapPut("/{id:guid}", async (Guid id, Reminder input, AivaDbContext db, CancellationToken ct) => { var item = await db.Reminders.FindAsync([id], ct); if (item is null) return Results.NotFound(); item.Title = input.Title; item.Message = input.Message; item.DueAt = input.DueAt; item.Timezone = input.Timezone; item.Status = input.Status; item.UpdatedAt = DateTimeOffset.UtcNow; await db.SaveChangesAsync(ct); return Results.Ok(item); });
reminders.MapDelete("/{id:guid}", async (Guid id, AivaDbContext db, CancellationToken ct) => { var item = await db.Reminders.FindAsync([id], ct); if (item is null) return Results.NotFound(); db.Remove(item); await db.SaveChangesAsync(ct); return Results.NoContent(); });

app.MapGet("/api/context-mode", async (IContextModeService service, CancellationToken ct) => await service.GetAsync(ct));
app.MapPut("/api/context-mode", async (ContextMode input, AivaDbContext db, CancellationToken ct) => { var item = await db.ContextModes.FirstOrDefaultAsync(ct); if (item is null) { item = input; item.Id = Guid.NewGuid(); db.ContextModes.Add(item); } else { item.Mode = input.Mode; item.DeviceId = input.DeviceId; item.Timezone = input.Timezone; item.NotificationPolicy = input.NotificationPolicy; item.AllowedToolGroupsJson = input.AllowedToolGroupsJson; item.UpdatedAt = DateTimeOffset.UtcNow; } await db.SaveChangesAsync(ct); return Results.Ok(item); });
app.MapHub<RealtimeHub>("/hubs/aiva");

using (var scope = app.Services.CreateScope()) await scope.ServiceProvider.GetRequiredService<AivaDbContext>().Database.EnsureCreatedAsync();
await app.RunAsync();

public partial class Program { }
public sealed record ChatInput(string Message, Guid? ConversationId = null, string? ContextMode = "home");

