# Aiva Desktop

Minimal Svelte 5 + Vite frontend inside a Tauri 2 shell. It checks Hub health, handles offline state, and sends text chat through a typed client.

- Browser UI: `npm run dev`
- Production frontend: `npm run build`
- Native app (requires Rust and platform Tauri prerequisites): `npm run tauri dev`

Set `VITE_AIVA_HUB_URL` at build time to override the localhost Hub URL.
