using Aiva.Hub.Domain;
using Microsoft.EntityFrameworkCore;

namespace Aiva.Hub.Infrastructure;

public sealed class AivaDbContext(DbContextOptions<AivaDbContext> options) : DbContext(options)
{
    public DbSet<Device> Devices => Set<Device>();
    public DbSet<DevicePresence> DevicePresences => Set<DevicePresence>();
    public DbSet<Conversation> Conversations => Set<Conversation>();
    public DbSet<ConversationMessage> ConversationMessages => Set<ConversationMessage>();
    public DbSet<Reminder> Reminders => Set<Reminder>();
    public DbSet<ScheduledAction> ScheduledActions => Set<ScheduledAction>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<MemoryRecord> Memories => Set<MemoryRecord>();
    public DbSet<MemorySource> MemorySources => Set<MemorySource>();
    public DbSet<EmotionState> EmotionStates => Set<EmotionState>();
    public DbSet<EmotionEvent> EmotionEvents => Set<EmotionEvent>();
    public DbSet<RelationshipState> RelationshipStates => Set<RelationshipState>();
    public DbSet<ContextMode> ContextModes => Set<ContextMode>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Conversation>().HasMany(x => x.Messages).WithOne().HasForeignKey(x => x.ConversationId).OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<MemoryRecord>().HasIndex(x => new { x.Subject, x.Key });
        modelBuilder.Entity<EmotionState>().ToTable(t => t.HasCheckConstraint("CK_Emotion_Range", "Calmness BETWEEN 0 AND 1 AND Warmth BETWEEN 0 AND 1 AND Interest BETWEEN 0 AND 1 AND Joy BETWEEN 0 AND 1 AND Concern BETWEEN 0 AND 1 AND Playfulness BETWEEN 0 AND 1 AND Frustration BETWEEN 0 AND 1 AND Energy BETWEEN 0 AND 1"));
    }
}

