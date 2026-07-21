# Aiva Hub

Authoritative ASP.NET Core backend using EF Core/SQLite, OpenAPI and SignalR. The API binds to `127.0.0.1:5070` by default and delegates chat to the Agent adapter.

Run: `dotnet run --project src/Aiva.Hub.Api`.

The scaffold uses `EnsureCreated` so a fresh checkout runs without tooling. Replace it with checked EF migrations before schema evolution begins.
