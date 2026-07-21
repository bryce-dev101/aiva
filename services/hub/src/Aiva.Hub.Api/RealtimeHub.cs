using Microsoft.AspNetCore.SignalR;

namespace Aiva.Hub.Api;

public interface IAivaClient { Task Event(string eventName, object payload); }
public sealed class RealtimeHub : Hub<IAivaClient> { }

public static class RealtimeEvents
{
    public static readonly string[] Names = ["conversation.message.received", "conversation.message.delta", "conversation.completed", "agent.state.changed", "voice.state.changed", "reminder.triggered", "notification.created", "notification.acknowledged", "memory.created", "memory.updated", "memory.deleted", "emotion.changed", "relationship.changed", "device.presence.changed", "context.mode.changed", "service.health.changed"];
}

