namespace Aiva.Hub.Domain;

public abstract class Entity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
}

public enum ContextModeKind { Work, Home }
public enum PresenceState { Online, Offline, Active, Idle, Away, DoNotDisturb, Sleeping }

public sealed class Device : Entity
{
    public required string Name { get; set; }
    public required string DeviceType { get; set; }
    public required string Platform { get; set; }
    public string CapabilitiesJson { get; set; } = "[]";
    public bool Trusted { get; set; }
    public bool Revoked { get; set; }
    public DateTimeOffset? LastSeenAt { get; set; }
}

public sealed class DevicePresence : Entity { public Guid DeviceId { get; set; } public PresenceState State { get; set; } public DateTimeOffset ObservedAt { get; set; } = DateTimeOffset.UtcNow; }
public sealed class Conversation : Entity { public string? Title { get; set; } public List<ConversationMessage> Messages { get; set; } = []; }
public sealed class ConversationMessage : Entity { public Guid ConversationId { get; set; } public required string Role { get; set; } public required string Content { get; set; } }
public sealed class Reminder : Entity { public required string Title { get; set; } public required string Message { get; set; } public DateTimeOffset DueAt { get; set; } public string Timezone { get; set; } = "Africa/Johannesburg"; public string? Recurrence { get; set; } public string Priority { get; set; } = "normal"; public string Status { get; set; } = "pending"; public bool RequiresAcknowledgement { get; set; } public DateTimeOffset? TriggeredAt { get; set; } public DateTimeOffset? AcknowledgedAt { get; set; } }
public sealed class ScheduledAction : Entity { public required string ActionType { get; set; } public DateTimeOffset DueAt { get; set; } public string Status { get; set; } = "pending"; }
public sealed class Notification : Entity { public required string Title { get; set; } public required string Body { get; set; } public DateTimeOffset? AcknowledgedAt { get; set; } }
public sealed class MemoryRecord : Entity { public required string Type { get; set; } public required string Subject { get; set; } public required string Key { get; set; } public required string Value { get; set; } public required string Summary { get; set; } public double Confidence { get; set; } public double Importance { get; set; } public Guid? SourceConversationId { get; set; } public string SourceMessageIdsJson { get; set; } = "[]"; public DateTimeOffset? LastConfirmedAt { get; set; } public Guid? SupersededById { get; set; } public string MetadataJson { get; set; } = "{}"; }
public sealed class MemorySource : Entity { public Guid MemoryRecordId { get; set; } public Guid? ConversationId { get; set; } public Guid? MessageId { get; set; } public required string SourceType { get; set; } }
public sealed class EmotionState : Entity { public double Calmness { get; set; } = .7; public double Warmth { get; set; } = .6; public double Interest { get; set; } = .6; public double Joy { get; set; } = .5; public double Concern { get; set; } = .2; public double Playfulness { get; set; } = .3; public double Frustration { get; set; } = .1; public double Energy { get; set; } = .6; }
public sealed class EmotionEvent : Entity { public required string Emotion { get; set; } public double PreviousValue { get; set; } public double NewValue { get; set; } public required string Reason { get; set; } public required string Source { get; set; } public Guid? SourceConversationId { get; set; } public Guid? SourceMessageId { get; set; } }
public sealed class RelationshipState : Entity { public double Familiarity { get; set; } = .1; public double Trust { get; set; } = .1; public double Comfort { get; set; } = .1; public double Affection { get; set; } = .1; public double SharedHistoryStrength { get; set; } = .0; }
public sealed class ContextMode : Entity { public ContextModeKind Mode { get; set; } = ContextModeKind.Home; public string Timezone { get; set; } = "Africa/Johannesburg"; public string AllowedToolGroupsJson { get; set; } = "[]"; public string NotificationPolicy { get; set; } = "normal"; public Guid? DeviceId { get; set; } }

