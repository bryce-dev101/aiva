using Aiva.Hub.Domain;

namespace Aiva.Hub.Application;

public record AgentChatRequest(string Message, Guid? ConversationId, string ContextMode);
public record AgentChatResponse(Guid ConversationId, Guid MessageId, string Content, string Provider);

public interface IAgentService { Task<AgentChatResponse> ChatAsync(AgentChatRequest request, CancellationToken cancellationToken); }
public interface IVoiceService { Task<bool> IsHealthyAsync(CancellationToken cancellationToken); }
public interface INotificationService { Task NotifyAsync(Notification notification, CancellationToken cancellationToken); }
public interface ISchedulerService { Task ScheduleAsync(Reminder reminder, CancellationToken cancellationToken); }
public interface IMemoryService { IQueryable<MemoryRecord> Query(); }
public interface IEmotionService { Task<EmotionState> GetAsync(CancellationToken cancellationToken); }
public interface IRelationshipStateService { Task<RelationshipState> GetAsync(CancellationToken cancellationToken); }
public interface IDeviceService { IQueryable<Device> Query(); }
public interface IPresenceService { Task<DevicePresence?> GetAsync(Guid deviceId, CancellationToken cancellationToken); }
public interface IContextModeService { Task<ContextMode> GetAsync(CancellationToken cancellationToken); }
public interface IAuthenticationService { Task<bool> ValidateAsync(string token, CancellationToken cancellationToken); }
public interface IAuditService { Task RecordAsync(string action, string subject, CancellationToken cancellationToken); }
public interface IEmbeddingProvider { Task<ReadOnlyMemory<float>> EmbedAsync(string text, CancellationToken cancellationToken); }
public interface ISemanticMemoryRetriever { Task<IReadOnlyList<MemoryRecord>> SearchAsync(string query, int limit, CancellationToken cancellationToken); }

