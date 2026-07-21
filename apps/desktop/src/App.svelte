<script lang="ts">
  import { onMount } from "svelte";
  import { hubApi, type AivaState, type ContextMode } from "./api";

  type Entry = { id: string; role: "user" | "aiva"; content: string };
  const pages = ["Chat", "Memories", "Reminders", "Devices", "Settings"] as const;
  let page: (typeof pages)[number] = "Chat";
  let state: AivaState = "connecting";
  let connected = false;
  let mode: ContextMode = "home";
  let input = "";
  let conversationId: string | undefined;
  let transcript: Entry[] = [
    {
      id: crypto.randomUUID(),
      role: "aiva",
      content: "Hello. I’m running locally and ready when you are.",
    },
  ];
  let error = "";

  async function checkHealth() {
    state = "connecting";
    try {
      await hubApi.health();
      connected = true;
      state = "idle";
      error = "";
    } catch {
      connected = false;
      state = "offline";
      error = "The local Hub is unavailable. Start it, then retry.";
    }
  }

  async function send() {
    const message = input.trim();
    if (!message || state === "thinking") return;
    input = "";
    error = "";
    transcript = [...transcript, { id: crypto.randomUUID(), role: "user", content: message }];
    state = "thinking";
    try {
      const reply = await hubApi.chat(message, mode, conversationId);
      conversationId = reply.conversationId;
      transcript = [
        ...transcript,
        { id: crypto.randomUUID(), role: "aiva", content: reply.content },
      ];
      connected = true;
      state = "idle";
    } catch (cause) {
      state = connected ? "error" : "offline";
      error = cause instanceof Error ? cause.message : "The message could not be sent.";
    }
  }

  onMount(checkHealth);
</script>

<div class="shell">
  <aside>
    <div class="brand">Aiva</div>
    <nav>
      {#each pages as item (item)}<button class:active={page === item} onclick={() => (page = item)}
          >{item}</button
        >{/each}
    </nav>
    <div class="privacy">Local-first · {connected ? "Hub connected" : "Offline"}</div>
  </aside>
  <main>
    <header>
      <div>
        <span class:online={connected} class="dot"></span>{connected ? "Connected" : "Offline"}
      </div>
      <label
        >Context <select bind:value={mode}
          ><option value="work">Work</option><option value="home">Home</option></select
        ></label
      >
    </header>
    {#if page === "Chat"}
      <section class="chat">
        <div class="circle {state}" aria-label={`Aiva is ${state}`}><div></div></div>
        <h1>{state}</h1>
        <div class="transcript" aria-live="polite">
          {#each transcript as entry (entry.id)}<article class={entry.role}>
              <strong>{entry.role === "aiva" ? "Aiva" : "You"}</strong>
              <p>{entry.content}</p>
            </article>{/each}
        </div>
        {#if error}<div class="error">
            {error} <button onclick={checkHealth}>Retry</button>
          </div>{/if}
        <form
          onsubmit={(event) => {
            event.preventDefault();
            send();
          }}
        >
          <input
            bind:value={input}
            placeholder={connected ? "Message Aiva…" : "Hub is offline"}
            aria-label="Message"
          /><button disabled={!input.trim() || state === "thinking"}>Send</button>
        </form>
      </section>
    {:else}<section class="placeholder">
        <h1>{page}</h1>
        <p>This interface is ready for the next implementation phase.</p>
      </section>{/if}
  </main>
</div>
