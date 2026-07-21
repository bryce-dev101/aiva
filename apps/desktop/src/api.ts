export type ContextMode = "work" | "home";
export type AivaState =
  "offline" | "connecting" | "idle" | "listening" | "thinking" | "speaking" | "error";
export interface ChatResponse {
  conversationId: string;
  messageId: string;
  content: string;
  provider: string;
}

const hubUrl = import.meta.env.VITE_AIVA_HUB_URL ?? "http://127.0.0.1:5070";

async function request<T>(path: string, init?: RequestInit): Promise<T> {
  const response = await fetch(`${hubUrl}${path}`, {
    ...init,
    headers: { "Content-Type": "application/json", ...init?.headers },
  });
  if (!response.ok)
    throw new Error(
      response.status === 503
        ? "Aiva Agent is unavailable."
        : `Hub request failed (${response.status}).`,
    );
  return response.json() as Promise<T>;
}

export const hubApi = {
  health: () => request<{ status: string }>("/health"),
  status: () => request<{ status: string }>("/api/status"),
  chat: (message: string, contextMode: ContextMode, conversationId?: string) =>
    request<ChatResponse>("/api/chat", {
      method: "POST",
      body: JSON.stringify({ message, contextMode, conversationId }),
    }),
};
