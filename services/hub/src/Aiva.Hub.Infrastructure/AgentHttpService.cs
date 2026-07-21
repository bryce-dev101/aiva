using System.Net.Http.Json;
using Aiva.Hub.Application;

namespace Aiva.Hub.Infrastructure;

public sealed class AgentHttpService(HttpClient client) : IAgentService
{
    public async Task<AgentChatResponse> ChatAsync(AgentChatRequest request, CancellationToken cancellationToken)
    {
        using var response = await client.PostAsJsonAsync("chat", new { message = request.Message, conversation_id = request.ConversationId, context_mode = request.ContextMode }, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<AgentChatResponse>(cancellationToken) ?? throw new InvalidOperationException("Agent returned an empty response.");
    }
}

