using Aiva.Hub.Application;
using Aiva.Hub.Domain;
using Microsoft.EntityFrameworkCore;

namespace Aiva.Hub.Infrastructure;

public sealed class LocalStateService(AivaDbContext db) : IMemoryService, IEmotionService, IRelationshipStateService, IDeviceService, IContextModeService
{
    public IQueryable<MemoryRecord> Query() => db.Memories.AsNoTracking();
    IQueryable<Device> IDeviceService.Query() => db.Devices.AsNoTracking();
    async Task<EmotionState> IEmotionService.GetAsync(CancellationToken ct) =>
        await db.EmotionStates.AsNoTracking().FirstOrDefaultAsync(ct) ?? new();

    async Task<RelationshipState> IRelationshipStateService.GetAsync(CancellationToken ct) =>
        await db.RelationshipStates.AsNoTracking().FirstOrDefaultAsync(ct) ?? new();

    async Task<ContextMode> IContextModeService.GetAsync(CancellationToken ct) =>
        await db.ContextModes.AsNoTracking().FirstOrDefaultAsync(ct) ?? new();
}
